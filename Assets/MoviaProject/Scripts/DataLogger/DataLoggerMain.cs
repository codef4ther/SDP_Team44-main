using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;

public class DataLogger : MonoBehaviour
{
    // Data Logger Instance (Singleton)
    private static DataLogger _Instance;

    // Buffer Data
    private List<MannequinAngles> _mannequinAnglesBuffer = new List<MannequinAngles>();
    private List<LandmarkData> _landmarkDataBuffer = new List<LandmarkData>();

    private int MAX_BUFFER_SIZE = 500; // Maximum number of entries allowed in a buffer
    private bool DATA_LOGGER_ON = true; // Data Logger can be on (true) or off (false)
    private bool TIME_INTERVAL_SAVE = false; // Save buffer data in time intervals rather than entry count
    private float timeInterval = 10f; // Time interval (10 seconds)
    private float lastSaveTime = 0f; // Store last time saved when using Time Interval
    private string dateFormat = "yyyyMMdd_HHmmss_ffff"; // Store current date format
    private string _sessionPath = Path.Combine("DataLogger", $"{DateTime.Now:yyyyMMdd_HHmmss_ffff}-Session"); // Session Path to store data collected by the Data Logger module

    // Data Logger Instance
    public static DataLogger Instance
    {
        get
        {
            if (_Instance == null)
            {
                _Instance = FindObjectOfType<DataLogger>();

                if (_Instance == null)
                {
                    GameObject singletonObject = new GameObject("DataLogger");
                    _Instance = singletonObject.AddComponent<DataLogger>();
                }
            }
            return _Instance;
        }
    }

    // Awake()
    void Awake()
    {
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _Instance = this;

            DontDestroyOnLoad(gameObject);
        }
    }

    // Update()
    private void Update()
    {
        // If Time Interval saving is ON, check the current time against last time saved.
        // If exceeded and the buffer is not empty, save the data to storage
        // Debug.Log($"DATA LOGGER CONFIG: \n Data Logger Enabled: {DATA_LOGGER_ON} \n Time Inverval Saving: {TIME_INTERVAL_SAVE} \n Time Interval Rate: {timeInterval} \n Date Format: {dateFormat} \n Buffer Size: {MAX_BUFFER_SIZE}");
        if (TIME_INTERVAL_SAVE)
        {
            if ((Time.time - lastSaveTime >= timeInterval) && (_mannequinAnglesBuffer.Count > 0))
            {
                SaveBufferData(_mannequinAnglesBuffer);
                SaveBufferData(_landmarkDataBuffer);
                lastSaveTime = Time.time;
            }
        }
    }

    // Toggle Data Logger ON or OFF
    public void ToggleDataLogger(bool state)
    {
        DATA_LOGGER_ON = state;
    }

    // Update Max Buffer Size (Joint Entry Limit Size)
    public void UpdateMaxBufferSize(int maxBuffSize)
    {
        MAX_BUFFER_SIZE = maxBuffSize;
    }

    // Update the Session path for data saved to memory
    public void UpdateSessionPath(string format)
    {
        dateFormat = format;
        _sessionPath = Path.Combine("DataLogger", DateTime.Now.ToString(dateFormat) + "-Session");
    }

    // Update Time Interval for Time Interval Saving
    public void UpdateTimeInterval(int inputTimeInterval)
    {
        timeInterval = inputTimeInterval;
    }

    // Toggle Time Interval save ON or OFF
    // Time Interval ON means that data will be stored based on time rather than number of input joint entries
    public void ToggleTimeInterval(bool state)
    {
        TIME_INTERVAL_SAVE = state;
    }

    // ===============
    // LogMannequinData: Store joint angle data received from the Mannequin Control module
    // Add the joint angle data to the Mannequin Angles buffer. Write the data once the buffer has been filled
    // ===============
    public void LogMannequinData(List<float> inputData)
    {
        if (DATA_LOGGER_ON)
        {
            MannequinAngles mannequinAnglesEntry = new MannequinAngles(
                // Neck
                inputData[0], inputData[1],
                // Right Arm
                inputData[2], inputData[3], inputData[4], inputData[5],
                // Left Arm
                inputData[6], inputData[7], inputData[8], inputData[9]);

            _mannequinAnglesBuffer.Add(mannequinAnglesEntry);

            // Write Mannequin joint angle data once the buffer has been filled
            if (_mannequinAnglesBuffer.Count > MAX_BUFFER_SIZE && (!TIME_INTERVAL_SAVE)) { SaveBufferData(_mannequinAnglesBuffer); }
        }
    }

    // ===============
    // LogLandmarkData: Store landmark data received from the Data Bridge
    // Add the landmark data to the Landmark Data buffer. Write the data once the buffer has been filled
    // ===============
    public void LogLandmarkData(List<Vector3> inputData)
    {
        if (DATA_LOGGER_ON)
        {
            LandmarkData landmarkDataEntry = new LandmarkData(
                // Nose
                inputData[(int)PoseLandmarks.Nose],
                // Right Arm
                inputData[(int)PoseLandmarks.RightShoulder], inputData[(int)PoseLandmarks.RightElbow], inputData[(int)PoseLandmarks.RightWrist],
                // Left Arm
                inputData[(int)PoseLandmarks.LeftShoulder], inputData[(int)PoseLandmarks.LeftElbow], inputData[(int)PoseLandmarks.LeftWrist]);

            _landmarkDataBuffer.Add(landmarkDataEntry);

            // Write Landmark data once the buffer has been filled
            if (_landmarkDataBuffer.Count > MAX_BUFFER_SIZE && (!TIME_INTERVAL_SAVE)) { SaveBufferData(_landmarkDataBuffer); }
        }
    }

    // ===============
    // SaveBufferData
    // Write the data from the input buffer into a JSON file
    // ===============
    private void SaveBufferData<T>(List<T> inputBuffer)
    {

        string bufferName = typeof(T).Name; // Name of the buffer
        print(bufferName);
        

        string directory; // Directory for specific entry folder (within current Session, named after buffer name)
        #if UNITY_ANDROID && !UNITY_EDITOR
                directory = Path.Combine(Application.persistentDataPath, _sessionPath, bufferName);
        #else
                directory = Path.Combine(Application.dataPath, _sessionPath, bufferName);
        #endif

        if (!Directory.Exists(directory)) // Create directory if it does not exist
        {
            Directory.CreateDirectory(directory);
        }

        string filePath = Path.Combine(directory, $"{DateTime.Now:yyyyMMdd_HHmmss_ffff}-{bufferName}.json"); // Filepath for buffer data, based on current time and buffer name

        string jsonString = JsonUtility.ToJson(new BufferWrapper<T>(inputBuffer), true); // Prepare JSON string to write data into JSON file
        File.WriteAllText(filePath, jsonString); // Write the buffer data to the JSON file

        Debug.Log($"{bufferName} data saved to {filePath}"); // Log that data has been saved

        inputBuffer.Clear(); // Clear the current buffer data to prepare for new entries
    }

    // ===============
    // Retrieval methods
    // ===============
    public bool GetDataLoggerOn()
    {
        return DATA_LOGGER_ON;
    }

    public bool GetTimeIntervalSave()
    {
        return TIME_INTERVAL_SAVE;
    }

    public float GetTimeIntervalRate()
    {
        return timeInterval;
    }

    public int GetMaxBufferSize()
    {
        return MAX_BUFFER_SIZE;
    }

    public string GetDateFormat()
    {
        return dateFormat;
    }
}

