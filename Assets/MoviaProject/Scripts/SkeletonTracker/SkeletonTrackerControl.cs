using UnityEngine;
using UnityEngine.UI;
using Mediapipe.Unity.UI;

namespace Mediapipe.Unity.PoseLandmarkDetection.UI
{
  public class SkeletonTrackerControl : ModalContents
  {
    [SerializeField] private Dropdown _delegateInput;
    [SerializeField] private Dropdown _modelSelectionInput;
    [SerializeField] private Dropdown _drawSkeletonInput;
    private Toggle _isImageSourceVisibleInput;
    private Toggle _displayMannequinInput;
    private SkeletonTrackerConfig _config;
    private bool _isChanged;

    // Initializes the configuration settings by retrieving the SkeletonTrackerRunner component
    // and setting up UI elements.
    public void Start()
    {
      _config = GameObject.Find("Solution").GetComponent<SkeletonTrackerRunner>().config;
      Debug.Log(_config);
      InitializeContents();
    }

    // Closes the modal and resumes previous operations, updating the configuration if changes were made.
    public override void Exit() => GetModal().CloseAndResume(_isChanged);

    // Updates the delegate used for processing based on the dropdown selection.
    private void SwitchDelegate()
    {
      _config.@delegate = (Tasks.Core.BaseOptions.Delegate)_delegateInput.value;
      _isChanged = true;
    }

    // Updates the model type for skeleton tracking based on user selection.
    private void SwitchModelType()
    {
      _config.model = (SkeletonTrackerModelType)_modelSelectionInput.value;
      _isChanged = true;
    }

    // Toggles whether the skeleton should be drawn in the UI.
    // If the skeleton is hidden, ensures the image source visibility is enabled.
    private void SwitchDrawSkeleton()
    {
      _config.drawSkeleton = (DrawSkeletonInput)_drawSkeletonInput.value;
      if (!_config.isImageSourceVisible)
      {
        _config.isImageSourceVisible = true;
        _isImageSourceVisibleInput.isOn = _config.isImageSourceVisible;
      }
      _isImageSourceVisibleInput.enabled = _config.drawSkeleton == DrawSkeletonInput.Disabled;
      SetToggleTheme();
      _isChanged = true;
    }

    // Toggles the visibility of the image source.
    private void ToggleIsImageSourceVisible()
    {
      _config.isImageSourceVisible = _isImageSourceVisibleInput.isOn;
      _isChanged = true;
    }

    // Toggles whether the mannequin should be displayed in place of a live image.
    private void ToggleDisplayMannequin()
    {
      _config.displayMannequin = _displayMannequinInput.isOn;
      _isChanged = true;
    }

    // Initializes the UI dropdowns and toggles with the current configuration values.
    private void InitializeContents()
    {
      InitializeDelegate();
      InitializeModelSelection();
      InitializeDrawSkeleton();
      InitializeIsImageSourceVisible();
      InitializeDisplayMannequin();
    }

    private void InitializeDelegate()
    {
      InitializeDropdown<Tasks.Core.BaseOptions.Delegate>(_delegateInput, _config.@delegate.ToString());
      _delegateInput.onValueChanged.AddListener(delegate { SwitchDelegate(); });
    }

    private void InitializeModelSelection()
    {
      InitializeDropdown<SkeletonTrackerModelType>(_modelSelectionInput, _config.modelName);
      _modelSelectionInput.onValueChanged.AddListener(delegate { SwitchModelType(); });
    }

    private void InitializeDrawSkeleton()
    {
      InitializeDropdown<DrawSkeletonInput>(_drawSkeletonInput, _config.drawSkeleton.GetDescription());
      _drawSkeletonInput.onValueChanged.AddListener(delegate { SwitchDrawSkeleton(); });
    }

    private void InitializeIsImageSourceVisible()
    {
      _isImageSourceVisibleInput = gameObject.transform.Find("Scroll View/Viewport/Contents/Is Image Source Visible/Toggle").gameObject.GetComponent<Toggle>();
      _isImageSourceVisibleInput.isOn = _config.isImageSourceVisible;
      _isImageSourceVisibleInput.onValueChanged.AddListener(delegate { ToggleIsImageSourceVisible(); });
      _isImageSourceVisibleInput.enabled = _config.drawSkeleton == DrawSkeletonInput.Disabled;
      SetToggleTheme();
    }

    private void InitializeDisplayMannequin()
    {
      _displayMannequinInput = gameObject.transform.Find("Scroll View/Viewport/Contents/Use Mannequin/Toggle").gameObject.GetComponent<Toggle>();
      _displayMannequinInput.isOn = _config.displayMannequin;
      _displayMannequinInput.onValueChanged.AddListener(delegate { ToggleDisplayMannequin(); });
    }

    // Updates the UI theme for the image source visibility toggle based on its enabled state.
    private void SetToggleTheme()
    {
      var text = gameObject.transform.Find("Scroll View/Viewport/Contents/Is Image Source Visible/Text").gameObject.GetComponent<Text>();
      text.color = _isImageSourceVisibleInput.enabled ? UnityEngine.Color.black : UnityEngine.Color.gray;
      var background = gameObject.transform.Find("Scroll View/Viewport/Contents/Is Image Source Visible/Toggle/Background").gameObject.GetComponent<UnityEngine.UI.Image>();
      background.color = _isImageSourceVisibleInput.enabled ? UnityEngine.Color.white : UnityEngine.Color.gray;
    }
  }
}
