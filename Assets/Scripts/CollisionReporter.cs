using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Фіксує фізичні зіткнення через OnCollisionEnter:
    /// пише подію в журнал і коротко підсвічує об'єкт кольором,
    /// що залежить від сили удару.
    /// Для спрацювання хоча б один з об'єктів має мати Rigidbody,
    /// а обидва — звичайні (не тригерні) колайдери.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class CollisionReporter : MonoBehaviour
    {
        [Tooltip("Мінімальна відносна швидкість (м/с), з якої удар вважається зіткненням")]
        public float minImpactSpeed = 1.0f;
        public Color softHitColor = new Color(1f, 0.85f, 0.2f);
        public Color hardHitColor = new Color(1f, 0.25f, 0.2f);
        public float hardHitSpeed = 5f;
        public float flashDuration = 0.25f;

        Renderer[] renderers;
        MaterialPropertyBlock block;
        float flashUntil;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        public int HitCount { get; private set; }

        void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            block = new MaterialPropertyBlock();
        }

        void OnCollisionEnter(Collision collision)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minImpactSpeed) return;

            HitCount++;
            string other = collision.collider.attachedRigidbody != null
                ? collision.collider.attachedRigidbody.name
                : collision.collider.name;
            Vector3 p = collision.GetContact(0).point;
            EventLog.Collision($"{name} → {other}: {speed:0.0} м/с, точка {p.x:0.0}; {p.y:0.0}; {p.z:0.0}");

            Color c = Color.Lerp(softHitColor, hardHitColor, Mathf.InverseLerp(minImpactSpeed, hardHitSpeed, speed));
            SetColor(c);
            flashUntil = Time.time + flashDuration;
        }

        void Update()
        {
            if (flashUntil > 0f && Time.time > flashUntil)
            {
                flashUntil = 0f;
                ClearColor();
            }
        }

        void SetColor(Color c)
        {
            block.Clear();
            block.SetColor(BaseColorId, c); // URP Lit
            block.SetColor(ColorId, c);     // Built-in / fallback
            foreach (var r in renderers) r.SetPropertyBlock(block);
        }

        void ClearColor()
        {
            foreach (var r in renderers) r.SetPropertyBlock(null);
        }
    }
}
