using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class MixUnderstandRecognition : MonoBehaviour
{
    public string mi_Name;
    public string[] values;

    public Action<Nuwa.NuwaVoiceRecognition> trueEvent;
    public Action<Nuwa.ResultType, string> falseEvent;
    public Action<bool, Nuwa.ResultType, string> mixUnderstandEvent;

    public Action<string> startEvent;

    private void Start()
    {
        GameObject.Find("ButtonGroup").transform.Find("Start").GetComponent<Button>().onClick.AddListener(Register);
        GameObject.Find("ButtonGroup").transform.Find("Stop").GetComponent<Button>().onClick.AddListener(StopListen);
    }

    void OnGrammarState(bool isError, string info)
    {
        Debug.Log(string.Format("OnGrammarState isError = {0} , info = {1}", isError, info));
        Nuwa.startMixUnderstand();
    }

    void MixUnderstandFunction(bool isError, Nuwa.ResultType resultType, string json)
    {
        mixUnderstandEvent.Invoke(isError, resultType, json);
        RemoveVoiceRecognition();
    }

    void TrueFunction(Nuwa.NuwaVoiceRecognition recognitionInfo)
    {
        trueEvent.Invoke(recognitionInfo);
        RemoveVoiceRecognition();
    }

    void FalseFunction(Nuwa.ResultType resultType, string json)
    {
        falseEvent.Invoke(resultType, json);
        RemoveVoiceRecognition();
    }


    public void RegisterVoiceRecognition()
    {
        Nuwa.onMixUnderstandComplete += MixUnderstandFunction;
        Nuwa.onLocalCommandComplete += TrueFunction;
        Nuwa.onLocalCommandException += FalseFunction;
        Nuwa.onGrammarState += OnGrammarState;
    }

    public void RemoveVoiceRecognition()
    {
        Debug.Log("Remove Voice Recognition");

        Nuwa.onMixUnderstandComplete -= MixUnderstandFunction;
        Nuwa.onLocalCommandComplete -= TrueFunction;
        Nuwa.onLocalCommandException -= FalseFunction;
        Nuwa.onGrammarState -= OnGrammarState;
    }

    #region Button Event
    public void StopListen()
    {
        Debug.Log("關閉聆聽");
        Nuwa.stopListen();
        RemoveVoiceRecognition();
    }

    public void Register()
    {
        Debug.Log("字串加入 Local Command");
        string ans = "";
        foreach (string str in values)
            ans = ans + "," + str;

        Nuwa.prepareGrammarToRobot(mi_Name, values);

        string s = ans == "" ? "沒有註冊字串" : "註冊字串:";
        string textContent = string.Format("開始MixUnderstand \n {0} {1}", s, ans);
        startEvent(textContent);

        RegisterVoiceRecognition();
    }

    public void ReturnTitle()
    {
        Nuwa.stopListen();
        RemoveVoiceRecognition();

        StartCoroutine(DelayBack());
    }
    #endregion

    IEnumerator DelayBack()
    {
        yield return null;
        UnityEngine.SceneManagement.SceneManager.LoadScene(ESceneConfig.Demo_Title.ToString());
    }
}
