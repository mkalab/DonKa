using UnityEngine;

namespace DonKa
{
    public class BalloonEffectGroup : MonoBehaviour
    {
        [SerializeField] private OneShotEffect effect;
        [SerializeField] private bool showOnSuccess = true;
        [SerializeField] private bool showOnFail;

        public bool IsDone => effect == null || effect.IsDone;

        public void Play(bool popped)
        {
            if (effect == null) return;
            if (popped ? !showOnSuccess : !showOnFail) return;

            effect.Play();
        }

        public void Hide()
        {
            if (effect != null) effect.Stop();
        }
    }
}