using DonKa;

namespace DonKa
{
    public class Scores
    {
        readonly JudgementConfig config;

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public int GoodCount { get; private set; }
        public int OkCount { get; private set; }
        public int BadCount { get; private set; }
        public int MissCount { get; private set; }

        public Scores(JudgementConfig config)
        {
            this.config = config;
        }

        public void Apply(Judgement j)
        {
            switch (j)
            {
                case Judgement.Good: GoodCount++; Combo++; Score += config.goodPoint; break;
                case Judgement.Ok: OkCount++; Combo++; Score += config.okPoint; break;
                case Judgement.Bad: BadCount++; Combo = 0; break;
                default: MissCount++; Combo = 0; break;
            }
            if (Combo > MaxCombo) MaxCombo = Combo;
        }

        /// Điểm cộng thêm không ảnh hưởng combo (đập drumroll/balloon).
        public void AddBonus(int points)
        {
            Score += points;
        }
    }
}