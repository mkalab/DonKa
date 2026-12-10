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
        public List<TimeRangeMs> kiaiSections = new List<TimeRangeMs>();   
    }
    public static class OsuTaikoParser
    {
        const int TypeCircle = 1, TypeSlider = 2, TypeSpinner = 8;      
        const int SoundWhistle = 2, SoundFinish = 4, SoundClap = 8;      

        struct TimingLine
        {
            public double time;
            public double beatLength;   
            public bool uninherited;
            public int order;
            public bool kiai;          
        }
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

        static void ParseTimingPoint(string line, BeatmapInfo info)
        {
            string[] p = line.Split(',');
            if (p.Length < 2 || !TryDouble(p[0], out double time) || !TryDouble(p[1], out double beatLength))
                return;

            bool uninherited = p.Length >= 7 ? p[6].Trim() == "1" : beatLength > 0;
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
            bool rim = (hitSound & (SoundWhistle | SoundClap)) != 0;   
            bool big = (hitSound & SoundFinish) != 0;                 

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

            TimingAt(info, timeMs, out double beatLength, out double sv);
            double adjBeatLength = beatLength / sv;                      
            double distance = pixelLength * slides;
            double duration = distance / (100.0 * info.sliderMultiplier) * adjBeatLength;

            if (double.IsNaN(duration) || double.IsInfinity(duration) || duration <= 0)
            {
                result.skippedInvalidLines++;
                return;
            }

            double tickRate = info.sliderTickRate > 0 ? info.sliderTickRate : 1.0;
            double tickSpacing = Math.Min(adjBeatLength / tickRate, duration / slides);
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
                    sv = 1.0;                       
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