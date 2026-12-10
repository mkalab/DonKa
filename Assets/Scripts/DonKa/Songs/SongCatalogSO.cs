using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Song Catalog", fileName = "SongCatalog")]
    public class SongCatalogSO : ScriptableObject
    {
        [SerializeField] private SongSO[] songs = new SongSO[0];

        public IReadOnlyList<SongSO> Songs => songs;
    }
}