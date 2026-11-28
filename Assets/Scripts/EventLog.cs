using System.Collections.Generic;
using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Простий журнал подій сцени: дублює повідомлення в Console
    /// і зберігає останні записи для виведення на екран (HUD).
    /// </summary>
    public static class EventLog
    {
        public const int Capacity = 8;
        static readonly List<string> lines = new List<string>();

        public static IReadOnlyList<string> Lines => lines;
        public static int CollisionCount { get; private set; }
        public static int TriggerCount { get; private set; }

        public static void Collision(string message)
        {
            CollisionCount++;
            Write("[Collision] " + message);
        }

        public static void Trigger(string message)
        {
            TriggerCount++;
            Write("[Trigger] " + message);
        }

        public static void Info(string message) => Write("[Info] " + message);

        static void Write(string message)
        {
            string line = $"{Time.time,6:0.0}s  {message}";
            Debug.Log(line);
            lines.Add(line);
            if (lines.Count > Capacity) lines.RemoveAt(0);
        }

        // Очищаємо журнал при кожному запуску Play Mode
        // (важливо, коли вимкнено Domain Reload).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lines.Clear();
            CollisionCount = 0;
            TriggerCount = 0;
        }
    }
}
