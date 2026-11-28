using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab1
{
    /// <summary>
    /// Екранна підказка та журнал подій (IMGUI, без додаткових пакетів).
    /// H — показати/сховати підказку, R — перезапустити сцену.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        public TriggerZone zone;
        public GrabInteractor grabber;
        bool showHelp = true;
        GUIStyle box, label;

        void Update()
        {
            if (InputAdapter.ToggleHelp()) showHelp = !showHelp;
            if (InputAdapter.ResetScene())
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex >= 0
                    ? SceneManager.GetActiveScene().buildIndex : 0);
        }

        void OnGUI()
        {
            if (box == null)
            {
                box = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 13, wordWrap = true };
                box.normal.textColor = Color.white;
                box.padding = new RectOffset(10, 10, 8, 8);
                label = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
                label.normal.textColor = Color.white;
            }

            // Приціл
            GUI.Label(new Rect(Screen.width / 2f - 10, Screen.height / 2f - 12, 20, 24), "+", label);

            if (showHelp)
            {
                string help =
                    "WASD — рух   Миша — огляд   Shift — біг   Space — стрибок\n" +
                    "E — взяти/відпустити   ЛКМ — кинути   F — створити деталь (Prefab)\n" +
                    "R — перезапуск   H — сховати підказку   Esc — звільнити курсор";
                GUI.Box(new Rect(10, 10, 560, 66), help, box);
            }

            string status = $"Зіткнень: {EventLog.CollisionCount}   Подій тригера: {EventLog.TriggerCount}";
            if (zone != null) status += $"   У зоні: {zone.PartsInside}/{zone.requiredParts}" + (zone.IsCompleted ? " — виконано" : "");
            if (grabber != null && grabber.Held != null) status += $"   В руках: {grabber.Held.name}";
            GUI.Box(new Rect(10, showHelp ? 82 : 10, 560, 28), status, box);

            var lines = EventLog.Lines;
            if (lines.Count > 0)
            {
                // Журнал — у правому верхньому куті, щоб не закривати підлогу та стіл
                float w = Mathf.Min(560, Screen.width * 0.45f);
                float h = 18 * lines.Count + 16;
                GUI.Box(new Rect(Screen.width - w - 10, 10, w, h), string.Join("\n", lines), box);
            }
        }
    }
}
