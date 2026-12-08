using UnityEngine;
using UnityEngine.Events;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/DrumAudioEventChannel", fileName = "NewDrumAudioEventChannel")]
    public class PlayDrumChannelSO : ScriptableObject
    {
        public UnityAction onSoundRequested;

        public void RaiseEvent()
        {
            if (onSoundRequested != null)
            {
                onSoundRequested.Invoke();
            }
            else
            {
                Debug.LogWarning("DrumAudioEventChannelSO: No listeners for the event.");
            }
        }
    }
}