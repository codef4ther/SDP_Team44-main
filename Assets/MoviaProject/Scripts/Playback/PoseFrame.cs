using System;
using System.Collections.Generic;

// Shared frame format: one tracker sample.
[Serializable]
public struct PoseFrame
{
    public float t;          // seconds, Unity Time.time
    public float[] angles;   // 10 values in RobotJoints order

    public PoseFrame(float t, IList<float> src)
    {
        this.t = t;
        angles = new float[src.Count];
        for (int i = 0; i < src.Count; i++) angles[i] = src[i];
    }
}

// Implemented by person 4's fake metronome and person 2's real rhythm module.
public interface IBeatSource
{
    float Bpm { get; }
    float PrevBeat(float time); // latest beat time <= time
    float NextBeat(float time); // earliest beat time > time
}
