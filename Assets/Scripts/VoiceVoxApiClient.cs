using System.Collections;
using System.Collections.Generic;  // Thêm dòng này
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public class VoiceVoxApiClient
{
    private static readonly string BASE_URL = "http://localhost:50021";
    
    // Cache lưu trữ AudioClip theo (speakerId + text)
    private static Dictionary<string, AudioClip> audioCache = new Dictionary<string, AudioClip>();

    public IEnumerator TextToAudioClip(
        int speakerId,
        string text,
        System.Action<AudioClip> onSuccess,
        System.Action<string> onError = null)
    {
        // Tạo key duy nhất cho mỗi câu
        string cacheKey = $"{speakerId}_{text}";
        
        // Nếu đã có trong cache → trả về ngay lập tức (KHÔNG delay)
        if (audioCache.ContainsKey(cacheKey))
        {
            Debug.Log($"VoiceVox Cache hit: {text}");
            onSuccess?.Invoke(audioCache[cacheKey]);
            yield break;
        }
        
        Debug.Log($"VoiceVox Cache miss, synthesizing: {text}");

        // Nếu chưa có → gọi API như bình thường
        string encodedText = UnityWebRequest.EscapeURL(text);
        string queryUrl = BASE_URL + "/audio_query?speaker=" + speakerId + "&text=" + encodedText;

        using (UnityWebRequest queryReq = UnityWebRequest.PostWwwForm(queryUrl, ""))
        {
            queryReq.downloadHandler = new DownloadHandlerBuffer();
            yield return queryReq.SendWebRequest();

            if (queryReq.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke("Query error: " + queryReq.error);
                yield break;
            }

            string queryJson = queryReq.downloadHandler.text;
            string synthUrl = BASE_URL + "/synthesis?speaker=" + speakerId;

            using (UnityWebRequest synthReq = new UnityWebRequest(synthUrl, "POST"))
            {
                byte[] jsonBytes = Encoding.UTF8.GetBytes(queryJson);
                synthReq.uploadHandler = new UploadHandlerRaw(jsonBytes);
                synthReq.downloadHandler = new DownloadHandlerBuffer();
                synthReq.SetRequestHeader("Content-Type", "application/json");

                yield return synthReq.SendWebRequest();

                if (synthReq.result != UnityWebRequest.Result.Success)
                {
                    onError?.Invoke("Synthesis error: " + synthReq.error);
                    yield break;
                }

                byte[] wavBytes = synthReq.downloadHandler.data;
                AudioClip clip = WavUtility.ToAudioClip(wavBytes);
                
                // Lưu vào cache cho lần sau
                if (clip != null)
                {
                    audioCache[cacheKey] = clip;
                }
                
                onSuccess?.Invoke(clip);
            }
        }
    }
    
    // Optional: Xóa cache nếu cần giải phóng bộ nhớ
    public void ClearCache()
    {
        foreach (var clip in audioCache.Values)
        {
            Object.Destroy(clip);
        }
        audioCache.Clear();
    }
}