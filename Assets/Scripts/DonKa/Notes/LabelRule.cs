using UnityEngine;
using System;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Label Rule", fileName = "LabelRule")]
    public class LabelRule : ScriptableObject
    {
        public float shortBelowBeats = 0.9f;

        public LabelVariant[] Classify(ChartDataSO chart)
        {
            if (chart == null) throw new ArgumentNullException(nameof(chart));
            if (chart.notes == null)
                throw new InvalidOperationException($"Chart '{chart.name}' has no note list.");

            var notes = chart.notes;
            var result = new LabelVariant[notes.Count];

            for (int i = 0; i < notes.Count; i++)
            {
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