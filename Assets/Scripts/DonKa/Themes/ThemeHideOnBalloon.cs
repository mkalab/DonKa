using UnityEngine;

namespace DonKa
{
    public class ThemeHideOnBalloon : MonoBehaviour
    {
        [SerializeField] private GameObject target;

        private DonBalloon _donBalloon;
        private JudgementSystem _judgement;

        private void OnEnable()
        {
            if (target == null)
            {
                Debug.LogError("[ThemeHideOnBalloon] Target is not assigned.", this);
                return;
            }

            _donBalloon = FindFirstObjectByType<DonBalloon>();
            if (_donBalloon != null)
                _donBalloon.OnOneShotAnimationFinished += OnOneShotAnimationFinished;
            else
                Debug.LogWarning("[ThemeHideOnBalloon] DonBalloon was not found in the scene.", this);

            _judgement = JudgementSystem.Instance;
            if (_judgement != null)
                _judgement.OnBalloonStart += OnBalloonStart;
            else
                Debug.LogWarning("[ThemeHideOnBalloon] JudgementSystem was not found.", this);
        }

        private void OnDisable()
        {
            if (_donBalloon != null)
                _donBalloon.OnOneShotAnimationFinished -= OnOneShotAnimationFinished;
            if (_judgement != null)
                _judgement.OnBalloonStart -= OnBalloonStart;

            _donBalloon = null;
            _judgement = null;
        }

        private void OnBalloonStart(NoteData data)
        {
            if (target != null) target.SetActive(false);
        }

        private void OnOneShotAnimationFinished(DonchanAnimation animation)
        {
            if (animation == DonchanAnimation.Jump || animation == DonchanAnimation.BalloonSpitting)
            {
                if (target != null) target.SetActive(true);
            }
        }
    }
}