using UnityEngine;

public static class AngleCalculator
{
  // Calculates the Y-axis neck angle (vertical rotation) based on the position of the nose.
  // The calculation adjusts the neck angle proportionally to how far the nose is from the center (0.5).
  // The neck's rotation range is clamped between -20 and 20 degrees.
  public static float CalculateNeckAngleY(Vector3 nose, float currentYAngle)
  {
    float kebbiRangeMin = -20f; // Minimum neck Y angle
    float kebbiRangeMax = 20f; // Maximum neck Y angle

    // If the nose's Y position deviates significantly from 0.5 (the center), calculate an angle adjustment
    if (Mathf.Abs(nose.y - 0.5f) > 0.05f)
    {
      var distanceFromCenter = Mathf.Abs(nose.y - 0.5f);
      var angleAdjustment = Mathf.Lerp(0, kebbiRangeMax, distanceFromCenter); // Interpolate based on distance
      var targetDegree = (nose.y > 0.5f) ? angleAdjustment : -angleAdjustment; // Set the angle direction based on nose position
      return Mathf.Clamp(targetDegree, kebbiRangeMin, kebbiRangeMax); // Clamp within range
    }
    else
    {
      return currentYAngle; // No adjustment if nose is near the center
    }
  }

  // Calculates the Z-axis neck angle (horizontal rotation) based on the position of the nose.
  // Similar to Y-axis, the calculation adjusts based on the nose's X position.
  // The neck's rotation range is clamped between -40 and 40 degrees.
  public static float CalculateNeckAngleZ(Vector3 nose, float currentZAngle)
  {
    float kebbiRangeMin = -40f; // Minimum neck Z angle
    float kebbiRangeMax = 40f; // Maximum neck Z angle

    // If the nose's X position deviates significantly from 0.5 (the center), calculate an angle adjustment
    if (Mathf.Abs(nose.x - 0.5f) > 0.05f)
    {
      var distanceFromCenter = Mathf.Abs(nose.x - 0.5f);
      var angleAdjustment = Mathf.Lerp(0, kebbiRangeMax, distanceFromCenter); // Interpolate based on distance
      var targetDegree = (nose.x > 0.5f) ? angleAdjustment : -angleAdjustment; // Set the angle direction based on nose position
      return Mathf.Clamp(targetDegree, kebbiRangeMin, kebbiRangeMax); // Clamp within range
    }
    else
    {
      return currentZAngle; // No adjustment if nose is near the center
    }
  }

  // Calculates the elbow angle using the shoulder, elbow, and wrist positions.
  // The angle is computed using the arctangent of the vector formed by the wrist and elbow and shoulder and elbow.
  // The distance between the shoulder and elbow, as well as elbow and wrist, is used to scale the angle dynamically.
  public static float CalculateElbowAngle(Vector3 shoulder, Vector3 elbow, Vector3 wrist)
  {
    // Compute distances
    float shoulderToElbow = Vector2.Distance(new Vector2(shoulder.x, shoulder.y), new Vector2(elbow.x, elbow.y));
    float elbowToWrist = Vector2.Distance(new Vector2(elbow.x, elbow.y), new Vector2(wrist.x, wrist.y));
    float avgDistance = (shoulderToElbow + elbowToWrist) / 2.0f;

    // Compute raw angle between shoulder-elbow-wrist vectors using arctangent
    var radians = Mathf.Atan2(wrist.y - elbow.y, wrist.x - elbow.x) - Mathf.Atan2(shoulder.y - elbow.y, shoulder.x - elbow.x);
    var angle = Mathf.Abs((float)(radians * 180.0 / Mathf.PI)); // Convert radians to degrees

    if (angle > 180.0)
    {
      angle = 360 - angle; // Ensure angle is within 0 to 180 degrees
    }

    float adjustedAngle = angle - 180; // Adjust angle for further scaling

    // Dynamic scaling based on the average distance between the elbow and wrist
    float minDist = 0.1f;
    float maxDist = 0.4f;
    float minScale = 80f / 200f;
    float maxScale = 80f / 150f;

    // Linearly interpolate the scale factor based on the average distance
    float t = Mathf.Clamp01((avgDistance - minDist) / (maxDist - minDist));
    float scaleFactor = Mathf.Lerp(minScale, maxScale, t);

    // Apply dynamic scaling to the angle
    return adjustedAngle * scaleFactor;
  }

  // Calculates the shoulder rotation on the X-axis (rotation around the horizontal axis) based on the distance between the shoulder and elbow.
  // The angle is linearly interpolated between 0 and 100 degrees based on the X-axis distance.
  public static float CalculateShoulderRotationX(Vector3 shoulder, Vector3 elbow)
  {
    float lowRange = 0.1f; // Minimum distance for the shoulder to elbow
    float highRange = 0.25f; // Maximum distance for the shoulder to elbow

    float kebbiRangeMin = 0f; // Minimum rotation angle
    float kebbiRangeMax = 100f; // Maximum rotation angle

    var dist = Mathf.Abs(elbow.x - shoulder.x); // Distance along the X-axis
    dist = Mathf.Clamp(dist, lowRange, highRange); // Clamp the distance within the range
    return Mathf.Lerp(kebbiRangeMin, kebbiRangeMax, Mathf.InverseLerp(lowRange, highRange, dist)); // Linearly interpolate angle
  }

  // Calculates the shoulder rotation on the Y-axis (rotation around the vertical axis) based on the distance between the wrist and shoulder.
  // The angle is linearly interpolated between -200 and 70 degrees.
  public static float CalculateShoulderRotationY(Vector3 shoulder, Vector3 wrist)
  {
    float lowRange = -0.5f; // Minimum Y distance for shoulder to wrist
    float highRange = 0.65f; // Maximum Y distance for shoulder to wrist

    float kebbiRangeMin = -200f; // Minimum rotation angle
    float kebbiRangeMax = 70f; // Maximum rotation angle

    var dist = wrist.y - shoulder.y; // Distance along the Y-axis
    dist = Mathf.Clamp(dist, lowRange, highRange); // Clamp the distance within the range
    var angle = Mathf.Lerp(kebbiRangeMin, kebbiRangeMax, Mathf.InverseLerp(lowRange, highRange, dist)); // Interpolate angle
    return angle;
  }

  // Calculates the shoulder rotation on the Z-axis (rotation around the forward axis) based on the wrist and nose positions.
  // The angle is linearly interpolated between -85 and 5 degrees based on the distance between wrist and nose on the X-axis.
  public static float CalculateShoulderRotationZ(Vector3 wrist, Vector3 nose)
  {
    float lowRange = 0.025f; // Minimum X distance for wrist to nose
    float highRange = 0.2f; // Maximum X distance for wrist to nose

    float kebbiRangeMin = -85f; // Minimum rotation angle
    float kebbiRangeMax = 5f; // Maximum rotation angle

    var dist = Mathf.Abs(wrist.x - nose.x); // Distance along the X-axis
    dist = Mathf.Clamp(dist, lowRange, highRange); // Clamp the distance within the range
    var angle = Mathf.Lerp(kebbiRangeMin, kebbiRangeMax, Mathf.InverseLerp(lowRange, highRange, dist)); // Interpolate angle
    return angle;
  }
}
