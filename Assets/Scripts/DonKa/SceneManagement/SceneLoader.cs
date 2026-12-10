using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class SceneLoader : MonoBehaviour 
    {
        private static SceneLoader _instance;
        private static bool _isQuitting;

        public static SceneLoader Instance
        {
            get
            {
                if (_instance == null && !_isQuitting)
                {
                    GameObject host = new GameObject(nameof(SceneLoader));
                    _instance = host.AddComponent<SceneLoader>();
                }
                return _instance;
            }
        }
        public bool IsLoading { get; private set; }
        public event Action<float> LoadProgressChanged;
        public event Action<string> LoadStarted;
        public event Action<string> LoadCompleted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _isQuitting = false;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnApplicationQuit()
        {
            _isQuitting = true;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        /// Cũng gọi được từ Button.OnClick trong Inspector (tham số string).
        public void Load(string sceneName)
        {
            if (IsLoading)
            {
                Debug.LogWarning($"[SceneLoader] Another scene is loading; ignoring request for '{sceneName}'.", this);
                return;
            }

            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[SceneLoader] The scene name is empty.", this);
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[SceneLoader] Scene '{sceneName}' is not in Build Settings or the name is incorrect.", this);
                return;
            }

            StartCoroutine(LoadRoutine(sceneName));
        }

        public void ReloadCurrent()
        {
            Load(SceneManager.GetActiveScene().name);
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;
            LoadStarted?.Invoke(sceneName);

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!operation.isDone)
            {
                LoadProgressChanged?.Invoke(Mathf.Clamp01(operation.progress / 0.9f));
                yield return null;
            }

            IsLoading = false;
            LoadProgressChanged?.Invoke(1f);
            LoadCompleted?.Invoke(sceneName);
        }
    }
}