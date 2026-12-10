using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class SceneNavigationButton : MonoBehaviour
    {
        public enum Requirement
        {
            None,
            SongSelected,     
            ChartSelected,   
        }

        [SerializeField] private SceneId target;
        [SerializeField] private Requirement requirement = Requirement.None;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(HandleClick);
            GameSession.SelectionChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(HandleClick);
            GameSession.SelectionChanged -= Refresh;
        }

        public bool TryNavigate()
        {
            if (!isActiveAndEnabled || !_button.IsInteractable() || !IsRequirementMet()) return false;

            SceneLoader.Instance.Load(SceneNames.GetName(target));
            return true;
        }

        private void Refresh()
        {
            _button.interactable = IsRequirementMet();
        }

        private bool IsRequirementMet()
        {
            switch (requirement)
            {
                case Requirement.SongSelected: return GameSession.SelectedSong != null;
                case Requirement.ChartSelected: return GameSession.SelectedChart != null;
                default: return true;
            }
        }

        private void HandleClick()
        {
            TryNavigate();
        }
    }
}