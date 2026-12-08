using UnityEngine;
using UnityEngine.Events;

namespace DonKa
{
    [CreateAssetMenu(menuName = "DonKa/Channels/PlayBGMChannelSO",  fileName = "NewPlayBGMChannelSO")]
    public class PlayBGMChannelSO : ScriptableObject
    {
        public UnityAction<AudioClip> onSoundRequested;

        public void RaiseEvent(AudioClip clip)
        {
            if (onSoundRequested != null)
            {
                onSoundRequested.Invoke(clip);
            }
            else
            {
                Debug.LogWarning("BGMChannelSO: No listeners for the event.");
            }
        }
    }
}