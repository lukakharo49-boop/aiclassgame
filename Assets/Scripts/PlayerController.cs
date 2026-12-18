using UnityEngine;

namespace LanternHollow
{
    // Drives the player with Unity 2D physics (Rigidbody2D + BoxCollider2D).
    // Builds the full side-scrolling course at Awake from Tuning values.
    // Player.cs (pure logic) and its tests are left untouched.
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        // === Components ===
        private Rigidbody2D rb;
        private BoxCollider2D coll;
        private Transform cam;

        // === State ===
        private bool isOnGround;
        private bool facingRight = true;
        private float jumpBuffer;
        private float coyote;
        private Vector3 respawnPoint;
        private bool hasWon;
        private float progress;

        // === Read-only exposure for the next (presentation/HUD) pass ===
        public bool IsOnGround => isOnGround;
        public bool HasWon => hasWon;
        public float Progress => progress;
        public Vector3 Position => transform.position;

        void Awake()
        {
            // --- Remove legacy 3D collider/renderer ---
            var old3D = GetComponent<Collider>();
            if (old3D != null) Destroy(old3D);
            var oldRen = GetComponent<Renderer>();
            if (oldRen != null) oldRen.enabled = false;

            // --- Normalize scale ---
            transform.localScale = Vector3.one;

            // --- 2D Collider: centred, frictionless ---
            coll = GetComponent<BoxCollider2D>();
            coll.size = new Vector2(Tuning.PlayerColliderWidth, Tuning.PlayerColliderHeight);
            coll.offset = Vector2.zero;
            coll.sharedMaterial = new PhysicsMaterial2D("Frictionless") { friction = 0f };

            // --- 2D Rigidbody ---
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.gravityScale = Mathf.Abs(Physics2D.gravity.y) > 0.0001f
                ? Tuning.Gravity / Mathf.Abs(Physics2D.gravity.y)
                : 1f;

            // --- Disable legacy floor object in scene ---
            var oldFloor = GameObject.Find("Floor");
            if (oldFloor != null) oldFloor.SetActive(false);

            // --- Set spawn position ---
            respawnPoint = new Vector3(
                Tuning.SpawnX,
                Tuning.FloorY + Tuning.FloorThickness * 0.5f + Tuning.PlayerColliderHeight * 0.5f + 0.02f,
                0f
            );
            transform.position = respawnPoint;
            startPoint = respawnPoint;
            cam = Camera.main?.transform;

            // --- Set orthographic camera size and initial position ---
            if (cam != null)
            {
                var camCam = cam.GetComponent<Camera>();
                if (camCam != null) camCam.orthographicSize = Tuning.CameraSize;
                cam.position = new Vector3(Tuning.CameraMinX, Tuning.CameraY, cam.position.z);
            }

            // --- Build the entire course from code ---
            BuildCourse();

            // --- Station view handles all art/HUD/sounds ---
            gameObject.AddComponent<StationView>();
        }

