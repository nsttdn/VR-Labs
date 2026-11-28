using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Тестова камера / гравець від першої особи на фізичному тілі.
    /// WASD — рух, миша — огляд, Shift — прискорення, Space — стрибок,
    /// Esc — звільнити курсор, ЛКМ у вікні Game — знову захопити.
    /// Рух виконується через Rigidbody, тому гравець не проходить крізь стіни
    /// та може штовхати незакріплені предмети.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Рух")]
        public float walkSpeed = 3.5f;
        public float sprintSpeed = 6f;
        public float acceleration = 20f;
        public float jumpHeight = 1.0f;

        [Header("Огляд")]
        public Transform cameraPivot;
        public float mouseSensitivity = 2.0f;
        public float minPitch = -80f;
        public float maxPitch = 80f;

        [Header("Перевірка землі")]
        public LayerMask groundMask = ~0;
        public float groundCheckDistance = 0.15f;

        Rigidbody rb;
        CapsuleCollider capsule;
        float yaw;
        float pitch;
        Vector2 moveInput;
        bool jumpQueued;
        bool grounded;

        public bool IsGrounded => grounded;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            capsule = GetComponent<CapsuleCollider>();

            // Гравець не повинен перекидатися від зіткнень.
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            if (cameraPivot == null && Camera.main != null)
                cameraPivot = Camera.main.transform;

            yaw = transform.eulerAngles.y;
        }

        void Start() => LockCursor(true);

        void Update()
        {
            // --- Курсор ---
            if (InputAdapter.Escape()) LockCursor(false);
            else if (Cursor.lockState != CursorLockMode.Locked && InputAdapter.FireDown()) LockCursor(true);

            // --- Огляд мишею ---
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = InputAdapter.Look() * mouseSensitivity;
                yaw += look.x;
                pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
                if (cameraPivot != null)
                    cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            // --- Клавіатура (зчитуємо в Update, застосовуємо у FixedUpdate) ---
            moveInput = Vector2.ClampMagnitude(InputAdapter.Move(), 1f);
            if (InputAdapter.Jump()) jumpQueued = true;
        }

        void FixedUpdate()
        {
            grounded = CheckGrounded();

            // Поворот тіла по горизонталі через фізику.
            rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

            // Бажана горизонтальна швидкість у світових координатах.
            float speed = InputAdapter.Sprint() ? sprintSpeed : walkSpeed;
            Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 target = (forward * moveInput.y + right * moveInput.x) * speed;

            Vector3 v = rb.linearVelocity;
            Vector3 horizontal = new Vector3(v.x, 0f, v.z);
            float control = grounded ? 1f : 0.3f; // у повітрі керованість менша
            horizontal = Vector3.MoveTowards(horizontal, target, acceleration * control * Time.fixedDeltaTime);

            float vertical = v.y;
            if (jumpQueued && grounded)
            {
                // v = sqrt(2 g h) — швидкість, потрібна для стрибка на висоту h
                vertical = Mathf.Sqrt(2f * -Physics.gravity.y * jumpHeight);
                EventLog.Info("Стрибок");
            }
            jumpQueued = false;

            rb.linearVelocity = new Vector3(horizontal.x, vertical, horizontal.z);
        }

        bool CheckGrounded()
        {
            float radius = capsule.radius * 0.95f;
            Vector3 origin = transform.position + capsule.center
                             + Vector3.up * (radius - capsule.height * 0.5f + 0.05f);
            return Physics.SphereCast(origin, radius, Vector3.down, out _,
                                      groundCheckDistance + 0.05f, groundMask,
                                      QueryTriggerInteraction.Ignore);
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
