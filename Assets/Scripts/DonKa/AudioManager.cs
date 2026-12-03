using UnityEngine;

namespace DonKa
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public AudioSource don;
        public AudioSource ka;
        public AudioSource bigDon;
        public AudioSource bigKa;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public void PlaySound(AudioSource audioSource)
        {
            if (audioSource == null) return;

            // audioSource.Stop();
            audioSource.pitch = 1f;
            audioSource.Play();
        }

        public void PlayModifiedSound(AudioSource audioSource)
        {
            if (audioSource == null) return;

            audioSource.Stop();
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.Play();
        }
        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

    }
}
