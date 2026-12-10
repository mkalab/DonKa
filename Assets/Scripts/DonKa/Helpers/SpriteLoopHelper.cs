using UnityEngine;

namespace DonKa
{
    public class SpriteLoopHelper : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames; 
        [SerializeField] private float fps = 6f; 
        [SerializeField] private bool syncToBeat;
        [SerializeField, Min(0.25f)] private float loopBeats = 1f;
        
        private SpriteRenderer spriteRenderer;
        private float timer;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void OnEnable()
        {
            Restart();
        }

        void Start()
        {
            if (frames != null && frames.Length > 0)
            {
                spriteRenderer.sprite = frames[0];
            }
        }

        void Update()
        {
            if (frames == null || frames.Length == 0) return;

            if(syncToBeat && BeatClock.Instance != null)
            {
                float phase = BeatClock.Instance.Phase(loopBeats);
                int index = Mathf.Min((int)(phase * frames.Length), frames.Length - 1);
                spriteRenderer.sprite = frames[index];
                return;
            }

            timer += Time.deltaTime * fps;
            int frameIndex = (int)timer % frames.Length;
            spriteRenderer.sprite = frames[frameIndex];
        }

        public void Restart()
        {
            timer = 0f;
            if (spriteRenderer != null && frames != null && frames.Length > 0)
                spriteRenderer.sprite = frames[0];
        }
    }
}