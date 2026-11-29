using UnityEngine;

namespace DonKa
{
    public abstract class BalloonPart : MonoBehaviour
    {
        public virtual bool IsDone => true;

        public virtual void BeginBlow(float progress) { }
        public virtual void SetProgress(float progress) { }
        public virtual void Succeed() { }
        public virtual void Fail() { }
        public virtual void Hide() { }
    }
}