        private Vector3 startPoint;
        private Exit airlock;
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        public float CheckpointX => respawnPoint.x;
        private float horizontal;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
                return;
            }
            if (hasWon) return;
            SetInput(Input.GetAxisRaw("Horizontal"), Input.GetKeyDown(KeyCode.Space));
            progress = Mathf.InverseLerp(Tuning.SpawnX, Tuning.FinalX, transform.position.x);
        }

        void SetInput(float direction, bool jump)
        {
            horizontal = direction;
            if (jump) jumpBuffer = Tuning.JumpBufferTime;
            if (direction != 0) facingRight = direction > 0;
        }

        public bool FacingRight => facingRight;

        void FixedUpdate()
        {
            if (hasWon) return;
            if (rb.position.y < Tuning.KillY)
            {
                Respawn();
                return;
            }
            // Only a supporting surface can recharge the jump.
            isOnGround = false;
            int count = coll.GetContacts(contacts);
            for (int i = 0; i < count; ++i)
                if (contacts[i].normal.y > .5f && rb.linearVelocity.y <= 0.01f)
                    isOnGround = true;

            coyote = isOnGround ? Tuning.CoyoteTime : Mathf.Max(0, coyote - Time.fixedDeltaTime);
            var speed = new Vector2(horizontal * Tuning.MoveSpeed, rb.linearVelocity.y);
            if (jumpBuffer > 0 && coyote > 0)
            {
                speed.y = Tuning.JumpSpeed;
                jumpBuffer = coyote = 0;
                isOnGround = false;
            }
            rb.linearVelocity = speed;
            jumpBuffer = Mathf.Max(0, jumpBuffer - Time.fixedDeltaTime);
        }

        void Restart()
        {
            respawnPoint = startPoint;
            airlock.ResetReached();
            facingRight = true;
            Respawn();
        }

        void Respawn()
        {
            hasWon = isOnGround = false;
            jumpBuffer = coyote = horizontal = 0;
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
            rb.position = respawnPoint;
            transform.position = respawnPoint;
            progress = Mathf.InverseLerp(Tuning.SpawnX, Tuning.FinalX, respawnPoint.x);
            cam.position = new Vector3(Mathf.Clamp(respawnPoint.x, Tuning.CameraMinX, Tuning.CameraMaxX), Tuning.CameraY, cam.position.z);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Exit>() != null)
            {
                hasWon = true;
                progress = 1;
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
                return;
            }
            if (other.CompareTag("Respawn")) Respawn();
            var cp = other.GetComponent<Checkpoint>();
            if (cp != null && cp.transform.position.x > respawnPoint.x)
                respawnPoint = new Vector3(cp.transform.position.x, startPoint.y, 0);
        }

        void LateUpdate()
        {
            // Smooth, clamped camera follow
            if (cam != null)
            {
                float targetX = Mathf.Clamp(transform.position.x, Tuning.CameraMinX, Tuning.CameraMaxX);
                float smoothX = Mathf.Lerp(cam.position.x, targetX, 1f - Mathf.Exp(-Tuning.CameraSmoothSpeed * Time.deltaTime));
                cam.position = new Vector3(smoothX, Tuning.CameraY, cam.position.z);
            }
        }

        // ===== Course builder: all geometry created at Awake =====
        void BuildCourse()
        {
            // Floor segments (static BoxCollider2D, no Rigidbody2D)
            CreateFloor("Floor1", new Vector3(Tuning.Floor1X, Tuning.FloorY, 0f));
            CreateFloor("Floor2", new Vector3(Tuning.Floor2X, Tuning.FloorY, 0f));
            CreateFloor("Floor3", new Vector3(Tuning.Floor3X, Tuning.FloorY, 0f));

            // Side boundaries
            CreateBoundary("LeftBoundary", new Vector3(Tuning.LeftBoundaryX, 0f, 0f));
            CreateBoundary("RightBoundary", new Vector3(Tuning.RightBoundaryX, 0f, 0f));

            // Checkpoints (safe respawn points)
            float cpY = Tuning.FloorY + Tuning.FloorThickness * 0.5f + 0.25f;
            CreateCheckpoint("Checkpoint1", new Vector3(Tuning.Checkpoint1X, cpY, 0f));
            CreateCheckpoint("Checkpoint2", new Vector3(Tuning.Checkpoint2X, cpY, 0f));

            // Three reachable broken panels (Obstacle)
            float obstacleY = Tuning.FloorY + Tuning.FloorThickness * 0.5f + Tuning.ObstacleColliderHeight * 0.5f;
            CreateObstacle("Obstacle1", new Vector3(Tuning.Obstacle1X, obstacleY, 0f));
            CreateObstacle("Obstacle2", new Vector3(Tuning.Obstacle2X, obstacleY, 0f));
            CreateObstacle("Obstacle3", new Vector3(Tuning.Obstacle3X, obstacleY, 0f));

            // Two forgiving gaps with instant respawn triggers below them
            CreateRespawnTrigger("Gap1Respawn", new Vector3(Tuning.Gap1RespawnX, Tuning.KillY, 0f));
            CreateRespawnTrigger("Gap2Respawn", new Vector3(Tuning.Gap2RespawnX, Tuning.KillY, 0f));

            // Final exit trigger
            float exitY = Tuning.FloorY + Tuning.FloorThickness * 0.5f + Tuning.ExitColliderHeight * 0.5f;
            for (int s=1; s<Tuning.SectorCount; s++)
            {
                float offset=s*Tuning.SectorLength;
                for(int i=0;i<3;i++)
                {
                    string suffix=s+"_"+i;
                    float center=offset+Tuning.Floor1X+i*(Tuning.Floor2X-Tuning.Floor1X);
                    CreateFloor("Deck"+suffix,new Vector3(center,Tuning.FloorY,0));
                    CreateObstacle("Panel"+suffix,new Vector3(offset+Tuning.PanelX(s,i),obstacleY,0));
                    float relay=i==0?Tuning.Checkpoint1X:i==1?Tuning.Checkpoint2X:Tuning.ThirdRelay-Tuning.SectorLength;
                    CreateCheckpoint("Relay"+suffix,new Vector3(offset+relay,cpY,0));
                }
            }
            CreateExit("Exit", new Vector3(Tuning.FinalX, exitY, 0f));
        }

        void CreateFloor(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(Tuning.FloorSegmentWidth, Tuning.FloorThickness);
            c.offset = Vector2.zero;
        }

        void CreateBoundary(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(Tuning.BoundaryThickness, Tuning.BoundaryHeight);
            c.offset = Vector2.zero;
        }

        void CreateCheckpoint(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(1f, Tuning.CameraSize);
            c.offset = Vector2.zero;
            c.isTrigger = true;
            go.AddComponent<Checkpoint>();
        }

        void CreateObstacle(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(Tuning.ObstacleColliderWidth, Tuning.ObstacleColliderHeight);
            c.offset = Vector2.zero;
            go.AddComponent<Obstacle>();
        }

        void CreateRespawnTrigger(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(Tuning.RespawnTriggerWidth, Tuning.RespawnTriggerHeight);
            c.offset = Vector2.zero;
            c.isTrigger = true;
            go.tag = "Respawn";
        }

        void CreateExit(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = new Vector2(Tuning.ExitColliderWidth, Tuning.ExitColliderHeight);
            c.offset = Vector2.zero;
            c.isTrigger = true;
            airlock = go.AddComponent<Exit>();
        }
    }

    public class Checkpoint : MonoBehaviour { }
}
