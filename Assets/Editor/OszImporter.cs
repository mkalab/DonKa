// ĐẶT FILE NÀY TRONG THƯ MỤC "Editor" (vd: Assets/Editor/OszImporter.cs)
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DonKa.Tools
{
    /// Menu: Assets > DonKa > Import .osz...  (cũng hiện khi chuột phải trong cửa sổ Project)
    /// .osz thực chất là file zip chứa: nhiều file .osu (mỗi độ khó một file) + file nhạc + ảnh nền.
    /// Tool này đọc thẳng từ .osz, không cần giải nén tay:
    ///   - mỗi file .osu (mode 0/1) -> 1 ChartDataSO asset
    ///   - file nhạc -> giải nén vào Assets và gán vào ChartDataSO.music
    public static class OszImporter
    {
        const string OutputRoot = "Assets/Charts";

        // Bỏ note Don/Ka nằm cách note Don/Ka trước dưới số ms này (0 = không lọc).
        // Nếu các cụm note dính nhau khó đọc, thử 80 đến 100.
        const int MinGapMs = 0;

        [MenuItem("Assets/DonKa/Import .osz...")]
        static void ImportMenu()
        {
            string oszPath = EditorUtility.OpenFilePanel("Chọn file .osz", "", "osz");
            if (string.IsNullOrEmpty(oszPath)) return;
            Import(oszPath);
        }

        static void Import(string oszPath)
        {
            string songName = Sanitize(Path.GetFileNameWithoutExtension(oszPath));
            string folderAsset = $"{OutputRoot}/{songName}";
            Directory.CreateDirectory(Path.GetFullPath(folderAsset));

            var clipCache = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
            ChartDataSO firstChart = null;
            int created = 0;

            using (var fs = File.OpenRead(oszPath))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (!entry.Name.EndsWith(".osu", StringComparison.OrdinalIgnoreCase)) continue;

                    ParsedOsuChart parsed;
                    using (var reader = new StreamReader(entry.Open(), Encoding.UTF8))
                        parsed = OsuTaikoParser.Parse(ReadLines(reader));

                    string diffName = Path.GetFileNameWithoutExtension(entry.Name);

                    if (parsed.mode == 2 || parsed.mode == 3)
                    {
                        Debug.LogWarning($"[OszImporter] Bỏ qua '{diffName}': mode {parsed.mode} (catch/mania) không dùng được cho Taiko.");
                        continue;
                    }
                    if (parsed.notes.Count == 0)
                    {
                        Debug.LogWarning($"[OszImporter] Bỏ qua '{diffName}': không có note nào đọc được.");
                        continue;
                    }
                    if (parsed.mode == 0)
                    {
                        Debug.Log($"[OszImporter] '{diffName}' là map osu!standard: được chuyển đổi kiểu osu! (circle và slider ngắn thành Don/Ka theo hitsound, slider dài thành drumroll, spinner thành balloon).");
                    }

                    AudioClip clip = null;
                    if (!string.IsNullOrEmpty(parsed.audioFileName) &&
                        !clipCache.TryGetValue(parsed.audioFileName, out clip))
                    {
                        clip = ExtractAudio(zip, parsed.audioFileName, folderAsset);
                        clipCache[parsed.audioFileName] = clip;
                    }

                    var chart = ScriptableObject.CreateInstance<ChartDataSO>();
                    chart.music = clip;
                    chart.title = parsed.title;
                    chart.titleUnicode = parsed.titleUnicode;
                    chart.artist = parsed.artist;
                    chart.source = parsed.source;
                    chart.tags = parsed.tags;
                    int removed = FilterCloseNotes(parsed.notes, MinGapMs);
                    chart.notes = parsed.notes;
                    chart.timing = parsed.timing;
                    chart.kiai = parsed.kiaiSections;

                    string chartPath = AssetDatabase.GenerateUniqueAssetPath($"{folderAsset}/{Sanitize(diffName)}.asset");
                    AssetDatabase.CreateAsset(chart, chartPath);
                    if (firstChart == null) firstChart = chart;
                    created++;

                    Debug.Log($"[OszImporter] {chartPath}: {parsed.notes.Count} note " +
                              $"(slider thành chuỗi note: {parsed.slidersAsHits}, drumroll: {parsed.drumrolls}, balloon: {parsed.balloons}, " +
                              $"lọc do quá sát: {removed}, dòng lỗi: {parsed.skippedInvalidLines}, đoạn kiai: {parsed.kiaiSections.Count})");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (created == 0)
            {
                Debug.LogError("[OszImporter] Không tạo được chart nào. File .osz có chứa .osu hợp lệ không?");
                return;
            }

            Selection.activeObject = firstChart;
            EditorGUIUtility.PingObject(firstChart);
        }

        static AudioClip ExtractAudio(ZipArchive zip, string audioFileName, string folderAsset)
        {
            ZipArchiveEntry entry = FindEntry(zip, audioFileName);
            if (entry == null)
            {
                Debug.LogError($"[OszImporter] Không thấy file nhạc '{audioFileName}' trong .osz");
                return null;
            }

            string safeName = Sanitize(entry.Name);
            string assetPath = $"{folderAsset}/{safeName}";

            using (Stream src = entry.Open())
            using (FileStream dst = File.Create(Path.GetFullPath(assetPath)))
                src.CopyTo(dst);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        }

        // Tên trong .osu đôi khi khác hoa/thường với tên trong zip, và có thể nằm trong thư mục con
        static ZipArchiveEntry FindEntry(ZipArchive zip, string name)
        {
            foreach (ZipArchiveEntry e in zip.Entries)
            {
                if (string.Equals(e.FullName, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase))
                    return e;
            }
            return null;
        }

        static IEnumerable<string> ReadLines(StreamReader reader)
        {
            string line;
            while ((line = reader.ReadLine()) != null) yield return line;
        }

        // Bỏ note Don/Ka quá sát note Don/Ka trước đó. Drumroll/Balloon giữ nguyên. Trả về số note đã bỏ.
        static int FilterCloseNotes(List<NoteData> notes, int minGapMs)
        {
            if (minGapMs <= 0) return 0;

            var kept = new List<NoteData>(notes.Count);
            int lastHitTime = int.MinValue;

            foreach (NoteData n in notes)
            {
                bool isLongNote = n.type >= NoteType.Drumroll;
                if (!isLongNote)
                {
                    if (lastHitTime != int.MinValue && n.timeMs - lastHitTime < minGapMs) continue;
                    lastHitTime = n.timeMs;
                }
                kept.Add(n);
            }

            int removed = notes.Count - kept.Count;
            notes.Clear();
            notes.AddRange(kept);
            return removed;
        }

        static string Sanitize(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
    }
}