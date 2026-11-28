using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Lab1
{
    /// <summary>
    /// Зона-тригер (наприклад, «зона контролю якості» на столі).
    /// Колайдер має isTrigger = true, тому предмети проходять крізь нього,
    /// а Unity викликає OnTriggerEnter / OnTriggerExit.
    /// Зона рахує деталі всередині та змінює колір, коли їх достатньо.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TriggerZone : MonoBehaviour
    {
        public string zoneName = "Зона контролю";
        [Tooltip("Скільки деталей треба покласти в зону, щоб вона стала «виконаною»")]
        public int requiredParts = 2;
        public Color idleColor = new Color(0.2f, 0.6f, 1f, 0.25f);
        public Color activeColor = new Color(1f, 0.8f, 0.1f, 0.35f);
        public Color completeColor = new Color(0.2f, 1f, 0.3f, 0.4f);

        public UnityEvent<PartInfo> onPartEntered;
        public UnityEvent onCompleted;

        readonly HashSet<PartInfo> partsInside = new HashSet<PartInfo>();
        Renderer zoneRenderer;
        MaterialPropertyBlock block;
        bool completed;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public int PartsInside => partsInside.Count;
        public bool IsCompleted => completed;

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            zoneRenderer = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            UpdateVisual();
        }

        void OnTriggerEnter(Collider other)
        {
            var body = other.attachedRigidbody;
            if (body == null) return;

            if (body.TryGetComponent(out PlayerController _))
            {
                EventLog.Trigger($"Гравець увійшов у «{zoneName}»");
                return;
            }

            if (body.TryGetComponent(out PartInfo part) && partsInside.Add(part))
            {
                EventLog.Trigger($"{part} у «{zoneName}» ({partsInside.Count}/{requiredParts})");
                onPartEntered?.Invoke(part);
                if (!completed && partsInside.Count >= requiredParts)
                {
                    completed = true;
                    EventLog.Trigger($"«{zoneName}»: завдання виконано!");
                    onCompleted?.Invoke();
                }
                UpdateVisual();
            }
        }

        void OnTriggerExit(Collider other)
        {
            var body = other.attachedRigidbody;
            if (body == null) return;

            if (body.TryGetComponent(out PlayerController _))
            {
                EventLog.Trigger($"Гравець вийшов із «{zoneName}»");
                return;
            }

            // Складений колайдер викликає Exit для кожної частини — перевіряємо,
            // чи деталь справді повністю покинула зону.
            if (body.TryGetComponent(out PartInfo part) && partsInside.Contains(part) && !StillInside(body))
            {
                partsInside.Remove(part);
                EventLog.Trigger($"{part} покинула «{zoneName}» ({partsInside.Count}/{requiredParts})");
                UpdateVisual();
            }
        }

        bool StillInside(Rigidbody body)
        {
            var zone = GetComponent<Collider>().bounds;
            foreach (var c in body.GetComponentsInChildren<Collider>())
                if (c.enabled && !c.isTrigger && zone.Intersects(c.bounds)) return true;
            return false;
        }

        void UpdateVisual()
        {
            if (zoneRenderer == null) return;
            Color c = completed ? completeColor : partsInside.Count > 0 ? activeColor : idleColor;
            block.SetColor(BaseColorId, c);
            zoneRenderer.SetPropertyBlock(block);
        }
    }
}