// ===============
// BUFFER WRAPPER: Converting input list of buffer data to usable JSON format
// ===============
[System.Serializable]
public class BufferWrapper<T>
{
    public List<T> data;

    public BufferWrapper(List<T> bufferData)
    {
        data = bufferData;
    }
};

// ===============
// ENTRY DATA
// ===============

// Mannequin Angles
[System.Serializable]
public class MannequinAngles
{
    // Neck, Right Arm, Left Arm, Timestamp
    public float neckY, neckZ,
                 rShoulderZ, rShoulderY, rShoulderX, rElbow,
                 lShoulderZ, lShoulderY, lShoulderX, lElbow,
                 timestamp;

    // Constructor
    public MannequinAngles(float neckY, float neckZ,
                                float rShoulderZ, float rShoulderY, float rShoulderX, float rElbow,
                                float lShoulderZ, float lShoulderY, float lShoulderX, float lElbow)
    {
        this.neckY = neckY; this.neckZ = neckZ;
        this.rShoulderZ = rShoulderZ; this.rShoulderY = rShoulderY; this.rShoulderX = rShoulderX; this.rElbow = rElbow;
        this.lShoulderZ = lShoulderZ; this.lShoulderY = lShoulderY; this.lShoulderX = lShoulderX; this.lElbow = lElbow;
        timestamp = Environment.TickCount / 1000f;
    }

    // ToString() override
    public override string ToString()
    {
        return $"neckY: {neckY}\n" + $"neckZ: {neckZ}\n" +
            $"rShoulderZ: {rShoulderZ}\n" + $"rShoulderY: {rShoulderY}\n" + $"rShoulderX: {rShoulderX}\n" + $"rElbow: {rElbow}\n" +
            $"lShoulderZ: {lShoulderZ}\n" + $"lShoulderY: {lShoulderY}\n" + $"lShoulderX: {lShoulderX}\n" + $"lElbow: {lElbow}\n";
    }
};

// Landmark Data
[System.Serializable]
public class LandmarkData
{
    // Nose, Right Arm, Left Arm, Timestamp
    public Vector3 nose,
                 rShoulder, rElbow, rWrist,
                 lShoulder, lElbow, lWrist;
    public float timestamp;

    // Constructor
    public LandmarkData(Vector3 nose, 
                        Vector3 rShoulder, Vector3 rElbow, Vector3 rWrist,
                        Vector3 lShoulder, Vector3 lElbow, Vector3 lWrist)
    {
        this.nose = nose;
        this.rShoulder = rShoulder; this.rElbow = rElbow; this.rWrist = rWrist;
        this.lShoulder = lShoulder; this.lElbow = lElbow; this.lWrist = lWrist;
        timestamp = Environment.TickCount / 1000f;
    }

    // ToString() override
    public override string ToString()
    {
        return $"nose: {nose}\n" +
            $"rShoulderZ: {rShoulder}\n" + $"rShoulderY: {rElbow}\n" + $"rShoulderX: {rWrist}\n" +
            $"lShoulderZ: {lShoulder}\n" + $"lShoulderY: {lElbow}\n" + $"lShoulderX: {lWrist}\n";
    }
};