using System.Collections;
using UnityEngine;

public class VoiceVoxTest : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;
    public static VoiceVoxTest Instance { get; private set; }

    void Awake()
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

    void Start()
    {
        StartCoroutine(SpeakTest("こんにちは！みんなもUnityでVOICEVOXを使おう！"));
    }

    public IEnumerator SpeakTest(string text)
    {
        VoiceVoxApiClient client = new VoiceVoxApiClient();

        // Fix: dùng callback onSuccess thay vì client.AudioClip (không tồn tại)
        yield return client.TextToAudioClip(3, text,
            onSuccess: (clip) =>
            {
                _audioSource.clip = clip;
                _audioSource.Play();
            },
            onError: (error) => Debug.LogWarning($"VoiceVox error: {error}")
        );
    }
}