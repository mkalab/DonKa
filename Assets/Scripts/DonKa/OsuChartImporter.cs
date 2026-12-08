using System;
using System.Collections.Generic;
using System.Globalization;
using DonKa;

namespace DonKa.Tools
{
    public class ParsedOsuChart
    {
        public int mode;                 // 0 = standard, 1 = taiko, 2 = catch, 3 = mania
        public string audioFileName;

        public string title;
        public string titleUnicode;
        public string artist;
        public string source;
        public string tags;
        public List<NoteData> notes = new List<NoteData>();

        public int slidersAsHits;        // slider ngắn -> chuỗi note Don/Ka
        public int drumrolls;            // slider dài  -> drumroll
        public int balloons;             // spinner     -> balloon
        public int skippedInvalidLines;
        public List<TimingPoint> timing = new List<TimingPoint>();
        public List<TimeRangeMs> kiaiSections = new List<TimeRangeMs>();   // các đoạn kiai (thường là điệp khúc / cao trào)
    }

    /// Parser thuần C#: không đụng đến Unity, không đụng đến file => dễ kiểm tra.
    ///
    /// Quy tắc theo kiểu "convert" của osu!taiko (viết theo trí nhớ, có thể lệch ở vài trường hợp biên):
    ///  - circle              -> 1 note. whistle/clap = Ka, còn lại = Don; finish = note lớn.
    ///  - slider (map mode 0) -> nếu ngắn (thời lượng < 2 "beat đã nhân tốc độ") thì thành CHUỖI note,
    ///                           mỗi note lấy hitsound của nút slider tương ứng; nếu dài thì thành DRUMROLL.
    ///  - slider (map mode 1) -> luôn là drumroll.
    ///  - spinner             -> balloon (số lần đập cần thiết tính từ thời lượng và OverallDifficulty).
    public static class OsuTaikoParser
    {
        // Các cờ (bit flag) do định dạng .osu quy định, không phải số do game ta tự đặt
        const int TypeCircle = 1, TypeSlider = 2, TypeSpinner = 8;       // cột "type"
        const int SoundWhistle = 2, SoundFinish = 4, SoundClap = 8;      // cột "hitSound"

        struct TimingLine
        {
            public double time;
            public double beatLength;   // >0: ms mỗi beat (uninherited); <0: -100/SV (inherited)
            public bool uninherited;
            public int order;
            public bool kiai;           // cột effects, bit 0: đang trong kiai time
        }

        // Những thông tin ngoài [HitObjects] mà việc tính thời lượng slider/spinner cần
        class BeatmapInfo
        {
            public double sliderMultiplier = 1.4;
            public double sliderTickRate = 1.0;
            public double overallDifficulty = 5.0;
            public double firstBeatLength = 500.0;
            public readonly List<TimingLine> timing = new List<TimingLine>();
        }

        public static ParsedOsuChart Parse(IEnumerable<string> lines)
        {
            var result = new ParsedOsuChart();
            var info = new BeatmapInfo();
            var hitObjectLines = new List<string>();
            string section = "";

            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("//")) continue;

                // Dòng "[General]", "[HitObjects]", ... đánh dấu bắt đầu một section
                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    section = line.Substring(1, line.Length - 2);
                    continue;
                }

