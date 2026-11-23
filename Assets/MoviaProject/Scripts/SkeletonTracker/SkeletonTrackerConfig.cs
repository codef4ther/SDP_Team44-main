using System.ComponentModel;
using Mediapipe.Tasks.Vision.PoseLandmarker;

namespace Mediapipe.Unity.PoseLandmarkDetection
{
  public enum SkeletonTrackerModelType : int
  {
    [Description("Skeleton Tracker (lite)")]
    BlazePoseLite = 0,
    [Description("Skeleton Tracker (Full)")]
    BlazePoseFull = 1,
    [Description("Skeleton Tracker (Heavy)")]
    BlazePoseHeavy = 2,
  }

  public enum DrawSkeletonInput : int
  {
    [Description("Enabled")]
    Enabled = 0,
    [Description("Disabled")]
    Disabled = 1,
  }

  public class SkeletonTrackerConfig
  {
    // Specifies the delegate used for model execution. Defaults to CPU.
    public Tasks.Core.BaseOptions.Delegate @delegate { get; set; } =
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN || UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
      Tasks.Core.BaseOptions.Delegate.CPU;
#else
    Tasks.Core.BaseOptions.Delegate.CPU;
#endif

    // Specifies which pose estimation model to use (Lite, Full, or Heavy).
    public SkeletonTrackerModelType model { get; set; } = SkeletonTrackerModelType.BlazePoseLite;

    // Defines the mode in which the pose landmarker runs (live stream, image, or video).
    public Tasks.Vision.Core.RunningMode runningMode { get; set; } = Tasks.Vision.Core.RunningMode.LIVE_STREAM;

    // Determines whether the skeleton should be drawn on screen.
    public DrawSkeletonInput drawSkeleton { get; set; } = DrawSkeletonInput.Disabled;

    // Controls the visibility of the original image source.
    public bool isImageSourceVisible { get; set; } = true;

    // Determines whether to display a mannequin representation of the detected skeleton.
    public bool displayMannequin { get; set; } = true;

    // Specifies the maximum number of poses to detect.
    public int numPoses { get; set; } = 1;

    // Minimum confidence required for pose detection to be considered valid.
    public float minPoseDetectionConfidence { get; set; } = 0.5f;

    // Minimum confidence required to determine pose presence.
    public float minPosePresenceConfidence { get; set; } = 0.5f;

    // Minimum confidence required for tracking a detected pose across frames.
    public float minTrackingConfidence { get; set; } = 0.5f;

    // Determines whether segmentation masks should be included in the output.
    public bool outputSegmentationMasks { get; set; } = false;

    // Returns the name of the selected model as a string.
    public string modelName => model.GetDescription() ?? model.ToString();

    // Returns the corresponding model file path based on the selected model type.
    public string modelPath
    {
      get
      {
        switch (model)
        {
          case SkeletonTrackerModelType.BlazePoseLite:
            return "pose_landmarker_lite.bytes";
          case SkeletonTrackerModelType.BlazePoseFull:
            return "pose_landmarker_full.bytes";
          case SkeletonTrackerModelType.BlazePoseHeavy:
            return "pose_landmarker_heavy.bytes";
          default:
            return null;
        }
      }
    }

    // Creates a PoseLandmarkerOptions instance configured with the current settings.
    public PoseLandmarkerOptions GetPoseLandmarkerOptions(PoseLandmarkerOptions.ResultCallback resultCallback = null)
    {
      return new PoseLandmarkerOptions(
        new Tasks.Core.BaseOptions(@delegate, modelAssetPath: modelPath),
        runningMode: runningMode,
        numPoses: numPoses,
        minPoseDetectionConfidence: minPoseDetectionConfidence,
        minPosePresenceConfidence: minPosePresenceConfidence,
        minTrackingConfidence: minTrackingConfidence,
        outputSegmentationMasks: outputSegmentationMasks,
        resultCallback: resultCallback
      );
    }
  }
}
