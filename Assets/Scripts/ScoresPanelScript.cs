using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoresPanelScript : MonoBehaviour
{
    List<Score> scores = new List<Score>();
    public GameObject scoreNameDate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string destination = Application.persistentDataPath + "/scores.dat";
        Debug.Log(destination);
        StreamReader reader = new StreamReader(destination);
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            scores.Add(JsonUtility.FromJson<Score>(line));
        }
        reader.Close();
        Debug.Log(scores.Count);
        scores.Sort();
        Debug.Log(scores[0].score);
        foreach (Score score in scores) 
        {
            GameObject go;
            go = Instantiate(scoreNameDate) as GameObject;
            go.transform.parent = transform;
            go.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
            TMP_Text playerNameText = go.transform.GetChild(0).gameObject.GetComponent<TMP_Text>();
            TMP_Text playerScoreText = go.transform.GetChild(1).gameObject.GetComponent<TMP_Text>();
            TMP_Text dateText = go.transform.GetChild(2).gameObject.GetComponent<TMP_Text>();
            playerNameText.text = score.playerName;
            playerScoreText.text = score.score.ToString();
            dateText.text = score.date;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
