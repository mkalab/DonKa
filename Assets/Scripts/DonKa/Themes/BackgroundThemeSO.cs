using UnityEngine;

namespace DonKa
{
    public enum Season { None, Spring, Summer, Autumn, Winter }

    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Background Theme", fileName = "NewBackgroundTheme")]
    public class BackgroundThemeSO : ScriptableObject
    {
        public Season season;

        [Tooltip("Prefab của theme (decor, particle)")]
        public GameObject decorPrefab;
    }
}