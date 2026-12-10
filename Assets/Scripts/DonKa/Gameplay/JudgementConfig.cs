using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Judgement Config", fileName = "JudgementConfig")]
    public class JudgementConfig : ScriptableObject
    {
        public float goodWindowMs = 25f;
        public float okWindowMs = 75f;
        public float badWindowMs = 108f;
        public float doubleHitWindowMs = 30f;
        public int goodPoint = 1000;
        public int okPoint = 500;

        [Header("Note dài")]
        public int rollPoint = 300;        // mỗi lần đập drumroll hoặc balloon (drumroll lớn nhân đôi)
        public int balloonPoint = 5000;    // thưởng khi balloon nổ

        void OnValidate()
        {
            okWindowMs = Mathf.Max(okWindowMs, goodWindowMs);
            badWindowMs = Mathf.Max(badWindowMs, okWindowMs);
        }
    }
}