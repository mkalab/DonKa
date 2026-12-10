using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    public static class AnimHashes
    {
        private static readonly Dictionary<string, int> Cache =
            new Dictionary<string, int>();

        public static int Get(string stateName)
        {
            if (string.IsNullOrEmpty(stateName)) return 0;

            if (Cache.TryGetValue(stateName, out int hash)) return hash;

            hash = Animator.StringToHash(stateName);
            Cache.Add(stateName, hash);
            return hash;
        }
    }
}
