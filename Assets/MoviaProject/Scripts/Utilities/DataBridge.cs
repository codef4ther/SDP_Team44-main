using System.Collections.Generic;
using UnityEngine;

public class DataBridge : MonoBehaviour
{
  public float updatesPerSecond = 4.0f;

  private static DataBridge _Instance;

  private List<Vector3> currentLandmarks = new List<Vector3>();
  private List<float> visibility = new List<float>();
  private List<float> jointAngles = new List<float>();

  private List<float> mannequinAngles = new List<float>();

  public bool isHeadControllerActive { get; set; } = false;
  public bool isBodyControllerActive { get; set; } = false;
  public bool isMannequinActive { get; set; } = true;

  // Singleton instance of DataBridge.
  public static DataBridge Instance
  {
    get
    {
      if (_Instance == null)
      {
        _Instance = FindObjectOfType<DataBridge>();

        if (_Instance == null)
        {
          // If no instance is found, a new one is created.
          GameObject singletonObject = new GameObject("DataBridge");
          _Instance = singletonObject.AddComponent<DataBridge>();
        }
      }
      return _Instance;
    }
  }

  // Ensures only one instance of DataBridge exists in the scene.
  private void Awake()
  {
    if (_Instance != null && _Instance != this)
    {
      Destroy(gameObject);
    }
    else
    {
      #if UNITY_ANDROID && !UNITY_EDITOR
      updatesPerSecond = 4.0f; // Set updates per second for Android platform.
      #else
      updatesPerSecond = 30.0f; // Set updates per second for other platforms.
      #endif

      _Instance = this;
      DontDestroyOnLoad(gameObject); // Prevents the object from being destroyed on scene load.
    }
  }

  // Updates the list of landmarks and visibility values from raw landmark data.
  public void UpdateLandmarks(List<Mediapipe.Tasks.Components.Containers.NormalizedLandmark> rawLandmarks)
  {
    var newLandmarks = new List<Vector3>();
    var newVisibility = new List<float>();

    // Populate new landmarks and visibility values.
    for (var i = 0; i < rawLandmarks.Count; i++)
    {
        var landmark = rawLandmarks[i];
        newLandmarks.Add(new Vector3(landmark.x, landmark.y, landmark.z));
        newVisibility.Add(landmark.visibility ?? 0f);
    }

    currentLandmarks = newLandmarks;
    visibility = newVisibility;

    // Log the current Landmark data into the Data Logger
    DataLogger.Instance.LogLandmarkData(currentLandmarks);

    // Update the joint angles based on the new landmarks.
    UpdateJointAngles();
  }

  // Returns the number of current landmarks.
  public int GetCurrentLandmarkCount()
  {
    return currentLandmarks.Count;
  }

  // Gets the visibility value for a specific landmark.
  public float GetCurrentVisibilityAt(PoseLandmarks landmark)
  {
    return visibility[(int)landmark];
  }

  // Returns the list of current joint angles.
  public List<float> GetCurrentJointAngles()
  {
    var angles = new List<float>(jointAngles);
    return angles;
  }

  // Updates the mannequin angles from a provided list of angles.
  public void UpdateMannequinAngles(List<float> angles)
  {
    mannequinAngles = angles;
  }

  // Returns the list of current mannequin angles.
  public List<float> GetCurrentMannequinAngles()
  {
    var angles = new List<float>(mannequinAngles);
    return angles;
  }

  // Updates the joint angles based on the current landmarks of the body parts.
  private void UpdateJointAngles()
  {
    var nose = currentLandmarks[(int)PoseLandmarks.Nose];

    var rShoulder = currentLandmarks[(int)PoseLandmarks.RightShoulder];
    var rElbow = currentLandmarks[(int)PoseLandmarks.RightElbow];
    var rWrist = currentLandmarks[(int)PoseLandmarks.RightWrist];

    var lShoulder = currentLandmarks[(int)PoseLandmarks.LeftShoulder];
    var lElbow = currentLandmarks[(int)PoseLandmarks.LeftElbow];
    var lWrist = currentLandmarks[(int)PoseLandmarks.LeftWrist];

    var newJointAngles = new List<float>
    {
      // Head
      AngleCalculator.CalculateNeckAngleY(nose, Nuwa.getMotorPresentPossitionInDegree(Nuwa.NuwaMotorType.neck_y)),
      AngleCalculator.CalculateNeckAngleZ(nose, Nuwa.getMotorPresentPossitionInDegree(Nuwa.NuwaMotorType.neck_z)),
      // Right Arm
      AngleCalculator.CalculateShoulderRotationZ(rWrist, nose),
      AngleCalculator.CalculateShoulderRotationY(rShoulder, rWrist),
      AngleCalculator.CalculateShoulderRotationX(rShoulder, rElbow),
      AngleCalculator.CalculateElbowAngle(rShoulder, rElbow, rWrist),
      // Left Arm
      AngleCalculator.CalculateShoulderRotationZ(lWrist, nose),
      AngleCalculator.CalculateShoulderRotationY(lShoulder, lWrist),
      AngleCalculator.CalculateShoulderRotationX(lShoulder, lElbow),
      AngleCalculator.CalculateElbowAngle(lShoulder, lElbow, lWrist)
    };

    jointAngles = newJointAngles;

    // Feed the playback recorder (Avatar B)
    PlaybackController.Instance?.Record(jointAngles);
  }
}
