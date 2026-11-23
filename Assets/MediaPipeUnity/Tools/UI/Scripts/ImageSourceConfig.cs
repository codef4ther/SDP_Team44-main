// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;

namespace Mediapipe.Unity.UI
{
  public class ImageSourceConfig : ModalContents
  {
    private const string _SourcePath = "Scroll View/Viewport/Contents/Source/Dropdown";
    private const string _ResolutionPath = "Scroll View/Viewport/Contents/Resolution/Dropdown";
    private const string _IsHorizontallyFlippedPath = "Scroll View/Viewport/Contents/IsHorizontallyFlipped/Toggle";

    private Dropdown _sourceInput;
    private Dropdown _resolutionInput;
    private Toggle _isHorizontallyFlippedInput;

    private bool _isChanged;

    private void Start()
    {
      InitializeContents();
    }

    public override void Exit()
    {
      GetModal().CloseAndResume(_isChanged);
    }

    private void InitializeContents()
    {
      InitializeSource();
      InitializeResolution();
      InitializeIsHorizontallyFlipped();
    }

    private void InitializeSource()
    {
      _sourceInput = gameObject.transform.Find(_SourcePath).gameObject.GetComponent<Dropdown>();
      _sourceInput.ClearOptions();
      _sourceInput.onValueChanged.RemoveAllListeners();

      var imageSource = ImageSourceProvider.ImageSource;
      var sourceNames = imageSource.sourceCandidateNames;

      if (sourceNames == null)
      {
        _sourceInput.enabled = false;
        return;
      }

      var options = new List<string>(sourceNames);
      _sourceInput.AddOptions(options);

      var currentSourceName = imageSource.sourceName;
      var defaultValue = options.FindIndex(option => option == currentSourceName);

      if (defaultValue >= 0)
      {
        _sourceInput.value = defaultValue;
      }

      _sourceInput.onValueChanged.AddListener(delegate
      {
        imageSource.SelectSource(_sourceInput.value);
        _isChanged = true;
        InitializeResolution();
      });
    }

    private void InitializeResolution()
    {
      _resolutionInput = gameObject.transform.Find(_ResolutionPath).gameObject.GetComponent<Dropdown>();
      _resolutionInput.ClearOptions();
      _resolutionInput.onValueChanged.RemoveAllListeners();

      var imageSource = ImageSourceProvider.ImageSource;
      var resolutions = imageSource.availableResolutions;

      if (resolutions == null)
      {
        _resolutionInput.enabled = false;
        return;
      }

      var options = resolutions.Select(resolution => resolution.ToString()).ToList();

      var defaultResolution = new ImageSource.ResolutionStruct { width = 720, height = 480 };
      var defaultResolutionStr = defaultResolution.ToString();

      if (!options.Contains(defaultResolutionStr))
      {
        defaultResolutionStr = imageSource.resolution.ToString();
      }

      _resolutionInput.AddOptions(options);

      var defaultValue = options.FindIndex(option => option == defaultResolutionStr);

      if (defaultValue >= 0)
      {
        _resolutionInput.value = defaultValue;
        imageSource.SelectResolution(defaultValue);
        _isChanged = true;
      }

      _resolutionInput.onValueChanged.AddListener(delegate
      {
        imageSource.SelectResolution(_resolutionInput.value);
        _isChanged = true;
      });
    }

    private void InitializeIsHorizontallyFlipped()
    {
      _isHorizontallyFlippedInput = gameObject.transform.Find(_IsHorizontallyFlippedPath).gameObject.GetComponent<Toggle>();

      var imageSource = ImageSourceProvider.ImageSource;
      _isHorizontallyFlippedInput.isOn = imageSource.isHorizontallyFlipped;
      _isHorizontallyFlippedInput.onValueChanged.AddListener(delegate
      {
        imageSource.isHorizontallyFlipped = _isHorizontallyFlippedInput.isOn;
        _isChanged = true;
      });
    }
  }
}
