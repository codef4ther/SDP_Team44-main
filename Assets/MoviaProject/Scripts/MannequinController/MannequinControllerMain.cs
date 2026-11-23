using System.Collections.Generic;
using UnityEngine;

// Team 44's mannequin controller with a Live/Playback source switch.
// Live: mirrors the tracker (original behavior). Playback: plays PlaybackController output.
public class MannequinControllerMain : MonoBehaviour
{
    public enum AngleSource { Live, Playback }
    public AngleSource source = AngleSource.Live;

    private List<float> newestAngles = new List<float>();
    private List<float> currentAngles = new List<float>();
    private List<float> targetAngles = new List<float>();
    private List<float> angleDistance = new List<float>();
    private float outgoingFrameRate = 50.0f;
    private float updateRate;
    public Transform neck;
    public Transform leftArm;
    public Transform leftShoulder;
    public Transform leftElbow;
    public Transform rightArm;
    public Transform rightShoulder;
    public Transform rightElbow;

    private bool IsLive => source == AngleSource.Live;

    void FixedUpdate()
    {
        if (DataBridge.Instance == null) { Debug.LogError("DataBridge is NULL"); return; }

        if (IsLive)
        {
            if (DataLogger.Instance == null) { Debug.LogError("DataLogger is NULL"); return; }
            newestAngles = DataBridge.Instance.GetCurrentJointAngles();
        }
        else
        {
            if (PlaybackController.Instance == null) return;
            newestAngles = PlaybackController.Instance.GetCurrentAngles();
        }

        if (newestAngles == null || newestAngles.Count == 0) return;

        if (IsLive)
        {
            DataLogger.Instance.LogMannequinData(newestAngles);
            SmoothTowards(newestAngles);
        }
        else
        {
            // Playback is already interpolated; extra smoothing would only add lag.
            currentAngles = new List<float>(newestAngles);
        }

        MoveMannequin();

        if (IsLive) DataBridge.Instance.UpdateMannequinAngles(currentAngles);
    }

    // Original Team 44 interpolation between tracker updates.
    private void SmoothTowards(List<float> latest)
    {
        if (!AreListsEqual(targetAngles, latest))
        {
            angleDistance.Clear();
            targetAngles = new List<float>(latest);
            if (currentAngles.Count == 0) currentAngles = new List<float>(targetAngles);
            for (int i = 0; i < targetAngles.Count; i++)
                angleDistance.Add(targetAngles[i] - currentAngles[i]);
        }

        updateRate = DataBridge.Instance.updatesPerSecond;
        for (int i = 0; i < currentAngles.Count; i++)
        {
            var step = Mathf.Abs(angleDistance[i]) * (updateRate / outgoingFrameRate);
            currentAngles[i] = Mathf.MoveTowards(currentAngles[i], targetAngles[i], step);
        }
    }

    private bool AreListsEqual(List<float> list1, List<float> list2, float epsilon = 0.0001f)
    {
        if (list1 == null || list2 == null || list1.Count != list2.Count) return false;
        for (int i = 0; i < list1.Count; i++)
            if (Mathf.Abs(list1[i] - list2[i]) > epsilon) return false;
        return true;
    }

    // Live: only move a limb the camera can see. Playback: always move.
    private bool Visible(PoseLandmarks landmark)
    {
        return !IsLive || DataBridge.Instance.GetCurrentVisibilityAt(landmark) > 0.1f;
    }

    private void MoveMannequin()
    {
        if (currentAngles == null || currentAngles.Count != 10) return;

        if (Visible(PoseLandmarks.Nose))
        {
            if (neck != null) neck.localRotation = Quaternion.Euler(0, currentAngles[(int)RobotJoints.NeckZ], currentAngles[(int)RobotJoints.NeckY]);
        }

        if (Visible(PoseLandmarks.RightElbow))
        {
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(0, currentAngles[(int)RobotJoints.RightShoulderZ], Mathf.Clamp(currentAngles[(int)RobotJoints.RightShoulderY], -200f, 20f));
            if (rightShoulder != null) rightShoulder.localRotation = Quaternion.Euler(-currentAngles[(int)RobotJoints.RightShoulderX], 0, 0);
            if (rightElbow != null) rightElbow.localRotation = Quaternion.Euler(0, 0, currentAngles[(int)RobotJoints.RightBowY]);
        }

        if (Visible(PoseLandmarks.LeftElbow))
        {
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(0, -currentAngles[(int)RobotJoints.LeftShoulderZ], Mathf.Clamp(currentAngles[(int)RobotJoints.LeftShoulderY], -200f, 20f));
            if (leftShoulder != null) leftShoulder.localRotation = Quaternion.Euler(currentAngles[(int)RobotJoints.LeftShoulderX], 0, 0);
            if (leftElbow != null) leftElbow.localRotation = Quaternion.Euler(0, 0, currentAngles[(int)RobotJoints.LeftBowY]);
        }
    }
}
