using UnityEngine;

namespace MEYA.BattleRoyale
{
    /// <summary>
    /// Legacy-input fallback plus touch zones; no UI package is required.
    /// Left half: virtual stick. Upper-right: drag to aim. Lower-right: hold fire.
    /// Replace the OnGUI hints with production Canvas controls without changing networking.
    /// </summary>
    public sealed class MeyaMobileControls : MonoBehaviour
    {
        public static MeyaMobileControls Instance { get; private set; }

        [SerializeField, Range(0.1f, 2f)] private float lookSensitivity = 0.65f;
        [SerializeField, Range(60f, 500f)] private float stickRadius = 150f;
        private Vector2 _move;
        private Vector2 _look;
        private bool _fire;
        private int _moveFinger = -1;
        private int _lookFinger = -1;
        private Vector2 _moveOrigin;
        private Vector2 _movePosition;

        public Vector2 Move => _move;
        public Vector2 ConsumeLook()
        {
            Vector2 value = _look;
            _look = Vector2.zero;
            return value;
        }
        public bool FireHeld => _fire || Input.GetMouseButton(0) && !IsPointerOverTouchHud();
        public bool JumpPressed => Input.GetKeyDown(KeyCode.Space);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            _move = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            _look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * lookSensitivity;
            _fire = Input.GetMouseButton(0) && !IsPointerOverTouchHud();

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 p = touch.position;
                if (touch.phase == TouchPhase.Began)
                {
                    if (p.x < Screen.width * 0.48f && _moveFinger == -1)
                    {
                        _moveFinger = touch.fingerId;
                        _moveOrigin = p;
                        _movePosition = p;
                    }
                    else if (p.x >= Screen.width * 0.48f && p.y >= Screen.height * 0.30f && _lookFinger == -1)
                    {
                        _lookFinger = touch.fingerId;
                    }
                }

                if (touch.fingerId == _moveFinger)
                {
                    _movePosition = p;
                    Vector2 delta = (p - _moveOrigin) / Mathf.Max(stickRadius, 1f);
                    _move = Vector2.ClampMagnitude(delta, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        _moveFinger = -1;
                        _move = Vector2.zero;
                    }
                }
                else if (touch.fingerId == _lookFinger)
                {
                    if (touch.phase == TouchPhase.Moved)
                        _look += touch.deltaPosition * (lookSensitivity / 10f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                        _lookFinger = -1;
                }
            }

            // Hold fire in the lower-right touch zone.
            _fire = Input.GetMouseButton(0) && !IsPointerOverTouchHud();
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.position.x > Screen.width * 0.72f && t.position.y < Screen.height * 0.30f &&
                    t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                    _fire = true;
            }
        }

        private bool IsPointerOverTouchHud()
        {
            Vector3 p = Input.mousePosition;
            return p.x > Screen.width * 0.72f && p.y < Screen.height * 0.30f;
        }

        private void OnGUI()
        {
            if (Screen.width > 900) return;
            GUI.color = new Color(1f, 1f, 1f, 0.55f);
            float size = Mathf.Clamp(Screen.width * 0.18f, 90f, 170f);
            GUI.Box(new Rect(24, Screen.height - size - 24, size, size), "MOVE");
            GUI.Box(new Rect(Screen.width - size * 1.65f, Screen.height - size - 24, size * 1.65f, size), "DRAG TO AIM");
            GUI.Box(new Rect(Screen.width - size - 26, Screen.height - size * 0.82f - 28, size, size * 0.72f), "FIRE");
            GUI.color = Color.white;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