                switch (section)
                {
                    case "General": ParseGeneral(line, result); break;
                    case "Metadata": ParseMetadata(line, result); break;
                    case "Difficulty": ParseDifficulty(line, info); break;
                    case "TimingPoints": ParseTimingPoint(line, info); break;
                    case "HitObjects": hitObjectLines.Add(line); break;
                }
            }

            // Chuẩn bị bảng timing, rồi mới xử lý hit object (không phụ thuộc thứ tự section trong file)
            info.timing.Sort((a, b) =>
            {
                int c = a.time.CompareTo(b.time);
                return c != 0 ? c : a.order.CompareTo(b.order);
            });
            foreach (TimingLine t in info.timing)
            {
                if (t.uninherited && t.beatLength > 0) { info.firstBeatLength = t.beatLength; break; }
            }

            foreach (TimingLine t in info.timing)
            {
                if (t.uninherited && t.beatLength > 0)
                {
                    result.timing.Add(new TimingPoint
                    {
                        timeMs = (int)Math.Round(t.time),
                        beatLengthMs = (float)t.beatLength
                    });
                }
            }

            foreach (string line in hitObjectLines)
                ParseHitObject(line, result, info);

            result.notes.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));
            BuildKiaiSections(info, result);
            return result;
        }

        // Kiai bật ở dòng timing có cờ kiai và kéo dài đến dòng timing kế tiếp tắt cờ đó.
        // (Cờ kiai nằm ở MỌI dòng timing, kể cả dòng inherited, nên phải duyệt hết theo thứ tự thời gian.)
        static void BuildKiaiSections(BeatmapInfo info, ParsedOsuChart result)
        {
            bool inKiai = false;
            int start = 0;

            foreach (TimingLine t in info.timing)
            {
                int timeMs = (int)Math.Round(t.time);

                if (t.kiai && !inKiai)
                {
                    inKiai = true;
                    start = timeMs;
                }
                else if (!t.kiai && inKiai)
                {
                    inKiai = false;
                    if (timeMs > start)
                        result.kiaiSections.Add(new TimeRangeMs { startMs = start, endMs = timeMs });
                }
            }

            // Kiai còn bật đến hết bài: kết thúc ở note cuối cùng
            if (inKiai)
            {
                int lastEnd = start;
                foreach (NoteData n in result.notes)
                    lastEnd = Math.Max(lastEnd, n.type < NoteType.Drumroll ? n.timeMs : n.endTimeMs);

                result.kiaiSections.Add(new TimeRangeMs { startMs = start, endMs = lastEnd + 1 });
            }
        }

        static void ParseGeneral(string line, ParsedOsuChart result)
        {
            int colon = line.IndexOf(':');
            if (colon < 0) return;

            string key = line.Substring(0, colon).Trim();
            string value = line.Substring(colon + 1).Trim();

            if (key == "AudioFilename")
                result.audioFileName = value;
            else if (key == "Mode")
                int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result.mode);
        }

        static void ParseMetadata(string line, ParsedOsuChart result)
        {
            int colon = line.IndexOf(':');
            if (colon < 0) return;

            string key = line.Substring(0, colon).Trim();
            string value = line.Substring(colon + 1).Trim();

            switch (key)
            {
                case "Title": result.title = value; break;
                case "TitleUnicode": result.titleUnicode = value; break;
                case "Artist": result.artist = value; break;
                case "Source": result.source = value; break;
                case "Tags": result.tags = value; break;
            }
        }

        // "Key:Value"
        static void ParseDifficulty(string line, BeatmapInfo info)
        {
            int colon = line.IndexOf(':');
            if (colon < 0) return;

            string key = line.Substring(0, colon).Trim();
            if (!TryDouble(line.Substring(colon + 1), out double v)) return;

            if (key == "SliderMultiplier") info.sliderMultiplier = v;
            else if (key == "SliderTickRate") info.sliderTickRate = v;
            else if (key == "OverallDifficulty") info.overallDifficulty = v;
        }

        // "time,beatLength,meter,sampleSet,sampleIndex,volume,uninherited,effects"
        static void ParseTimingPoint(string line, BeatmapInfo info)
        {
            string[] p = line.Split(',');
            if (p.Length < 2 || !TryDouble(p[0], out double time) || !TryDouble(p[1], out double beatLength))
                return;

            bool uninherited = p.Length >= 7 ? p[6].Trim() == "1" : beatLength > 0;

            // effects (cột cuối): bit 0 = kiai time, bit 3 = bỏ vạch nhịp đầu (không dùng ở đây)
            bool kiai = p.Length >= 8 &&
                        int.TryParse(p[7].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int effects) &&
                        (effects & 1) != 0;

            info.timing.Add(new TimingLine
            {
                time = time,
                beatLength = beatLength,
                uninherited = uninherited,
                order = info.timing.Count,
                kiai = kiai
            });
        }

        // "x,y,time,type,hitSound,..."
        static void ParseHitObject(string line, ParsedOsuChart result, BeatmapInfo info)
        {
            string[] p = line.Split(',');

            if (p.Length < 5 ||
                !TryDouble(p[2], out double time) ||
                !int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int type) ||
                !int.TryParse(p[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hitSound))
            {
                result.skippedInvalidLines++;
                return;
            }

            int timeMs = (int)Math.Round(time);

            if ((type & TypeSpinner) != 0) AddBalloon(p, timeMs, result, info);
            else if ((type & TypeSlider) != 0) AddSlider(p, timeMs, hitSound, result, info);
            else if ((type & TypeCircle) != 0) AddHit(result, timeMs, hitSound);
            else result.skippedInvalidLines++;
        }

        static void AddHit(ParsedOsuChart result, int timeMs, int hitSound)
        {
            bool rim = (hitSound & (SoundWhistle | SoundClap)) != 0;   // Ka (viền trống)
            bool big = (hitSound & SoundFinish) != 0;                  // note lớn

            NoteType noteType = rim
                ? (big ? NoteType.BigKa : NoteType.Ka)
                : (big ? NoteType.BigDon : NoteType.Don);

            result.notes.Add(new NoteData { timeMs = timeMs, type = noteType });
        }

        // "x,y,time,type,hitSound,endTime,hitSample"
        static void AddBalloon(string[] p, int timeMs, ParsedOsuChart result, BeatmapInfo info)
        {
            if (p.Length < 6 || !TryDouble(p[5], out double end))
            {
                result.skippedInvalidLines++;
                return;
            }

            int endMs = Math.Max((int)Math.Round(end), timeMs + 100);
            double hitMultiplier = DifficultyRange(info.overallDifficulty, 3, 5, 7.5) * 1.65;
            int requiredHits = Math.Max(1, (int)((endMs - timeMs) / 1000.0 * hitMultiplier));

            result.notes.Add(new NoteData
            {
                timeMs = timeMs,
                endTimeMs = endMs,
                type = NoteType.Balloon,
                hitCount = requiredHits
            });
            result.balloons++;
        }

        // "x,y,time,type,hitSound,curveType|curvePoints,slides,length,edgeSounds,edgeSets,hitSample"
        static void AddSlider(string[] p, int timeMs, int hitSound, ParsedOsuChart result, BeatmapInfo info)
        {
            if (p.Length < 8 ||
                !int.TryParse(p[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out int slides) || slides < 1 ||
                !TryDouble(p[7], out double pixelLength))
            {
                result.skippedInvalidLines++;
                return;
            }

            // Hitsound của từng nút slider (đầu, các điểm lặp, cuối). Thiếu thì dùng hitsound chung của slider.
            int nodeCount = slides + 1;
            int[] nodeSounds = new int[nodeCount];
            for (int i = 0; i < nodeCount; i++) nodeSounds[i] = hitSound;

            if (p.Length > 8 && !string.IsNullOrEmpty(p[8]))
            {
                string[] edge = p[8].Split('|');
                for (int i = 0; i < edge.Length && i < nodeCount; i++)
                {
                    if (int.TryParse(edge[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int s))
                        nodeSounds[i] = s;
                }
            }

            // Thời lượng thật của slider: chiều dài tổng / (100 * SliderMultiplier * SV) * beatLength
            TimingAt(info, timeMs, out double beatLength, out double sv);
            double adjBeatLength = beatLength / sv;                      // beat đã nhân tốc độ slider
            double distance = pixelLength * slides;
            double duration = distance / (100.0 * info.sliderMultiplier) * adjBeatLength;

            if (double.IsNaN(duration) || double.IsInfinity(duration) || duration <= 0)
            {
                result.skippedInvalidLines++;
                return;
            }

            double tickRate = info.sliderTickRate > 0 ? info.sliderTickRate : 1.0;
            double tickSpacing = Math.Min(adjBeatLength / tickRate, duration / slides);

            // Map taiko gốc (mode 1): slider luôn là drumroll. Map standard: slider ngắn -> chuỗi note.
            bool toHits = result.mode != 1 && tickSpacing >= 1.0 && duration < 2.0 * adjBeatLength;

            if (toHits)
            {
                int node = 0;
                for (double t = timeMs; t <= timeMs + duration + tickSpacing / 8.0; t += tickSpacing)
                {
                    AddHit(result, (int)Math.Round(t), nodeSounds[node]);
                    node = (node + 1) % nodeCount;
                }
                result.slidersAsHits++;
            }
            else
            {
                result.notes.Add(new NoteData
                {
                    timeMs = timeMs,
                    endTimeMs = timeMs + Math.Max(1, (int)Math.Round(duration)),
                    type = ((hitSound | nodeSounds[0]) & SoundFinish) != 0 ? NoteType.BigDrumroll : NoteType.Drumroll
                });
                result.drumrolls++;
            }
        }

        // beatLength (ms/beat, từ dòng uninherited) và hệ số tốc độ SV (từ dòng inherited) đang có hiệu lực tại thời điểm time
        static void TimingAt(BeatmapInfo info, double time, out double beatLength, out double sv)
        {
            beatLength = info.firstBeatLength;
            sv = 1.0;

            foreach (TimingLine t in info.timing)
            {
                if (t.time > time) break;

                if (t.uninherited)
                {
                    if (t.beatLength > 0) beatLength = t.beatLength;
                    sv = 1.0;                       // dòng timing mới đặt lại SV về 1x
                }
                else if (t.beatLength < 0)
                {
                    sv = Math.Max(0.1, Math.Min(10.0, 100.0 / -t.beatLength));
                }
            }
        }

        static double DifficultyRange(double difficulty, double min, double mid, double max)
        {
            if (difficulty > 5) return mid + (max - mid) * (difficulty - 5) / 5;
            if (difficulty < 5) return mid - (mid - min) * (5 - difficulty) / 5;
            return mid;
        }

        static bool TryDouble(string s, out double value)
        {
            return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}