using UnityEngine;

namespace GameCore.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 750.0f;
        private Vector2 _moveDirection;
        private int _doorsPassed = 0;
        private int _totalDoors = 0;
        private bool _hasKey = false;
        private bool _isGameFinished = false;

        private Rigidbody2D _rb;
        private IInputHandler _inputHandler;

        private float _lastBounceTime = 0f;
        private const float _bounceCooldown = 0.05f;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            _inputHandler = Application.isMobilePlatform ? new TouchInputHandler() : new MouseInputHandler();

            ResetLevelData();
        }

        public void ResetLevelData()
        {
            _doorsPassed = 0;
            _totalDoors = Level.LevelLoader.Instance.CurrentLevelData.doorPositions.Count;
            _hasKey = false;
            _isGameFinished = false;
            _moveDirection = Vector2.zero;
        }

        private void Update()
        {
            if (_isGameFinished) return;
            _inputHandler.HandleInput(ref _moveDirection);
        }

        private void FixedUpdate()
        {
            if (_isGameFinished) return;
            MovePlayer();
        }

        private void MovePlayer()
        {
            if (_moveDirection != Vector2.zero && Time.deltaTime > 0f)
            {
                Vector2 targetPosition = _rb.position + _moveDirection * _moveSpeed * Time.deltaTime;
                _rb.MovePosition(targetPosition);
            }
            else
            {
                _rb.velocity = Vector2.zero;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_isGameFinished) return;

            if (collision.gameObject.CompareTag(Core.TagConstants.Get(Core.Tag.Wall)))
            {
                Bounce(collision);
            }
            else if (collision.gameObject.CompareTag(Core.TagConstants.Get(Core.Tag.Door)))
            {
                HandleDoorCollision(collision);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isGameFinished) return;

            string tag = other.tag;

            if (tag == Core.TagConstants.Get(Core.Tag.Coin))
            {
                HandleCoinPickup(other);
                Misc.Services.VibroManager.Vibrate();
            }
            else if (tag == Core.TagConstants.Get(Core.Tag.Key))
            {
                HandleKeyPickup(other);
                Misc.Services.VibroManager.Vibrate();
            }
        }

        private void Bounce(Collision2D collision)
        {
            if (Time.time - _lastBounceTime < _bounceCooldown)
                return;

            _lastBounceTime = Time.time;

            ContactPoint2D contact = collision.contacts[0];
            Vector2 normal = contact.normal;
            Vector2 tangent = Vector2.Perpendicular(normal).normalized;

            _moveDirection = Vector2.Dot(_moveDirection, tangent) * tangent;

            if (_moveDirection.magnitude < 0.1f)
                _moveDirection = Vector2.zero;
        }

        private void HandleDoorCollision(Collision2D collision)
        {
            if (!_hasKey)
            {
                Bounce(collision);
                return;
            }

            var door = collision.gameObject.GetComponent<Level.DoorController>();
            if (door != null && door.IsOpening)
            {
                Bounce(collision);
                return;
            }

            Bounce(collision);
            Misc.Services.VibroManager.Vibrate();
            _hasKey = false;
            _doorsPassed++;

            Core.GameManager.Instance.AddScore(3);

            if (door != null)
                door.Open();

            if (_doorsPassed >= _totalDoors)
            {
                Core.GameManager.Instance.FinishGame();
                OnGameFinished();
            }
        }

        private void HandleCoinPickup(Collider2D other)
        {
            Destroy(other.gameObject);
            Core.GameManager.Instance.AddCoins();
            Core.GameManager.Instance.AddScore(1);
        }

        private void HandleKeyPickup(Collider2D other)
        {
            Destroy(other.gameObject);
            _hasKey = true;
            Core.GameManager.Instance.AddScore(2);
        }

        private void OnGameFinished()
        {
            _isGameFinished = true;
            _moveDirection = Vector2.zero;
            _rb.velocity = Vector2.zero;
        }
    }
}