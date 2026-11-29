using UnityEngine;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Label Rule", fileName = "LabelRule")]
    public class LabelRule : ScriptableObject
    {
        public float shortBelowBeats = 0.9f;

        /// Trả về mảng song song với chart.notes: phần tử i là nhãn của note i.
        public LabelVariant[] Classify(ChartData chart)
        {
            var notes = chart.notes;
            var result = new LabelVariant[notes.Count];

            for (int i = 0; i < notes.Count; i++)
            {
                // Note cuối bài, hoặc không có note sau: nhãn đầy đủ
                if (i + 1 >= notes.Count)
                {
                    result[i] = LabelVariant.Full;
                    continue;
                }

                double gapMs = notes[i + 1].timeMs - notes[i].timeMs;
                double beatMs = chart.GetBeatLengthAt(notes[i].timeMs);

                result[i] = gapMs / beatMs < shortBelowBeats ? LabelVariant.Short : LabelVariant.Full;
            }

            return result;
        }
    }
}