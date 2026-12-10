using UnityEngine;

namespace DonKa
{
    public class SoulPetalEffect : MonoBehaviour
    {
        [SerializeField] private NoteFlyEffect flyEffect;
        [SerializeField] private OneShotEffect effect;

        private void Awake()
        {
            if (flyEffect == null || effect == null)
            {
                Debug.LogError("[SoulPetalEffect] NoteFlyEffect or OneShotEffect is not assigned.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            flyEffect.Arrived += OnArrived;
        }

        private void OnDisable()
        {
            if (flyEffect != null) flyEffect.Arrived -= OnArrived;
        }

        private void OnArrived()
        {
            effect.Play();
        }
    }
}