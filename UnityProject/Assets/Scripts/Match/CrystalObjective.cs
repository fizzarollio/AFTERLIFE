using System;
using UnityEngine;

namespace Vexora.Match
{
    public sealed class CrystalObjective : MonoBehaviour
    {
        [SerializeField, Min(1)] private int crystalsToWin = 10;
        [SerializeField, Min(1)] private int holdSecondsToScore = 5;
        private float blueHold;
        private float redHold;
        public int BlueCrystals { get; private set; }
        public int RedCrystals { get; private set; }
        public event Action<int, int> CrystalsChanged;
        public event Action<int> WinnerDeclared;

        // Вызывать только после серверной проверки, что команда контролирует точку.
        public void SetControl(int teamId, bool controlled, float deltaTime)
        {
            if (!controlled) return;
            if (teamId == 1) blueHold += deltaTime;
            else if (teamId == 2) redHold += deltaTime;
            if (blueHold >= holdSecondsToScore) { blueHold = 0; AddCrystal(1); }
            if (redHold >= holdSecondsToScore) { redHold = 0; AddCrystal(2); }
        }

        private void AddCrystal(int teamId)
        {
            if (teamId == 1) BlueCrystals++;
            if (teamId == 2) RedCrystals++;
            CrystalsChanged?.Invoke(BlueCrystals, RedCrystals);
            if (BlueCrystals >= crystalsToWin) WinnerDeclared?.Invoke(1);
            if (RedCrystals >= crystalsToWin) WinnerDeclared?.Invoke(2);
        }
    }
}