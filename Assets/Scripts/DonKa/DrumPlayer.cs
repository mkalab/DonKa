using UnityEngine;

namespace DonKa
{
    public class DrumPlayer : MonoBehaviour
    {
        [SerializeField] private JudgementSystem judgement;

        void OnEnable() { judgement.OnDrumResolved += OnDrumResolved; }
        void OnDisable() { judgement.OnDrumResolved -= OnDrumResolved; }

        void OnDrumResolved(DrumInput drum, NoteType? matchedNote)
        {
            AudioManager audio = AudioManager.Instance;
            if (audio == null) return;

            bool hitBigNote = matchedNote == NoteType.BigDon || matchedNote == NoteType.BigKa;

            AudioSource source = drum == DrumInput.Don
                ? (hitBigNote ? audio.bigDon : audio.don)
                : (hitBigNote ? audio.bigKa : audio.ka);

            audio.PlaySound(source);
        }
    }
}