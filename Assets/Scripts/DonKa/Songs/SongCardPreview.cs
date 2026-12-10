using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class SongCardPreview : MonoBehaviour
    {
        [SerializeField] private Image coverImage;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text artistLabel;
        [SerializeField] private Slider progressSlider;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Button closeButton;
        private CoverDisplay _cover;

        private void Awake()
        {
            _cover = new CoverDisplay(coverImage);

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            if (progressSlider != null)
            {
                progressSlider.minValue = 0f;
                progressSlider.maxValue = 1f;
                progressSlider.onValueChanged.AddListener(HandleSliderChanged);
            }

            // Xóa sạch toàn bộ dữ liệu mẫu (sprite, color, text, clip) đã set sẵn trên Hierarchy
            ResetValues();
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);

            if (progressSlider != null)
                progressSlider.onValueChanged.RemoveListener(HandleSliderChanged);
        }

        private void Update()
        {
            if (progressSlider == null || audioSource == null || audioSource.clip == null) return;

            progressSlider.SetValueWithoutNotify(audioSource.time / audioSource.clip.length);
        }

        public void Show(ChartDataSO chart)
        {
            if (chart == null)
            {
                Hide();
                return;
            }

            ResetValues();
            gameObject.SetActive(true);

            if (titleLabel != null) titleLabel.text = chart.DisplayTitle;
            if (artistLabel != null) artistLabel.text = chart.artist;
            _cover?.Show(chart.cover);

            Play(chart.music);
        }

        public void Hide()
        {
            ResetValues();
            gameObject.SetActive(false);
        }

        private void ResetValues()
        {
            if (coverImage != null)
            {
                coverImage.sprite = null;
                coverImage.color = Color.white; // Đưa màu về trắng gốc (không bị ám màu test)
            }

            if (titleLabel != null)
            {
                titleLabel.text = string.Empty;
                titleLabel.color = Color.white;
            }

            if (artistLabel != null)
            {
                artistLabel.text = string.Empty;
                artistLabel.color = Color.white;
            }

            if (progressSlider != null)
                progressSlider.SetValueWithoutNotify(0f);

            if (audioSource != null)
            {
                audioSource.Stop();
                audioSource.time = 0f;
                audioSource.clip = null;
            }
        }

        private void Play(AudioClip clip)
        {
            if (audioSource == null || clip == null) return;

            if (audioSource.clip == clip && audioSource.isPlaying) return;

            if (!audioSource.gameObject.activeInHierarchy)
            {
                Debug.LogWarning("[SongCardPreview] The AudioSource is on an inactive object and cannot play.", this);
                return;
            }

            audioSource.enabled = true;
            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.loop = true;
            audioSource.Play();

            if (progressSlider != null)
                progressSlider.SetValueWithoutNotify(0f);
        }

        private void HandleSliderChanged(float value)
        {
            if (audioSource == null || audioSource.clip == null) return;

            float length = audioSource.clip.length;
            audioSource.time = Mathf.Clamp(value * length, 0f, Mathf.Max(0f, length - 0.05f));
        }
    }
}
