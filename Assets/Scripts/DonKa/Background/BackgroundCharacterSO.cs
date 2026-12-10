using UnityEngine;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Background Character", fileName = "NewBackgroundCharacter")]
    public class BackgroundCharacterSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite preview;
        public GameObject prefab;
    }
}