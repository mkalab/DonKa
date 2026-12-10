using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public class TextMarqueeHelper : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float speed = 45f;
        [SerializeField, Min(0f)] private float pauseAtEnds = 0.8f;

        private TMP_Text _text;
        private RectTransform _textRect;
        private RectTransform _viewport;
        private TextAlignmentOptions _originalAlignment;
        private string _lastText;
        private float _viewportWidth;
        private float _viewportHeight;
        private float _contentWidth;
        private float _scrollStartedAt;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            _textRect = _text.rectTransform;
            _originalAlignment = _text.alignment;

            Transform originalParent = _textRect.parent;
            if (originalParent == null)
            {
                Debug.LogError("[TextMarqueeHelper] Text must have a parent RectTransform.", this);
                enabled = false;
                return;
            }

            int siblingIndex = _textRect.GetSiblingIndex();
            GameObject viewportObject = new GameObject($"{name} Viewport", typeof(RectTransform), typeof(RectMask2D));
            _viewport = (RectTransform)viewportObject.transform;
            _viewport.SetParent(originalParent, false);
            _viewport.SetSiblingIndex(siblingIndex);
            _viewport.anchorMin = _textRect.anchorMin;
            _viewport.anchorMax = _textRect.anchorMax;
            _viewport.pivot = _textRect.pivot;
            _viewport.anchoredPosition = _textRect.anchoredPosition;
            _viewport.sizeDelta = _textRect.sizeDelta;
            _viewport.localRotation = _textRect.localRotation;
            _viewport.localScale = _textRect.localScale;

            _textRect.SetParent(_viewport, false);
            _textRect.anchorMin = new Vector2(0f, 0.5f);
            _textRect.anchorMax = new Vector2(0f, 0.5f);
            _textRect.pivot = new Vector2(0f, 0.5f);
            _textRect.anchoredPosition = Vector2.zero;
            _textRect.localRotation = Quaternion.identity;
            _textRect.localScale = Vector3.one;
            _text.enableWordWrapping = false;
            _text.overflowMode = TextOverflowModes.Overflow;

            RefreshContentWidth();
        }

        private void Update()
        {
            float width = _viewport.rect.width;
            float height = _viewport.rect.height;
            if (_lastText != _text.text || !Mathf.Approximately(width, _viewportWidth) ||
                !Mathf.Approximately(height, _viewportHeight))
            {
                RefreshContentWidth();
            }

            float overflow = _contentWidth - _viewportWidth;
            if (overflow <= 1f)
            {
                _textRect.anchoredPosition = Vector2.zero;
                _text.alignment = _originalAlignment;
                return;
            }

            _text.alignment = TextAlignmentOptions.Left;
            float travelTime = overflow / Mathf.Max(speed, 1f);
            float cycleDuration = pauseAtEnds * 2f + travelTime * 2f;
            float phase = (Time.unscaledTime - _scrollStartedAt) % cycleDuration;
            float offset;

            if (phase < pauseAtEnds)
                offset = 0f;
            else if ((phase -= pauseAtEnds) < travelTime)
                offset = phase * speed;
            else if ((phase -= travelTime) < pauseAtEnds)
                offset = overflow;
            else
                offset = overflow - (phase - pauseAtEnds) * speed;

            _textRect.anchoredPosition = new Vector2(-Mathf.Clamp(offset, 0f, overflow), 0f);
        }

        private void RefreshContentWidth()
        {
            _lastText = _text.text;
            _viewportWidth = _viewport.rect.width;
            _viewportHeight = _viewport.rect.height;
            Vector2 preferredSize = _text.GetPreferredValues(_lastText, Mathf.Infinity, Mathf.Infinity);
            _contentWidth = Mathf.Max(_viewportWidth, preferredSize.x);
            _textRect.sizeDelta = new Vector2(_contentWidth, _viewportHeight);
            _scrollStartedAt = Time.unscaledTime;
        }
    }
}
