using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Donchan))]
    public class DonchanBalloonPart : BalloonPart
    {
        private Donchan _donchan;
        private DonchanAnimation? _finishing;
        // [SerializeField] private string releaseMarker = "release";

        public override bool IsDone => _finishing == null || _donchan.HasFinished(_finishing.Value);

        private void Awake()
        {
            _donchan = GetComponent<Donchan>();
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
            _donchan.Show();
            _donchan.Play(DonchanAnimation.Idle);
        }

        public override void Succeed()
        {
            Finish(DonchanAnimation.Jump);
        }

        public override void Hide()
        {
            _finishing = null;
            _donchan.Hide();
        }

        public override void Fail()
        {
            Finish(DonchanAnimation.BalloonSpitting);
        }

        private void Finish(DonchanAnimation animation)
        {
            _finishing = _donchan.Play(animation) ? animation : (DonchanAnimation?)null;
        }
    }
}