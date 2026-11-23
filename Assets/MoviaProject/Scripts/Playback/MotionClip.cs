using System;
using System.Collections.Generic;
using UnityEngine;

// A recorded stretch of movement, times rebased so the clip starts at 0.
// [Serializable] so the clip library can be saved to and loaded from JSON.
[Serializable]
public class MotionClip
{
    public List<PoseFrame> frames = new List<PoseFrame>();
    public int beats;
    public float beatPeriod;   // seconds per beat when recorded

    public float Duration => beats * beatPeriod;

    public MotionClip() { }

    public MotionClip(List<PoseFrame> frames, int beats, float beatPeriod)
    {
        this.frames = frames; this.beats = beats; this.beatPeriod = beatPeriod;
    }

    // Interpolated angles at clip-local time t (0..Duration).
    public float[] Sample(float t)
    {
        if (frames == null || frames.Count == 0) return null;
        if (t <= frames[0].t) return frames[0].angles;
        if (t >= frames[frames.Count - 1].t) return frames[frames.Count - 1].angles;

        int hi = 1;
        while (frames[hi].t < t) hi++;           // fine for a few hundred frames
        var a = frames[hi - 1]; var b = frames[hi];
        float u = (t - a.t) / Mathf.Max(b.t - a.t, 1e-5f);

        var outAngles = new float[a.angles.Length];
        for (int i = 0; i < outAngles.Length; i++)
            outAngles[i] = Mathf.Lerp(a.angles[i], b.angles[i], u);
        return outAngles;
    }

    // How much the person moved: for each joint, the gap between its highest
    // and lowest angle in the clip, added up over all joints (degrees).
    // Using the range (not frame-to-frame change) ignores small tracker jitter.
    public float MovementAmount()
    {
        if (frames == null || frames.Count == 0) return 0f;
        int n = frames[0].angles.Length;
        float total = 0f;
        for (int j = 0; j < n; j++)
        {
            float min = float.MaxValue, max = float.MinValue;
            foreach (var f in frames)
            {
                min = Mathf.Min(min, f.angles[j]);
                max = Mathf.Max(max, f.angles[j]);
            }
            total += max - min;
        }
        return total;
    }
}
