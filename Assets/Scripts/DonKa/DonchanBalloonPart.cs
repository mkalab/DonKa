using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(DonBalloon))]
    public class DonchanBalloonPart : BalloonPart
    {
        private DonBalloon _donBalloon;
        private DonchanAnimation? _finishing;
        // [SerializeField] private string releaseMarker = "release";

        public override bool IsDone => _finishing == null || _donBalloon.HasFinished(_finishing.Value);

        private void Awake()
        {
            _donBalloon = GetComponent<DonBalloon>();
        }

        // private void OnEnable()  { _donchan.Marked = OnMarked; }
        // private void OnDisable() { _donchan.Marked -= OnMarked; }

        // private void OnMarked(string key)
        // {
        //     if (key == releaseMarker && _finishing == DonchanAnimation.Jump)
        //     {
        //         RaiseReleaseRequested();
        //     }
        // }

        public override void BeginBlow(float progress)
        {
            _finishing = null;
            _donBalloon.Show();
            _donBalloon.Play(DonchanAnimation.Idle);
        }

        public override void Succeed()
        {
            Finish(DonchanAnimation.Jump);
        }

        public override void Hide()
        {
            _finishing = null;
            _donBalloon.Hide();
        }

        public override void Fail()
        {
            Finish(DonchanAnimation.BalloonSpitting);
        }

        private void Finish(DonchanAnimation animation)
        {
            _finishing = _donBalloon.Play(animation) ? animation : (DonchanAnimation?)null;
        }
    }
}