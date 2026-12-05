using System;
using UnityEngine;

namespace Vexora.Match
{
    public enum MatchMode { КоманднаяСхватка, КристальныйРывок, Выживание }
    public enum MatchPhase { Подготовка, ИдётБой, Завершён }

    public sealed class MatchController : MonoBehaviour
    {
        [SerializeField] private MatchMode mode = MatchMode.КоманднаяСхватка;
        [SerializeField, Min(30)] private float durationSeconds = 150f;
        [SerializeField, Min(1)] private int scoreToWin = 10;
        public MatchPhase Phase { get; private set; } = MatchPhase.Подготовка;
        public float TimeRemaining { get; private set; }
        public int BlueScore { get; private set; }
        public int RedScore { get; private set; }
        public event Action<MatchPhase> PhaseChanged;
        public event Action<int, int> ScoreChanged;
        public event Action<int> MatchEnded;

        private void Start() { TimeRemaining = durationSeconds; }

        public void StartMatch()
        {
            if (Phase != MatchPhase.Подготовка) return;
            Phase = MatchPhase.ИдётБой;
            PhaseChanged?.Invoke(Phase);
        }

        private void Update()
        {
            if (Phase != MatchPhase.ИдётБой) return;
            TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
            if (TimeRemaining <= 0f) Finish(BlueScore == RedScore ? 0 : BlueScore > RedScore ? 1 : 2);
        }

        // Локальный прототип. В онлайне очки принимает только доверенный сервер.
        public void AddScore(int teamId, int amount = 1)
        {
            if (Phase != MatchPhase.ИдётБой || amount <= 0) return;
            if (teamId == 1) BlueScore += amount;
            else if (teamId == 2) RedScore += amount;
            ScoreChanged?.Invoke(BlueScore, RedScore);
            if (mode == MatchMode.КоманднаяСхватка && (BlueScore >= scoreToWin || RedScore >= scoreToWin))
                Finish(BlueScore > RedScore ? 1 : 2);
        }

        private void Finish(int winner)
        {
            if (Phase == MatchPhase.Завершён) return;
            Phase = MatchPhase.Завершён;
            PhaseChanged?.Invoke(Phase);
            MatchEnded?.Invoke(winner);
        }
    }
}