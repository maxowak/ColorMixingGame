using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;
using TMPro;
using UnityEngine.SceneManagement;

public class GameScript : MonoBehaviour
{
    [SerializeField] GameObject roundResult;
    [SerializeField] GameObject gameResult;
    public int score, roundScore, round;
    public float time, x1, x2, y1, y2, z1, z2, a1, a2, b1, b2, L1, L2, deltaE, colorDistance;
    public GoalScript gs;
    public WorkspaceScript ws;
    public BrushScript bs;
    public TMP_Text scoreText, timeText, roundSummaryText, roundTimeText, roundScoreText, deltaEText, achivedColorText, goalColorText, gameScoreText, playerNameText;
    public const float MAX_SCORE = 1000.0f;
    public const float TIME_OUT = 300.0f;
    public const int MAX_ROUNDS = 6;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        round = 1;
        score = 0;
        Reset();
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        SetTexts();
    }

    public void FinishRound()
    {
        colorDistance = Mathf.Min(ColorDistance(gs.spriteRenderer.color, ws.spriteRenderer.color), 100.0f);
        roundScore = (int)(ScoreFromTime(time)*((100 - colorDistance)/100.0f));
        score += roundScore;
        Debug.Log("Round finished." +
            "\nTime: " + time +
            "\nRound score: " + roundScore +
            "\nTotal score: " + score +
            "\nDelta E: " + colorDistance);
        ShowRoundResults();
        round++;
        Reset();
    }

    float ScoreFromTime(float t) 
    {
        if (t >= TIME_OUT)
            return 0.0f;
        return MAX_SCORE * (Mathf.Pow(TIME_OUT - t, 2) / Mathf.Pow(TIME_OUT, 2));
    }


    //CIE76
    float ColorDistance(Color color1, Color color2)
    {
        //rbg to xyz
        //https://www.easyrgb.com/en/math.php (Standard-RGB -> XYZ)
        x1 = (0.4124f * V(color1.r) + 0.3576f * V(color1.g) + 0.1805f * V(color1.b)) * 100.0f;
        y1 = (0.2126f * V(color1.r) + 0.7152f * V(color1.g) + 0.0722f * V(color1.b)) * 100.0f;
        z1 = (0.0193f * V(color1.r) + 0.1192f * V(color1.g) + 0.9505f * V(color1.b)) * 100.0f;
        //Debug.Log("x1 = " + x1 + " y1 = " + y1 + " z1 = " + z1);

        x2 = (0.4124f * V(color2.r) + 0.3576f * V(color2.g) + 0.1805f * V(color2.b)) * 100.0f;
        y2 = (0.2126f * V(color2.r) + 0.7152f * V(color2.g) + 0.0722f * V(color2.b)) * 100.0f;
        z2 = (0.0193f * V(color2.r) + 0.1192f * V(color2.g) + 0.9505f * V(color2.b)) * 100.0f;
        //Debug.Log("x2 = " + x2 + " y2 = " + y2 + " z2 = " + z2);

        //xyz to Lab
        //https://en.wikipedia.org/wiki/CIELAB_color_space#Converting_between_CIELAB_and_CIEXYZ_coordinates
        float Xn = 95.0489f, Yn = 100.0f, Zn = 108.8840f;

        L1 = 116.0f * f(y1 / Yn) - 16.0f;
        a1 = 500.0f * (f(x1 / Xn) - f(y1 / Yn));
        b1 = 200.0f * (f(y1 / Yn) - f(z1 / Zn));
        //Debug.Log("L1 = " + L1 + " a1 = " + a1 + " b1 = " + b1);

        L2 = 116.0f * f(y2 / Yn) - 16.0f;
        a2 = 500.0f * (f(x2 / Xn) - f(y2 / Yn));
        b2 = 200.0f * (f(y2 / Yn) - f(z2 / Zn));
        //Debug.Log("L2 = " + L2 + " a2 = " + a2 + " b2 = " + b2);

        //CIE76
        //https://en.wikipedia.org/wiki/Color_difference#CIE76
        deltaE = Mathf.Sqrt(Mathf.Pow(L2 - L1, 2) + Mathf.Pow(a2 - a1, 2) + Mathf.Pow(b2 - b1, 2));

        return deltaE;
    }

    float V( float v)
    {
        if (v <= 0.04045)
            return v / 12.92f;
        else
            return Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }

    float f(float t)
    {
        float delta = 6.0f / 29.0f;
        if (t > Mathf.Pow((delta),3))
        {
            return Mathf.Pow(t, (1.0f / 3.0f));
        }
        else
        {
            return (t * Mathf.Pow(delta,-2)) / 3.0f + 4.0f / 29.0f;
        }
    }

    void ShowRoundResults()
    {
        roundResult.SetActive(true);
        Time.timeScale = 0f;
        Color gsColor = gs.spriteRenderer.color;
        Color wsColor = ws.spriteRenderer.color;
        roundSummaryText.text = "Podsumowanie rundy " + round.ToString();
        roundScoreText.text = "Wynik: " + roundScore.ToString();
        roundTimeText.text = "Czas: " + ((int)time).ToString();
        deltaEText.text = "\u0394E: " + colorDistance.ToString();
        achivedColorText.text = "Uzyskany kolor" +
            "\nR:" + ((int)(wsColor.r * 255.0f)).ToString() +
            "\nG:" + ((int)(wsColor.g * 255.0f)).ToString() +
            "\nB:" + ((int)(wsColor.b * 255.0f)).ToString();
        goalColorText.text = "Docelowy kolor" +
            "\nR:" + ((int)(gsColor.r * 255.0f)).ToString() +
            "\nG:" + ((int)(gsColor.g * 255.0f)).ToString() +
            "\nB:" + ((int)(gsColor.b * 255.0f)).ToString();
    }

    void CloseRoundResults()
    {
        roundResult.SetActive(false);
        Time.timeScale = 1f;
        if (round > MAX_ROUNDS)
        {
            ShowGameResult();
        }
    }

    void ShowGameResult()
    {
        gameResult.SetActive(true);
        gameScoreText.text = "Wynik: " + score.ToString();
    }

    void SaveScoreAndExit()
    {
        SaveScoreToFile();
        gameResult.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }

    void SaveScoreToFile()
    {
        Score saveScore = new Score(playerNameText.text, (int)score);
        Debug.Log(saveScore.playerName + saveScore.score + saveScore.date);

        string destination = Application.persistentDataPath + "/scores.dat";
        Debug.Log(destination);
        StreamWriter writer = new StreamWriter(destination,true);
        writer.WriteLine(JsonUtility.ToJson(saveScore));
        writer.Close();
    }

    void SetTexts()
    {
        scoreText.text = "Wynik: " + score.ToString();
        timeText.text = "Czas: " + ((int)time).ToString();
    }

    void Reset()
    {
        time = 0.0f;
        SetTexts();
        gs.RandomiseColor();
        ws.Clear();
        bs.Clear();
        for (int i = 1; i <= 8; i++)
        {
            GameObject.Find("ColorPicker" + i.ToString()).GetComponent<ColorPickerScript>().Reset();
        }
    }
}
