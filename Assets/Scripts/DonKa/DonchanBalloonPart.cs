using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Donchan))]
    public class DonchanBalloonPart : BalloonPart
    {
        private Donchan _donchan;
        private DonchanAnimation? _finishing;

        public override bool IsDone => _finishing == null || _donchan.HasFinished(_finishing.Value);

        private void Awake()
        {
            _donchan = GetComponent<Donchan>();
        }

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
            _donchan.Play(DonchanAnimation.BalloonSpitting);
        }

        private void Finish(DonchanAnimation animation)
        {
            _finishing = _donchan.Play(animation) ? animation : (DonchanAnimation?)null;
        }
    }
}