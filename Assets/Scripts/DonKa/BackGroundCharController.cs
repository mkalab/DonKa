using DonKa;
using UnityEngine;


namespace DonKa
{

    [RequireComponent(typeof(Donchan))]
    public class BackGroundCharController : MonoBehaviour
    {
        [SerializeField] private GameObject backgroundCharacter;
        [SerializeField] private string beatSyncState;
        [SerializeField] private string beatMarkerState;
        [SerializeField] private string afterBeforeKiaiState;
        [SerializeField] private string kiaiState;


        private Donchan _donchan;
        private JudgementSystem _judgement;

        private void Awake()
        {
            _donchan = GetComponent<Donchan>();
            if (backgroundCharacter == null)
                Debug.LogError("[BackGroundCharController] Chưa gán Background Character.", this);
        }

        private void OnEnable()
        {
            _donchan.OnJumpStateFinished += OnJumpStateFinished;

            _judgement = JudgementSystem.Instance;
            if (_judgement == null)
            {
                Debug.LogError("[BackGroundCharController] Không tìm thấy JudgementSystem.", this);
                return;
            }

            _judgement.OnBalloonStart += OnBalloonStart;
            _judgement.OnBalloonEnd += OnBalloonEnd;
        }

        private void OnDisable()
        {
            if (_donchan != null)
                _donchan.OnJumpStateFinished -= OnJumpStateFinished;

            if (_judgement == null) return;
            _judgement.OnBalloonStart -= OnBalloonStart;
            _judgement.OnBalloonEnd -= OnBalloonEnd;
        }

        private void OnBalloonStart(NoteData data)
        {
            SetBackgroundCharacterActive(false);
        }

        private void OnBalloonEnd(bool popped)
        {
            if (!popped) SetBackgroundCharacterActive(true);
        }

        private void OnJumpStateFinished()
        {
            SetBackgroundCharacterActive(true);
        }

        private void SetBackgroundCharacterActive(bool active)
        {
            if (backgroundCharacter != null)
                backgroundCharacter.SetActive(active);
        }
    }
}