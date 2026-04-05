using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

[System.Serializable]
public class TriviaQuestion
{
    public string category;
    public string question;
    public string correct_answer;
    public List<string> incorrect_answers;
}

[System.Serializable]
public class TriviaReceiver
{
    public int response_code;
    public List<TriviaQuestion> results;
}
