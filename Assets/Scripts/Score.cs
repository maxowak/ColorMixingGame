using UnityEngine;
using System;

public class Score : IComparable
{
    public string playerName;
    public int score;
    public string date;

    public Score(string playerName, int score)
    {
        this.playerName = playerName;
        this.score = score;
        this.date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
    }

    public int CompareTo(object other)
    {
        if (other == null) return 1;

        Score otherScore = other as Score;
        return otherScore.score - this.score;
    }
}
