using UnityEngine;
using System;
using System.IO;

public static class WavUtility
{
    // Chuyển mảng byte WAV thành AudioClip
    public static AudioClip ToAudioClip(byte[] wavBytes, string clipName = "VoiceVoxClip")
    {
        if (wavBytes == null || wavBytes.Length == 0) return null;

        // Đọc header WAV
        using (var ms = new MemoryStream(wavBytes))
        using (var reader = new BinaryReader(ms))
        {
            // Đọc chunk ID "RIFF"
            if (new string(reader.ReadChars(4)) != "RIFF")
                throw new Exception("Invalid WAV file: missing RIFF header");

            int fileSize = reader.ReadInt32();

            if (new string(reader.ReadChars(4)) != "WAVE")
                throw new Exception("Invalid WAV file: missing WAVE header");

            // Tìm định dạng chunk "fmt "
            if (new string(reader.ReadChars(4)) != "fmt ")
                throw new Exception("Invalid WAV file: missing fmt chunk");

            int fmtChunkSize = reader.ReadInt32();
            int audioFormat = reader.ReadInt16();   // PCM = 1
            int channels = reader.ReadInt16();
            int sampleRate = reader.ReadInt32();
            int byteRate = reader.ReadInt32();
            int blockAlign = reader.ReadInt16();
            int bitsPerSample = reader.ReadInt16();

            // Bỏ qua các bytes mở rộng nếu có
            if (fmtChunkSize > 16)
                reader.ReadBytes(fmtChunkSize - 16);

            // Tìm data chunk "data"
            string chunkId = new string(reader.ReadChars(4));
            while (chunkId != "data")
            {
                int chunkSize = reader.ReadInt32();
                reader.ReadBytes(chunkSize); // bỏ qua chunk không cần
                chunkId = new string(reader.ReadChars(4));
            }

            int dataSize = reader.ReadInt32();
            byte[] audioData = reader.ReadBytes(dataSize);

            // Tạo AudioClip
            AudioClip clip = AudioClip.Create(clipName, dataSize / (channels * bitsPerSample / 8),
                                              channels, sampleRate, false);
            // Chuyển đổi byte[] sang float[] (chỉ hỗ trợ PCM 16-bit)
            if (bitsPerSample == 16)
            {
                float[] floatData = new float[audioData.Length / 2];
                for (int i = 0; i < floatData.Length; i++)
                {
                    short sample = BitConverter.ToInt16(audioData, i * 2);
                    floatData[i] = sample / 32768f;
                }
                clip.SetData(floatData, 0);
            }
            else
            {
                Debug.LogWarning("Only 16-bit PCM WAV supported. VoiceVox outputs 16-bit.");
            }

            return clip;
        }
    }
}