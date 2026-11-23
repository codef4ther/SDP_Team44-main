using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Records live frames into a short-term buffer, cuts them into beat-length clips,
// keeps clips with real movement in a library, and replays clips on Avatar B
// starting on the next beat. When the person stands still, it replays stored clips.
public class PlaybackController : MonoBehaviour
{
    public static PlaybackController Instance { get; private set; }

    [Header("Beats")]
    [Tooltip("Any component implementing IBeatSource (fake metronome or real FOT).")]
    public MonoBehaviour beatSourceComponent;
    public int beatsPerClip = 8;
    public float bufferSeconds = 20f;
    [Tooltip("Seconds to start early; driven by the timing slider.")]
    public float timingOffset = 0f;

    [Header("Segmentation")]
    [Tooltip("Clips that move less than this (summed joint range, degrees) count as standing still. " +
             "Tune it with Last Clip Movement below.")]
    public float moveThreshold = 60f;

    [Header("Clip storage")]
    public int maxStoredClips = 20;
    [Tooltip("Save the library when the scene closes and load it on start.")]
    public bool saveToDisk = true;
    public string saveFileName = "clip_library.json";

    [Header("Debug (read only)")]
    [SerializeField] private float lastClipMovement;
    [SerializeField] private bool lastClipWasLive;
    [SerializeField] private int storedClipCount;

    private IBeatSource beats;
    private readonly ConcurrentQueue<float[]> incoming = new ConcurrentQueue<float[]>();
    private readonly List<PoseFrame> buffer = new List<PoseFrame>();
    private readonly List<MotionClip> library = new List<MotionClip>();
    private MotionClip clip;
    private float clipStart = -1f;   // Time.time the clip starts playing
    private float[] current;

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    [Serializable] public class LibraryFile { public List<MotionClip> clips = new List<MotionClip>(); }

    void Awake()
    {
        Instance = this;
        beats = beatSourceComponent as IBeatSource;
        if (beats == null) Debug.LogError("beatSourceComponent must implement IBeatSource");
        if (saveToDisk) LoadLibrary();
    }

    void OnDestroy()
    {
        if (saveToDisk) SaveLibrary();
        if (Instance == this) Instance = null;
    }

    // ---------- Recording (safe from any thread) ----------

    // Called from DataBridge.UpdateJointAngles (or LoggedFileFeeder while testing).
    public void Record(IList<float> angles)
    {
        if (angles == null || angles.Count == 0) return;
        var copy = new float[angles.Count];
        for (int i = 0; i < copy.Length; i++) copy[i] = angles[i];
        incoming.Enqueue(copy);
    }

    // Main thread only: stamp queued frames and trim old ones.
    private void DrainIncoming()
    {
        while (incoming.TryDequeue(out var angles))
            buffer.Add(new PoseFrame(Time.time, angles));

        float cutoff = Time.time - bufferSeconds;
        int drop = 0;
        while (drop < buffer.Count && buffer[drop].t < cutoff) drop++;
        if (drop > 0) buffer.RemoveRange(0, drop);
    }

    // ---------- Playback ----------

    // Read by MannequinControllerMain when source == Playback.
    public List<float> GetCurrentAngles()
    {
        return current == null ? new List<float>() : new List<float>(current);
    }

    void Update()
    {
        DrainIncoming();
        if (beats == null || beats.Bpm <= 0f) return;
        float now = Time.time;
        float period = 60f / beats.Bpm;

        bool finished = clip == null || now > clipStart + clip.beats * period - timingOffset;
        if (finished)
        {
            var next = ChooseNextClip(now, period);
            if (next != null)
            {
                clip = next;
                clipStart = beats.NextBeat(now) - timingOffset;
            }
        }

        if (clip == null || now < clipStart) return;

        // Stretch recorded time onto the current tempo.
        float local = (now - clipStart) * (clip.beatPeriod / period);
        if (local <= clip.Duration) current = clip.Sample(local);
    }

    // Segmentation + storage: use the newest clip if the person really moved
    // (and store it); otherwise replay a random stored clip.
    private MotionClip ChooseNextClip(float now, float period)
    {
        var fresh = CaptureClip(now, period);
        if (fresh != null)
        {
            lastClipMovement = fresh.MovementAmount();
            if (lastClipMovement >= moveThreshold)
            {
                StoreClip(fresh);
                lastClipWasLive = true;
                return fresh;
            }
        }

        lastClipWasLive = false;
        if (library.Count == 0) return null;
        return library[UnityEngine.Random.Range(0, library.Count)];
    }

    private MotionClip CaptureClip(float now, float period)
    {
        float end = beats.PrevBeat(now);
        float start = end - beatsPerClip * period;
        if (buffer.Count == 0 || buffer[0].t > start) return null; // not enough history yet

        var frames = new List<PoseFrame>();
        foreach (var f in buffer)
            if (f.t >= start && f.t <= end)
                frames.Add(new PoseFrame(f.t - start, f.angles));
        return frames.Count < 2 ? null : new MotionClip(frames, beatsPerClip, period);
    }

    // ---------- Clip storage ----------

    private void StoreClip(MotionClip c)
    {
        library.Add(c);
        while (library.Count > maxStoredClips) library.RemoveAt(0); // drop oldest
        storedClipCount = library.Count;
    }

    private void SaveLibrary()
    {
        try
        {
            var data = new LibraryFile { clips = library };
            File.WriteAllText(SavePath, JsonUtility.ToJson(data));
            Debug.Log($"Saved {library.Count} clips to {SavePath}");
        }
        catch (Exception e) { Debug.LogWarning("Could not save clip library: " + e.Message); }
    }

    private void LoadLibrary()
    {
        try
        {
            if (!File.Exists(SavePath)) return;
            var data = JsonUtility.FromJson<LibraryFile>(File.ReadAllText(SavePath));
            if (data != null && data.clips != null) library.AddRange(data.clips);
            storedClipCount = library.Count;
            Debug.Log($"Loaded {library.Count} clips from {SavePath}");
        }
        catch (Exception e) { Debug.LogWarning("Could not load clip library: " + e.Message); }
    }

    [ContextMenu("Clear Stored Clips")]
    private void ClearStoredClips()
    {
        library.Clear();
        storedClipCount = 0;
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Debug.Log("Clip library cleared");
    }
}
