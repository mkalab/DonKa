using DonKa;
using UnityEngine;


namespace DonKa
{

    [RequireComponent(typeof(DonBalloon))]
    public class HideBGCharacterOnBalloon : MonoBehaviour
    {
        [SerializeField] private GameObject backgroundCharacter;

        private DonBalloon _donBalloon;
        private JudgementSystem _judgement;

        private void Awake()
        {
            _donBalloon = GetComponent<DonBalloon>();
            if (backgroundCharacter == null)
                Debug.LogError("[BackGroundCharController] Background Character is not assigned.", this);
        }

        private void OnEnable()
        {
            _donBalloon.OnOneShotAnimationFinished += OnOneShotAnimationFinished;

            _judgement = JudgementSystem.Instance;
            if (_judgement == null)
            {
                Debug.LogError("[BackGroundCharController] JudgementSystem was not found.", this);
                return;
            }

            _judgement.OnBalloonStart += OnBalloonStart;
        }

        private void OnDisable()
        {
            if (_donBalloon != null)
                _donBalloon.OnOneShotAnimationFinished -= OnOneShotAnimationFinished;

            if (_judgement == null) return;
            _judgement.OnBalloonStart -= OnBalloonStart;
        }

        private void OnBalloonStart(NoteData data)
        {
            SetBackgroundCharacterActive(false);
        }

        private void OnOneShotAnimationFinished(DonchanAnimation animation)
        {
            if (animation == DonchanAnimation.Jump || animation == DonchanAnimation.BalloonSpitting)
                SetBackgroundCharacterActive(true);
        }

        private void SetBackgroundCharacterActive(bool active)
        {
            if (backgroundCharacter != null)
                backgroundCharacter.SetActive(active);
        }
    }
}