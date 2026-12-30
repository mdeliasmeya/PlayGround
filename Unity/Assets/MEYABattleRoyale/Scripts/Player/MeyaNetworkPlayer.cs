using Fusion;
using UnityEngine;

namespace MEYA.BattleRoyale
{
    /// <summary>
    /// Host-authoritative character simulation. Clients send input only; movement, hit tests,
    /// health and respawns are simulated by the Fusion State Authority.
    /// </summary>
    [RequireComponent(typeof(NetworkObject), typeof(NetworkTransform), typeof(CharacterController))]
    public sealed class MeyaNetworkPlayer : NetworkBehaviour
    {
        private const float WalkSpeed = 7.2f;
        private const float SprintSpeed = 10.2f;
        private const float Gravity = 24f;
        private const float JumpSpeed = 8.5f;
        private const float FireInterval = 0.22f;
        private const float RespawnSeconds = 5f;
        private const float WeaponRange = 140f;
        private const int BodyDamage = 25;

        [Header("Prefab references")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private LayerMask hitMask = ~0;

        [Networked] public int Health { get; private set; }
        [Networked] public NetworkBool Alive { get; private set; }
        [Networked] private float MoveSpeed01 { get; set; }
        [Networked] private float AimPitch { get; set; }
        [Networked] private TickTimer FireCooldown { get; set; }
        [Networked] private TickTimer RespawnTimer { get; set; }
        [Networked] private NetworkButtons PreviousButtons { get; set; }

        private CharacterController _controller;
        private float _verticalVelocity;
        private Camera _localCamera;
        private MeyaFollowCamera _followCamera;
        private Renderer[] _renderers;

        public override void Spawned()
        {
            _controller = GetComponent<CharacterController>();
            _renderers = visualRoot != null ? visualRoot.GetComponentsInChildren<Renderer>(true) : GetComponentsInChildren<Renderer>(true);
            if (Object.HasStateAuthority)
            {
                Health = 100;
                Alive = true;
                _controller.enabled = true;
            }
            else
            {
                // The server owns collisions and physical movement; proxies are interpolated by NetworkTransform.
                _controller.enabled = false;
            }

            if (Object.HasInputAuthority)
            {
                CreateLocalCamera();
                if (MeyaSessionManager.Instance != null) MeyaSessionManager.Instance.RegisterLocalAvatar(this);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (!Object.HasStateAuthority) return;

            if (!Alive)
            {
                if (RespawnTimer.Expired(Runner)) Respawn();
                PreviousButtons = default;
                return;
            }

            if (!GetInput(out MeyaNetworkInput input)) return;

            transform.Rotate(0f, input.Look.x * 2.8f, 0f, Space.World);
            AimPitch = Mathf.Clamp(AimPitch - input.Look.y * 2.1f, -35f, 55f);

            bool grounded = _controller.isGrounded;
            if (grounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            if (input.Buttons.IsSet(MeyaButtons.Jump) && grounded)
                _verticalVelocity = JumpSpeed;
            _verticalVelocity -= Gravity * Runner.DeltaTime;

            Vector3 direction = transform.forward * input.Move.y + transform.right * input.Move.x;
            direction = Vector3.ClampMagnitude(direction, 1f);
            bool sprinting = input.Move.y > 0.8f;
            float speed = sprinting ? SprintSpeed : WalkSpeed;
            _controller.Move((direction * speed + Vector3.up * _verticalVelocity) * Runner.DeltaTime);
            MoveSpeed01 = direction.magnitude * (sprinting ? 1f : 0.72f);

            if (input.Buttons.IsSet(MeyaButtons.Fire) && FireCooldown.ExpiredOrNotRunning(Runner))
                FireAuthoritative();
            PreviousButtons = input.Buttons;
        }

        public override void Render()
        {
            bool alive = Alive;
            if (visualRoot != null) visualRoot.SetActive(alive);
            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", MoveSpeed01);
                animator.SetBool("IsDead", !alive);
            }
        }

        private void FireAuthoritative()
        {
            FireCooldown = TickTimer.CreateFromSeconds(Runner, FireInterval);
            Vector3 origin = muzzle != null ? muzzle.position : transform.position + Vector3.up * 1.45f;
            Quaternion aim = Quaternion.Euler(AimPitch, transform.eulerAngles.y, 0f);
            Vector3 direction = aim * Vector3.forward;
            if (!Physics.Raycast(origin, direction, out RaycastHit hit, WeaponRange, hitMask, QueryTriggerInteraction.Ignore)) return;
            MeyaNetworkPlayer victim = hit.collider.GetComponentInParent<MeyaNetworkPlayer>();
            if (victim != null && victim != this && victim.Object.HasStateAuthority)
                victim.ApplyDamage(BodyDamage);
        }

        public void ApplyDamage(int amount)
        {
            if (!Object.HasStateAuthority || !Alive || amount <= 0) return;
            Health = Mathf.Max(0, Health - amount);
            if (Health == 0)
            {
                Alive = false;
                _controller.enabled = false;
                RespawnTimer = TickTimer.CreateFromSeconds(Runner, RespawnSeconds);
            }
        }

        private void Respawn()
        {
            transform.SetPositionAndRotation(MeyaSessionManager.PickSpawnPosition(), Quaternion.identity);
            _verticalVelocity = 0f;
            _controller.enabled = true;
            Health = 100;
            Alive = true;
            RespawnTimer = TickTimer.None;
        }

        private void CreateLocalCamera()
        {
            var cameraObject = new GameObject("MEYA_LocalThirdPersonCamera");
            _localCamera = cameraObject.AddComponent<Camera>();
            _localCamera.fieldOfView = 70f;
            _localCamera.nearClipPlane = 0.08f;
            _localCamera.farClipPlane = 260f;
            cameraObject.tag = "MainCamera";
            _followCamera = cameraObject.AddComponent<MeyaFollowCamera>();
            _followCamera.Initialize(this);
            Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = Application.isMobilePlatform;
        }

        public float CameraPitch => AimPitch;

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (_localCamera != null) Destroy(_localCamera.gameObject);
        }
    }

    public sealed class MeyaFollowCamera : MonoBehaviour
    {
        private MeyaNetworkPlayer _target;
        private Vector3 _velocity;

        public void Initialize(MeyaNetworkPlayer target) => _target = target;

        private void LateUpdate()
        {
            if (_target == null) return;
            Quaternion yaw = Quaternion.Euler(0f, _target.transform.eulerAngles.y, 0f);
            Quaternion view = Quaternion.Euler(_target.CameraPitch, _target.transform.eulerAngles.y, 0f);
            Vector3 focus = _target.transform.position + Vector3.up * 1.5f;
            Vector3 desired = focus - yaw * Vector3.forward * 4.8f + Vector3.up * 1.0f;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, 0.075f);
            transform.rotation = view;
        }
    }
}
