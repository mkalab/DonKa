using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject DialoguePanel;

    private Queue<string> sentences;
    public Animator dialoguePanelAnimator;
    private AudioSource audioSource;

    [Header("VOICEVOX Settings")]
    [SerializeField] private int defaultSpeakerId = 3;

    private VoiceVoxApiClient voiceVox;

    // Dùng để biết panel đang trong quá trình đóng, tránh trigger lại
    private bool isClosing = false;
    private bool isDialogueActive = false;
    private Coroutine voiceVoxCoroutine = null;

    void Awake()
    {
        sentences   = new Queue<string>();
        audioSource = GetComponent<AudioSource>();
        voiceVox    = new VoiceVoxApiClient();
    }

    void Start()
    {
        sentences = new Queue<string>();
        DialoguePanel.SetActive(false);
    }

    // void Update()
    // {
    //     Debug.Log("isClosing: " + isClosing + ", isDialogueActive: " + isDialogueActive);
    // }


    public void TriggerDialogue(Dialogue dialogue)
    {
        // Nếu đang trong animation đóng thì bỏ qua
        if (isClosing || isDialogueActive) return;

        isDialogueActive = true;

        dialogueText.text = "";

        DialoguePanel.SetActive(true);
        dialoguePanelAnimator.SetBool("IsOpen", true);

        nameText.text = dialogue.name;

        sentences.Clear();
        foreach (string sentence in dialogue.sentences)
            sentences.Enqueue(sentence);

        // DisplayNextSentence();
    }

    // private IEnumerator DebugEvery5Seconds()
    // {
    //     while (true)
    //     {
    //         Debug.Log("isClosing: " + isClosing + ", isDialogueActive: " + isDialogueActive);

    //         yield return new WaitForSeconds(5f);
    //     }
    // }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();

        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));

        audioSource.Stop();
        if (voiceVoxCoroutine != null)
        {
            StopCoroutine(voiceVoxCoroutine);
            voiceVoxCoroutine = null;
        }

        // Fix NullReferenceException: dùng voiceVox trực tiếp thay vì VoiceVoxTest.Instance
        voiceVoxCoroutine = StartCoroutine(voiceVox.TextToAudioClip(
            defaultSpeakerId,
            sentence,
            onSuccess: (clip) =>
            {
                audioSource.Stop();
                audioSource.PlayOneShot(clip);
            },
            onError: (error) => Debug.LogWarning("VoiceVox: " + error)
        ));
    }

    public void OnDoneOpenAnimationFinished()
    {
        DisplayNextSentence();
    }

    private IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void OnDoneCloseAnimationFinished()
    {
        dialogueText.text = "";
        DialoguePanel.SetActive(false);
        isClosing = false; // Reset trạng thái đóng sau khi animation kết thúc
        isDialogueActive = false; // Cho phép trigger lại dialogue mới
    }

    void EndDialogue()
    {
        Debug.Log("End of dialogue.");
        isClosing = true; // Đặt trạng thái đóng để tránh trigger lại trong khi đang đóng

        audioSource.Stop();
        if (voiceVoxCoroutine != null)
        {
            StopCoroutine(voiceVoxCoroutine);
            voiceVoxCoroutine = null;
        }

        dialoguePanelAnimator.SetBool("IsOpen", false);
    }

}