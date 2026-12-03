using UnityEngine;

namespace DonKa
{
    public class BigNoteSparkle : MonoBehaviour
    {
        [SerializeField] private NoteFlyEffect noteFly;
        [SerializeField] private OneShotEffect effect;

        private void Awake()
        {
            if (noteFly == null || effect == null)
            {
                Debug.LogError("[BigNoteSparkle] Chưa gán NoteFlyEffect hoặc OneShotEffect.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            noteFly.BigLaunched += OnBigLaunched;
        }

        private void OnDisable()
        {
            if (noteFly != null) noteFly.BigLaunched -= OnBigLaunched;
        }

        private void OnBigLaunched()
        {
            effect.Play();
        }
    }
}