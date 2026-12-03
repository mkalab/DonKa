using UnityEngine;
using System;

namespace DonKa
{
    public abstract class BalloonPart : MonoBehaviour
    {
        [SerializeField] private int succeedStage;

        public int SucceedStage => succeedStage;
        public virtual bool IsDone => true;

        public event Action ReleaseRequested;

        protected void RaiseReleaseRequested()
        {
            ReleaseRequested?.Invoke();
        }

        public virtual void BeginBlow(float progress) { }
        public virtual void SetProgress(float progress) { }
        public virtual void Succeed() { }
        public virtual void Fail() { }
        public virtual void Hide() { }
    }
}