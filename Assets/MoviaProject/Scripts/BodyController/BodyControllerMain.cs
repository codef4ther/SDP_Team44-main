using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyControllerMain : MonoBehaviour
{
  // Field to control the speed of joint movement
  [SerializeField] private float _jointSpeed = 85;

  // Coroutine for controlling the body movement
  private Coroutine _bodyControllerCoroutine;

  // Minimum visibility threshold for joints to be considered visible
  private float visibilityMinimum = 0.5f;

  // Flag to track if the system needs to be reset
  private bool reset = true;

  // Called when the script is first initialized
  private void Start()
  {
      StartBodyController();
  }

  // Starts the body controller coroutine
  private void StartBodyController()
  {
      if (_bodyControllerCoroutine != null)
      {
          StopCoroutine(_bodyControllerCoroutine); // Stops any existing coroutine
      }
      _bodyControllerCoroutine = StartCoroutine(UpdateBodyController()); // Starts the update loop
  }

  // Coroutine that continually updates the body controller's actions
  private IEnumerator UpdateBodyController()
  {
    while (true)
    {
      try
      {
        // Check if there are valid joint angles and landmarks data
        if (DataBridge.Instance.GetCurrentLandmarkCount() > 0 && DataBridge.Instance.GetCurrentJointAngles().Count > 0 && DataBridge.Instance.isBodyControllerActive)
        {
          // Get the current angles from mannequin if active, else use the regular joint angles
          var angles = DataBridge.Instance.isMannequinActive && DataBridge.Instance.GetCurrentMannequinAngles().Count > 0 ? DataBridge.Instance.GetCurrentMannequinAngles() : DataBridge.Instance.GetCurrentJointAngles();
          reset = true;

          // Check visibility of the left elbow, if visible, move the left arm, else reset it
          if (DataBridge.Instance.GetCurrentVisibilityAt(PoseLandmarks.LeftElbow) > visibilityMinimum)
          {
              MoveLeftShoulder(angles);
              MoveLeftElbow(angles);
          }
          else
          {
              ResetArm(true); // Reset left arm
          }

          // Check visibility of the right elbow, if visible, move the right arm, else reset it
          if (DataBridge.Instance.GetCurrentVisibilityAt(PoseLandmarks.RightElbow) > visibilityMinimum)
          {
              MoveRightShoulder(angles);
              MoveRightElbow(angles);
          }
          else
          {
              ResetArm(false); // Reset right arm
          }
        }
        else
        {
          // If no landmarks or joint data, reset the system
          if (reset)
          {
              Nuwa.setLedColor(Nuwa.LEDPosition.Head, Color.red); // Change LED color to red indicating error state
              Nuwa.motionReset(); // Reset robot's motion
              reset = false;
          }
        }
      }
      catch (System.Exception ex)
      {
        Debug.LogError($"Error in UpdateBodyController: {ex.Message}"); // Log any errors that occur during execution
        StartBodyController(); // Restart the body controller
        yield break; // Exit the coroutine if an error occurs
      }
      yield return null; // Wait until the next frame
    }
  }

  // Moves the left shoulder to the target angles
  private void MoveLeftShoulder(List<float> angles)
  {
    var targetX = angles[(int)RobotJoints.LeftShoulderX];
    var targetY = angles[(int)RobotJoints.LeftShoulderY];
    var targetZ = angles[(int)RobotJoints.LeftShoulderZ];

    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_x, targetX, _jointSpeed);
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_y, targetY, _jointSpeed);
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_z, targetZ, _jointSpeed);
  }

  // Moves the right shoulder to the target angles
  private void MoveRightShoulder(List<float> angles)
  {
    var targetX = angles[(int)RobotJoints.RightShoulderX];
    var targetY = angles[(int)RobotJoints.RightShoulderY];
    var targetZ = angles[(int)RobotJoints.RightShoulderZ];

    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_x, targetX, _jointSpeed);
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_y, targetY, _jointSpeed);
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_z, targetZ, _jointSpeed);
  }

  // Moves the left elbow to the target angle
  private void MoveLeftElbow(List<float> angles)
  {
    var targetAngle = angles[(int)RobotJoints.LeftBowY];
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_bow_y, targetAngle, _jointSpeed);
  }

  // Moves the right elbow to the target angle
  private void MoveRightElbow(List<float> angles)
  {
    var targetAngle = angles[(int)RobotJoints.RightBowY];
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_bow_y, targetAngle, _jointSpeed);
  }

  // Resets the arm's joints to a default position (left or right)
  private void ResetArm(bool left)
  {
    if (left)
    {
      // Reset the left arm to a default position
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_x, 0, _jointSpeed);
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_y, 30, _jointSpeed);
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.left_shoulder_z, -10, _jointSpeed);
    }
    else
    {
      // Reset the right arm to a default position
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_x, 0, _jointSpeed);
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_y, 30, _jointSpeed);
      Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.right_shoulder_z, -10, _jointSpeed);
    }
  }
}
