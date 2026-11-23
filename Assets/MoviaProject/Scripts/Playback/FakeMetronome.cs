using UnityEngine;

// Stand-in beat source at a fixed BPM until the real rhythm module is ready.
// Optional: add an AudioSource with a short click clip to hear the beat.
public class FakeMetronome : MonoBehaviour, IBeatSource
{
    public float bpm = 120f;
    public AudioSource click;      // optional
    public Transform pulse;        // optional: object that pops on each beat

    private float startTime;
    private float lastBeat = -1f;

    public float Bpm => bpm;
    private float Period => 60f / bpm;

    void Awake() { startTime = Time.time; }

    public float PrevBeat(float time)
    {
        float n = Mathf.Floor((time - startTime) / Period);
        return startTime + n * Period;
    }

    public float NextBeat(float time) => PrevBeat(time) + Period;

    void Update()
    {
        float beat = PrevBeat(Time.time);
        if (beat != lastBeat)
        {
            lastBeat = beat;
            if (click != null) click.Play();
            if (pulse != null) pulse.localScale = Vector3.one * 1.5f;
        }
        if (pulse != null)
            pulse.localScale = Vector3.Lerp(pulse.localScale, Vector3.one, 10f * Time.deltaTime);
    }
}
