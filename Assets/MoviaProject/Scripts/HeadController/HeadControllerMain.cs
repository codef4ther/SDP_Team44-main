using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadControllerMain : MonoBehaviour
{
  // Coroutine to handle continuous head movement updates
  private Coroutine _headControllerCoroutine;
  
  // Minimum visibility threshold for landmarks to move the head
  private float visibilityMinimum = 0.5f;
  
  // Flag to indicate if the head needs to be reset
  private bool reset = true;

  // Start is called before the first frame update
  private void Start()
  {
    // Start the head controller logic when the script is initialized
    StartHeadController();
  }

  // Initializes and starts the head movement controller
  private void StartHeadController()
  {
    // Stop any previously running coroutine before starting a new one
    if (_headControllerCoroutine != null)
    {
      StopCoroutine(_headControllerCoroutine);
    }
    _headControllerCoroutine = StartCoroutine(UpdateHeadController());
  }

  // Coroutine that continuously updates the head's movement based on landmark visibility and joint angles
  private IEnumerator UpdateHeadController()
  {
    while(true)
    {
      try
      {
        // Check if the pose landmarks and joint angles are available and the head controller is active
        if (DataBridge.Instance.GetCurrentLandmarkCount() > 0 && DataBridge.Instance.GetCurrentJointAngles().Count > 0 && DataBridge.Instance.isHeadControllerActive)
        {
          // Get the joint angles based on whether mannequin mode is active or not
          var angles = DataBridge.Instance.isMannequinActive && DataBridge.Instance.GetCurrentMannequinAngles().Count > 0 ? DataBridge.Instance.GetCurrentMannequinAngles() : DataBridge.Instance.GetCurrentJointAngles();
          reset = true;
          
          // Check the visibility of the nose landmark and move the head if the visibility is above the threshold
          if (DataBridge.Instance.GetCurrentVisibilityAt(PoseLandmarks.Nose) > visibilityMinimum)
          {
            MoveHeadY(angles); // Move head in the Y direction
            MoveHeadZ(angles); // Move head in the Z direction
          }
          else
          {
            // If visibility is below the threshold, reset the head position
            ResetHead();
          }
        }
        else
        {
          // If conditions are not met, reset the head to the default position
          if (reset)
          {
            Nuwa.motionReset();
            reset = false;
          }
        }
      }
      catch(System.Exception ex)
      {
        // Log any errors that occur during the update process
        Debug.LogError($"Error in UpdateHeadController: {ex.Message}");
        
        // Restart the head controller coroutine in case of error
        StartHeadController();
        yield break; 
      }
      
      // Wait until the next frame to continue
      yield return null;
    }
  }

  // Moves the head along the Y-axis (neck_y) using the provided joint angles
  private void MoveHeadY(List<float> angles)
  {
    var targetDegree = angles[(int)RobotJoints.NeckY];
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.neck_y, targetDegree, 45); // Speed set to 45 degrees per second
  }

  // Moves the head along the Z-axis (neck_z) using the provided joint angles
  private void MoveHeadZ(List<float> angles)
  {
    var targetDegree = angles[(int)RobotJoints.NeckZ];
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.neck_z, targetDegree, 45); // Speed set to 45 degrees per second
  }

  // Resets the head to the default position
  private void ResetHead()
  {
    // Reset both the Y and Z neck joint positions to 0
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.neck_y, 0, 45); // Speed set to 45 degrees per second
    Nuwa.setMotorPositionInDegree(Nuwa.NuwaMotorType.neck_z, 0, 45); // Speed set to 45 degrees per second
  }
}
