using TMPro;
using UnityEngine;

namespace DonKa
{
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField] JudgementSystem judgement;
        [SerializeField] TMP_Text scoreText;
        [SerializeField] TMP_Text comboText;
        [SerializeField] TMP_Text judgementText;

        Scores scores;

        void Awake()
        {
            scores = new Scores(judgement.Config);
        }

        void OnEnable()
        {
            judgement.OnJudged += OnJudged;
            judgement.OnBonusScore += OnBonusScore;
            Refresh();
        }

        void OnDisable()
        {
            judgement.OnJudged -= OnJudged;
            judgement.OnBonusScore -= OnBonusScore;
        }

        void OnJudged(Judgement j, double deltaMs)
        {
            scores.Apply(j);
            Debug.Log($"Đã chấm: {scores.GoodCount + scores.OkCount + scores.BadCount + scores.MissCount}");
            Refresh();

            //judgementText.text = j == Judgement.Miss ? "Miss" : $"{j} ({deltaMs:+0;-0;0} ms)";
        }

        void OnBonusScore(int points)
        {
            scores.AddBonus(points);
            Refresh();
        }

        void Refresh()
        {
            scoreText.SetText("{0}", scores.Score);
            comboText.SetText("{0}", scores.Combo);
        }
    }
}