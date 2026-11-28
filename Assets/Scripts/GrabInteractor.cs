using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Взяти / покласти / кинути предмет з клавіатури та миші.
    /// E — взяти предмет під прицілом або відпустити його, ЛКМ — кинути.
    /// Утримуваний предмет рухається за точкою перед камерою через швидкість
    /// Rigidbody, тож він не проходить крізь стіни й зіштовхується з іншими тілами.
    /// </summary>
    public class GrabInteractor : MonoBehaviour
    {
        public Camera viewCamera;
        public float reach = 3f;
        public float grabRadius = 0.15f;
        public float holdDistance = 1.6f;
        public float followStrength = 15f;
        public float throwSpeed = 9f;
        public float maxMass = 20f;

        Rigidbody held;
        float savedDamping;

        public Rigidbody Held => held;

        void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
        }

        void Update()
        {
            if (InputAdapter.Interact())
            {
                if (held != null) Release(Vector3.zero);
                else TryGrab();
            }
            else if (held != null && InputAdapter.FireDown() && Cursor.lockState == CursorLockMode.Locked)
            {
                Release(viewCamera.transform.forward * throwSpeed);
            }
        }

        void FixedUpdate()
        {
            if (held == null) return;
            Vector3 target = viewCamera.transform.position + viewCamera.transform.forward * holdDistance;
            Vector3 toTarget = target - held.position;
            held.linearVelocity = toTarget * followStrength;
            held.angularVelocity = Vector3.Lerp(held.angularVelocity, Vector3.zero, 0.2f);

            // Якщо предмет застряг за перешкодою — відпускаємо.
            if (toTarget.magnitude > reach) Release(Vector3.zero);
        }

        void TryGrab()
        {
            // SphereCast («товстий» промінь) прощає неточне прицілювання на дрібні деталі.
            var ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (!Physics.SphereCast(ray, grabRadius, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
            {
                EventLog.Info("Поруч немає предмета (підійдіть ближче)");
                return;
            }

            var body = hit.rigidbody;
            if (body == null || body.isKinematic || body.mass > maxMass || body.GetComponent<PlayerController>() != null)
            {
                EventLog.Info($"«{hit.collider.name}» не можна взяти");
                return;
            }

            held = body;
            held.useGravity = false;
            savedDamping = held.linearDamping;
            held.linearDamping = 5f;
            EventLog.Info($"Взято: {held.name}");
        }

        void Release(Vector3 velocity)
        {
            held.useGravity = true;
            held.linearDamping = savedDamping;
            held.linearVelocity = velocity;
            EventLog.Info(velocity == Vector3.zero ? $"Відпущено: {held.name}" : $"Кинуто: {held.name}");
            held = null;
        }
    }
}
