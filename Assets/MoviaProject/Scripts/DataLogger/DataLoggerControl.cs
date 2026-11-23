using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;    
public class DataLoggerControl : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown jointEntryLimitDropdown;
    [SerializeField] private TMP_Dropdown sessionPathDropdown;
    [SerializeField] private TMP_Dropdown timeIntervalDropdown;
    [SerializeField] private Toggle dataLoggerToggle;
    [SerializeField] private Toggle timeIntervalToggle;
    [SerializeField] private TMP_Text latestDataText;

    // Initialize UI element values
    public void Start()
    {
        UpdateUI();
    }

    // Update UI on method call
    private void UpdateUI()
    {
        jointEntryLimitDropdown.value = FindDropdownIndex(jointEntryLimitDropdown, DataLogger.Instance.GetMaxBufferSize().ToString());
        sessionPathDropdown.value = FindDropdownIndex(sessionPathDropdown, DataLogger.Instance.GetDateFormat());
        timeIntervalDropdown.value = FindDropdownIndex(timeIntervalDropdown, DataLogger.Instance.GetTimeIntervalRate().ToString());
        dataLoggerToggle.isOn = DataLogger.Instance.GetDataLoggerOn();
        timeIntervalToggle.isOn = DataLogger.Instance.GetTimeIntervalSave();
        latestDataText.text = GetLatestSavedData();
    }

    // Helper method for locating dropdown index
    private int FindDropdownIndex(TMP_Dropdown dropdown, string value)
    {
        for (int i = 0; i < dropdown.options.Count; i++)
        {
            if (dropdown.options[i].text == value)
            {
                return i;
            }
        }
        return 0;
    }

    // Turn Data Logger ON or OFF based on user toggle choice
    public void onDataLoggerToggleClick()
    {
        DataLogger.Instance.ToggleDataLogger(dataLoggerToggle.isOn);
    }

    // Update the input joint entry limit based on user dropdown choice
    public void onJointEntryLimitUpdate(int index)
    {
        DataLogger.Instance.UpdateMaxBufferSize(int.Parse(jointEntryLimitDropdown.options[index].text));
    }

    // Update the session path based on the user dropdown choice
    public void onSessionPathUpdate(int index)
    {
        DataLogger.Instance.UpdateSessionPath(sessionPathDropdown.options[index].text);
    }

    public void onTimeIntervalUpdate(int index)
    {
        DataLogger.Instance.UpdateTimeInterval(int.Parse(timeIntervalDropdown.options[index].text));
    }

    // Turn saving on Time Interval ON or OFF based on user toggle choice
    // On = Save on Time Interval, rather than on input joint entry count
    // Off = Do not save on Time Interval. Instead, save on input joint entry count
    public void onTimeIntervalToggleClick()
    {
        jointEntryLimitDropdown.interactable = !jointEntryLimitDropdown.interactable;
        timeIntervalDropdown.interactable = !timeIntervalDropdown.interactable;
        DataLogger.Instance.ToggleTimeInterval(timeIntervalToggle.isOn);
    }

    // Reset all Data Logger Menu options to default values
    public void onResetToDefaultClick()
    {
        // Reset Data Logger Toggle
        dataLoggerToggle.isOn = true;
        DataLogger.Instance.ToggleDataLogger(dataLoggerToggle.isOn);

        // Reset Max Buffer Size
        DataLogger.Instance.UpdateMaxBufferSize(int.Parse(jointEntryLimitDropdown.options[0].text));
        jointEntryLimitDropdown.value = 0;

        // Reset Session Path
        DataLogger.Instance.UpdateSessionPath(sessionPathDropdown.options[0].text);
        sessionPathDropdown.value = 0;

        // Reset Time Interval Dropdown
        DataLogger.Instance.UpdateTimeInterval(int.Parse(timeIntervalDropdown.options[0].text));
        timeIntervalDropdown.value = 0;

        // Reset Time Interval Toggle
        timeIntervalToggle.isOn = false;
        timeIntervalDropdown.interactable = false;
        jointEntryLimitDropdown.interactable = true;
        DataLogger.Instance.ToggleTimeInterval(timeIntervalToggle.isOn);
    }

    // Get the DataLogger base folder for Unity Editor or Android
    string GetBaseFolderDirectory()
    { 
        string directory = "";
        #if UNITY_ANDROID && !UNITY_EDITOR
                directory = Path.Combine(Application.persistentDataPath, "DataLogger");
        #else
                directory = Path.Combine(Application.dataPath, "DataLogger");
        #endif

        return directory;
    }

    // Get the Latest Saved JSON Data to be displayed in the Data Logger Menu
    string GetLatestSavedData()
    {
        // Find the DataLogger base folder
        string path = GetBaseFolderDirectory();

        // Find the most recent Session folder
        string mostRecentSession = Directory.GetDirectories(path)
            .OrderByDescending(dir => Directory.GetCreationTime(dir))
            .FirstOrDefault();

        // Check for valid Session folder
        if (string.IsNullOrEmpty(mostRecentSession))
        {
            return "";
        }

        // Find the most recent Data folder within most recent Session folder
        string mostRecentDataFolder = Directory.GetDirectories(mostRecentSession, "MannequinAngles")
            .OrderByDescending(dir => Directory.GetCreationTime(dir))
            .FirstOrDefault();

        // Check for valid Data folder
        if (string.IsNullOrEmpty(mostRecentDataFolder))
        {
            return "";
        }

        // Find the most recent JSON data file
        string mostRecentDataFile = Directory.GetFiles(mostRecentDataFolder, "*.json")
            .OrderByDescending(file => File.GetCreationTime(file))
            .FirstOrDefault();

        // Check for valid JSON data file
        if (string.IsNullOrEmpty(mostRecentDataFile))
        {
            return "";
        }

        string jsonText = File.ReadAllText(mostRecentDataFile); // Read in text from JSON data file into string
        int entryStartIndex = jsonText.IndexOf('{', (int)(jsonText.Length * 0.9)); // Find the most recent portion of the JSON data file to be displayed (starting at an entry)
        jsonText = jsonText.Substring(entryStartIndex); // Store this substring of recent JSON data

        // Return the JSON data text to be displayed in the Data Logger menu
        return jsonText; 
    }
}
