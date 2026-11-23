using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FaceDetectMain : MonoBehaviour {

    private Nuwa.FaceRecognizeData[] mData = null;
    private bool mIsNeedCheck = false;

    public Text InfoText;
    private bool RecognizeAnswerClick = false;

    // Use this for initialization
    void Awake()
    {
        Nuwa.init();
    }


    public void isConnectRecognizeSystem(bool isConnected)
    {
        if (isConnected)
        {
            Nuwa.onFaceRecognize += ReconizeCheck;
        }
    }


    public void StartRecognizeClick()
    {
        Nuwa.onConnected += isConnectRecognizeSystem;
        Nuwa.startRecognition(Nuwa.NuwaRecognition.FACE_RECOGNITION);
        RecognizeAnswerClick = true;
        InfoText.text = "Start Recognize";
    }



    public void UnRegisterProcess()
    {
        Nuwa.stopRecognition();
        Nuwa.onFaceRecognize -= ReconizeCheck;
        Nuwa.onConnected -= isConnectRecognizeSystem;
        mIsNeedCheck = false;

        InfoText.text += "\nRecognizeSystem Disconnected";
    }

    public void RetuenToTitle()
    {
        UnRegisterProcess();
        UnityEngine.SceneManagement.SceneManager.LoadScene(ESceneConfig.Demo_Title.ToString());
    }



    // ReconizeCheck is called once per frame
    public void ReconizeCheck(Nuwa.FaceRecognizeData[] data)
    {
        if(RecognizeAnswerClick)
        {
            mData = data;
            mIsNeedCheck = true;
        }
    }


    private void Update()
    {
        if (mIsNeedCheck)
        {
            InfoText.text += "\nRecognizeSystem Connected ,setInfo";
            mIsNeedCheck = false;
            SetInfoData(mData);
        }
    }

    private void SetInfoData(Nuwa.FaceRecognizeData[] data)
    {
        if(data != null)
        {
            for(int i = 0; i < data.Length; i++)
            {
                InfoText.text += "\nid:" + data[i].idx + ", name:" + data[i].name + ", conf:" + data[i].conf + ", rect:" + JsonUtility.ToJson(data[i].rect);
            }
        }
        Debug.Log("FaceDetectMain, SetInfoData finish, UnRegisterProgress");

        UnRegisterProcess();
    }

}
