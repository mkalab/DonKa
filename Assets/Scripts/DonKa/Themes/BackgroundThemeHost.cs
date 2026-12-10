using UnityEngine;

namespace DonKa
{
    public class BackgroundThemeHost : MonoBehaviour
    {
        [SerializeField] private BackgroundCatalogSO catalog;
        [SerializeField] private RectTransform container;   
        [SerializeField] private bool logResolution = true;

        private BackgroundThemeSO _current;
        private GameObject _instance;

        public BackgroundThemeSO Current => _current;

        public void Apply(ChartDataSO chart)
        {
            if (catalog == null)
            {
                Debug.LogError("[BackgroundThemeHost] Background Catalog is not assigned.", this);
                return;
            }

            if (container == null)
            {
                Debug.LogError("[BackgroundThemeHost] Container is not assigned.", this);
                return;
            }

            BackgroundThemeSO theme = catalog.Resolve(chart, out string reason);

            if (logResolution)
            {
                string chartName = chart != null ? chart.name : "null";
                Debug.Log($"[BackgroundThemeHost] '{chartName}' -> '{(theme != null ? theme.name : "none")}' ({reason})", this);
            }

            if (theme == _current) return;   
            _current = theme;

            if (_instance != null)
            {
                Destroy(_instance);
                _instance = null;
            }

            if (theme != null && theme.decorPrefab != null)
                _instance = Instantiate(theme.decorPrefab, container, false);
        }
    }
}