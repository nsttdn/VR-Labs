using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Опис деталі (компонент префаба). Також повертає деталь на стартову
    /// позицію, якщо вона випала за межі сцени.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PartInfo : MonoBehaviour
    {
        public string partId = "BR-001";
        public string displayName = "Кронштейн кутовий";
        [Tooltip("Маса деталі, кг (застосовується до Rigidbody)")]
        public float massKg = 0.8f;
        public float fallLimitY = -5f;

        Rigidbody rb;
        Vector3 startPos;
        Quaternion startRot;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.mass = massKg;
            startPos = transform.position;
            startRot = transform.rotation;
        }

        void FixedUpdate()
        {
            if (transform.position.y < fallLimitY) Respawn();
        }

        public void Respawn()
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPos;
            rb.rotation = startRot;
            EventLog.Info($"{displayName} ({partId}) повернуто на стенд");
        }

        public override string ToString() => $"{displayName} [{partId}]";
    }
}
