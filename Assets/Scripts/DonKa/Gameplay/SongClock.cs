using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    public class SongClock : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] float leadInSeconds = 2.0f;
        public int userOffsetMs;
        double dspStartTime;
        public bool IsPlaying { get; private set; }
        public double SongTimeMs
        {
            get
            {
                if(!IsPlaying)
                {
                    return 0;
                }
                return (AudioSettings.dspTime - dspStartTime) * 1000.0 - userOffsetMs;
            }
        }

        public void Play(AudioClip clip)
        {
            dspStartTime = AudioSettings.dspTime + leadInSeconds;
            if (clip != null)
            {
                audioSource.clip = clip;
                audioSource.PlayScheduled(dspStartTime);
            }

            IsPlaying = true;
        }

        public void Stop()
        {
            audioSource.Stop();
            IsPlaying = false;
        }
    }
}