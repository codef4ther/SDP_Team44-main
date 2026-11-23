using System.Collections;
using Mediapipe.Tasks.Vision.PoseLandmarker;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Mediapipe.Unity.PoseLandmarkDetection
{
  // Main class responsible for running the skeleton tracking system
  public class SkeletonTrackerRunner : VisionTaskApiRunner<PoseLandmarker>
  {
    // UI elements for displaying FPS, camera feed status, and mannequin rendering
    [SerializeField] private PoseLandmarkerResultAnnotationController _poseLandmarkerResultAnnotationController;
    [SerializeField] private TextMeshProUGUI _fpsText;
    [SerializeField] private TextMeshProUGUI _cameraFeedText;
    [SerializeField] private RawImage _mannequinRender;
    
    // Texture pool for handling frames efficiently
    private Experimental.TextureFramePool _textureFramePool;
    
    // Configuration settings for skeleton tracking
    public readonly SkeletonTrackerConfig config = new SkeletonTrackerConfig();
    
    // Variables for FPS calculation and frame tracking
    private float _timeElapsed = 0f;
    private int _frameCount = 0;
    private float _fps = 0;
    private int _landmarkFrameCounter = 0;
    
    // Stops tracking and disposes of texture frame resources
    public override void Stop()
    {
      base.Stop();
      _textureFramePool?.Dispose();
      _textureFramePool = null;
    }
    
    // Coroutine to initialize and run the pose landmark detection process
    protected override IEnumerator Run()
    {
      yield return AssetLoader.PrepareAssetAsync(config.modelPath);
      
      // Configure pose landmarker options and create instance
      var options = config.GetPoseLandmarkerOptions(OnPoseLandmarkDetectionOutput);
      taskApi = PoseLandmarker.CreateFromOptions(options, GpuManager.GpuResources);
      var imageSource = ImageSourceProvider.ImageSource;

      yield return imageSource.Play();

      if (!imageSource.isPrepared)
      {
        Logger.LogError(TAG, "Failed to start ImageSource, exiting...");
        yield break;
      }
      
      // Initialize texture frame pool for handling image frames
      _textureFramePool = new Experimental.TextureFramePool(imageSource.textureWidth, imageSource.textureHeight, TextureFormat.RGBA32, 10);
      
      // Setup annotation controller for drawing pose landmarks
      SetupAnnotationController(_poseLandmarkerResultAnnotationController, imageSource);
      _poseLandmarkerResultAnnotationController.InitScreen(imageSource.textureWidth, imageSource.textureHeight);
      
      // Image transformation options for flipping
      var transformationOptions = imageSource.GetTransformationOptions();
      var flipHorizontally = transformationOptions.flipHorizontally;
      var flipVertically = transformationOptions.flipVertically;
      var imageProcessingOptions = new Tasks.Vision.Core.ImageProcessingOptions(rotationDegrees: 0);
      
      AsyncGPUReadbackRequest req = default;
      var waitUntilReqDone = new WaitUntil(() => req.done);
      var result = PoseLandmarkerResult.Alloc(options.numPoses, options.outputSegmentationMasks);
      
      // Check GPU compatibility for optimized processing
      var canUseGpuImage = options.baseOptions.delegateCase == Tasks.Core.BaseOptions.Delegate.GPU &&
        SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 &&
        GpuManager.GpuResources != null;
      using var glContext = canUseGpuImage ? GpuManager.GetGlContext() : null;
      
      // Main loop for handling frames and running pose detection
      while (true)
      {
        // Handles pausing and resuming tracking
        if (isPaused)
        {
          DataBridge.Instance.isBodyControllerActive = false;
          DataBridge.Instance.isHeadControllerActive = false;
          yield return new WaitWhile(() => isPaused);
        }

        if (!DataBridge.Instance.isBodyControllerActive && !DataBridge.Instance.isHeadControllerActive)
        {
          DataBridge.Instance.isBodyControllerActive = true;
          DataBridge.Instance.isHeadControllerActive = true;
        }
        
        UpdateUI(imageSource);

        if (!_textureFramePool.TryGetTextureFrame(out var textureFrame))
        {
          yield return new WaitForEndOfFrame();
          continue;
        }

        var frameStartTime = Time.realtimeSinceStartup;
        
        // Process image frame based on GPU compatibility
        Image image;
        if (canUseGpuImage)
        {
          yield return new WaitForEndOfFrame();
          textureFrame.ReadTextureOnGPU(imageSource.GetCurrentTexture(), flipHorizontally, flipVertically);
          image = textureFrame.BuildGpuImage(glContext);
        }
        else
        {
          req = textureFrame.ReadTextureAsync(imageSource.GetCurrentTexture(), flipHorizontally, flipVertically);
          yield return waitUntilReqDone;

          if (req.hasError)
          {
            Debug.LogError("Failed to read texture from the image source, exiting...");
            break;
          }
          image = textureFrame.BuildCPUImage();
          textureFrame.Release();
        }

        // Run pose detection asynchronously
        taskApi.DetectAsync(image, GetCurrentTimestampMillisec(), imageProcessingOptions);
        
        UpdateFps(frameStartTime);
      }
    }
    
    // Updates FPS counter and UI text
    private void UpdateFps(float frameStartTime)
    {
      _timeElapsed += Time.realtimeSinceStartup - frameStartTime;
      _frameCount++;
      
      if (_timeElapsed >= 1.0f)
      {
        _fps = _frameCount / _timeElapsed;
        _fpsText.text = $"{_fps:F2} FPS";
        _timeElapsed = 0f;
        _frameCount = 0;
      }
    }

    // Callback function to handle pose landmark detection output
    private void OnPoseLandmarkDetectionOutput(PoseLandmarkerResult result, Image image, long timestamp)
    {
      if (result.poseLandmarks == null) return;
      
      var updateRate = DataBridge.Instance.updatesPerSecond;
      if (_fps <= 0 || updateRate <= 0) return;
      
      var framesPerUpdate = _fps / updateRate;
      if (_landmarkFrameCounter % (int)framesPerUpdate == 0)
      {
        if (config.drawSkeleton == DrawSkeletonInput.Enabled)
        {
          _poseLandmarkerResultAnnotationController.DrawLater(result);
        }
        var landmarks = result.poseLandmarks[0].landmarks;
        DataBridge.Instance.UpdateLandmarks(landmarks);
      }
      _landmarkFrameCounter++;
    }
    
    // Updates UI elements based on configuration settings
    private void UpdateUI(ImageSource imageSource)
    {
      if (config.isImageSourceVisible)
      {
        screen.Initialize(imageSource);
        _cameraFeedText.enabled = false;
      }
      else
      {
        screen.Disable();
        _cameraFeedText.enabled = true;
      }
      
      DataBridge.Instance.isMannequinActive = config.displayMannequin;
    }
  }
}
