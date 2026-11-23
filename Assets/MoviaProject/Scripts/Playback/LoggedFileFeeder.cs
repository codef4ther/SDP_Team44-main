using System;
using System.Collections.Generic;
using UnityEngine;

// Test helper: replays a Data Logger MannequinAngles JSON file into
// PlaybackController.Record at its original speed, standing in for the webcam.
public class LoggedFileFeeder : MonoBehaviour
{
    public TextAsset loggedFile;   // drag in a file from Assets/DataLogger/<session>/MannequinAngles/
    public bool loop = true;

    [Serializable] private class Entry
    {
        public float neckY, neckZ, rShoulderZ, rShoulderY, rShoulderX, rElbow,
                     lShoulderZ, lShoulderY, lShoulderX, lElbow, timestamp;
    }
    [Serializable] private class FileWrapper { public List<Entry> data; }

    private List<Entry> entries;
    private int index;
    private float startTime;

    void Start()
    {
        entries = JsonUtility.FromJson<FileWrapper>(loggedFile.text).data;
        startTime = Time.time;
    }

    void Update()
    {
        if (entries == null || entries.Count == 0 || PlaybackController.Instance == null) return;
        float t0 = entries[0].timestamp;               // logger uses uptime; only gaps matter
        float elapsed = Time.time - startTime;

        while (index < entries.Count && entries[index].timestamp - t0 <= elapsed)
        {
            var e = entries[index++];
            PlaybackController.Instance.Record(new List<float> {
                e.neckY, e.neckZ, e.rShoulderZ, e.rShoulderY, e.rShoulderX, e.rElbow,
                e.lShoulderZ, e.lShoulderY, e.lShoulderX, e.lElbow });
        }

        if (index >= entries.Count && loop) { index = 0; startTime = Time.time; }
    }
}
