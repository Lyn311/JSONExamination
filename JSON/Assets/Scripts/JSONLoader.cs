using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;
using TMPro;

public class JSONLoader : MonoBehaviour
{
    public TextMeshProUGUI categoryText;
    public TextMeshProUGUI questionText;

    void Start()
    {
        Debug.Log("Script Successfully Loaded");
        StartCoroutine(GetJsonFromUrl("https://opentdb.com/api.php?amount=1", JSONReceiver0));
    }

    IEnumerator GetJsonFromUrl(string url, System.Action<string> callback)
    {
        UnityWebRequest www = UnityWebRequest.Get(url);

        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        string jsonResult;

        if (www.result != UnityWebRequest.Result.Success)
        {  
            Debug.Log("Failed to request API");
            jsonResult = www.error;
        }
        else
        {
            jsonResult = www.downloadHandler.text;
            callback(jsonResult);
        }

        www.Dispose();

    }


    public void JSONReceiver0(string jsonResult)
    {
        TriviaReceiver receiver = JsonUtility.FromJson<TriviaReceiver>(jsonResult);

        if (receiver != null && receiver.results != null)
        {
            var question = receiver.results[0];
            categoryText.text = "Category: " + question.category;
            questionText.text = question.question;
            Debug.Log(question.correct_answer);

        }
        else
        {
            Debug.Log("Failed to parse JSON: " + jsonResult);
        }


    }
}
