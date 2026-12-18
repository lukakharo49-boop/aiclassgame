namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 4.4f;     // units per second
        public const float Gravity = 18f;       // units per second, per second
        public const float JumpSpeed = 5.88f;   // units per second, upwards

        // Collider sizes (units).
        public const float PlayerColliderWidth = 0.4f;
        public const float PlayerColliderHeight = 0.8f;
        public const float ObstacleColliderWidth = 0.64f;
        public const float ObstacleColliderHeight = 0.64f;
        public const float ExitColliderWidth = 0.64f;
        public const float ExitColliderHeight = 0.96f;

        // Jump buffer / coyote time (seconds)
        public const float JumpBufferTime = 0.1f;
        public const float CoyoteTime = 0.1f;
        public const float RunStride = 1.62f;   // world units per full cycle
        public const float RunThreshold = 0.15f;
        public const float JumpAnimTime = 0.5f;   // seconds for full jump tuck cycle

        // Course layout
        public const float FloorY = -0.4f;
        public const float FloorThickness = 0.4f;
        public const float FloorSegmentWidth = 9f;
        public const float Floor1X = 4.5f;
        public const float Floor2X = 15f;
        public const float Floor3X = 25.5f;

        public const float BoundaryThickness = 1f;
        public const float BoundaryHeight = 20f;
        public const float LeftBoundaryX = -0.5f;
        public const float RightBoundaryX = 30.5f;

        // Obstacles (broken panels) - placed on floor segments
        public const float Obstacle1X = 3.8f;
        public const float Obstacle2X = 14.8f;
        public const float Obstacle3X = 25.2f;

        // Checkpoints (safe respawn points)
        public const float Checkpoint1X = 6.7f;
        public const float Checkpoint2X = 17.2f;

        // Gaps / respawn
        public const float KillY = -2f;
        public const float Gap1RespawnX = 9.75f;
        public const float Gap2RespawnX = 20.25f;
        public const float RespawnTriggerWidth = 2f;
        public const float RespawnTriggerHeight = 1f;

        // Exit
        public const float ExitX = 28.5f;

        // Sector layout
        public const int SectorCount = 18;
        public const float SectorLength = 31.5f;
        public const float FinalX = ExitX + (SectorCount - 1) * SectorLength;
        public const float ThirdRelay = 27.3f;

        // Panel x positions per sector and lane
        // Base x is Obstacle1X, Obstacle2X, Obstacle3X respectively
        // For sector 0 return base x
        // Otherwise add (((sector * (lane + 2) + lane) % 5) - 2) * 0.32f
        // This gives five safe jump timings
        public static float PanelX(int sector, int lane)
        {
            switch (sector)
            {
                case 0: return Obstacle1X;
                case 1: return Obstacle2X;
                case 2: return Obstacle3X;
                default: return Obstacle1X + (((sector * (lane + 2) + lane) % 5) - 2) * 0.32f;
            }
        }

        // Camera
        public const float CameraSize = 2.45f;
        public const float CameraSmoothSpeed = 10f;
        public const float CameraMinX = 3.3f;
        public const float CameraMaxX = 26.7f;
        public const float CameraY = 1.05f;

        // Spawn
        public const float SpawnX = 1f;
    }
}
