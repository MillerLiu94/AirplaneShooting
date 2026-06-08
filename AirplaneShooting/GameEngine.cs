using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AirplaneShooting.Entities;

namespace AirplaneShooting
{
    public class GameEngine
    {
        public GameState State { get; private set; }
        private Timer gameTimer;
        private MainForm mainForm;
        private Random rand = new Random();

        // Art improvement fields
        private Point[] largeStars;
        private Point[] smallStars;
        private float[] muzzleFlashTimers = new float[2];
        private int frameCounter;

        private int nextBulletID = 1;
        private int nextEnemyID = 1;
        private float shootCooldown = 0;
        private float enemyFireTimer = 0;

        private bool keyW, keyA, keyS, keyD, keySpace;

        private bool clientW, clientA, clientS, clientD, clientSpace;
        private float clientShootCooldown = 0;

        public bool IsHostMode { get; set; } = true;
        public bool IsDisconnected { get; set; } = false;

        public const int PlayerWidth = 40;
        public const int PlayerHeight = 40;
        public const int GameWidth = 1024;
        public const int GameHeight = 768;
        public const int SinglePlayerWidth = 640;

        public static int CurrentGameWidth { get; private set; } = GameWidth;
        public static int CurrentGameHeight => GameHeight;

        public static void SetGameWidth(int width)
        {
            CurrentGameWidth = width;
        }

        private const float PlayerSpeed = 5f;
        private const float PlayerBulletSpeed = 8f;
        private const float EnemyBulletSpeed = 4f;
        private const float ShootCooldownTime = 0.15f;
        private const float EnemyFireInterval = 1.5f;

        private const float MinWaveInterval = 1.0f;
        private const float MaxWaveInterval = 3.0f;
        private const int MaxSpawnsPerWave = 7;
        private const float MaxEnemySpeedMult = 2.0f;

        public float ScrollOffset { get; private set; }

        public GameEngine(MainForm form)
        {
            mainForm = form;
            State = new GameState();
            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += OnTick;
            largeStars = GenerateStars(40);
            smallStars = GenerateStars(80);
        }

        private Point[] GenerateStars(int count)
        {
            var pts = new Point[count];
            for (int i = 0; i < count; i++)
                pts[i] = new Point(rand.Next(CurrentGameWidth), rand.Next(CurrentGameHeight));
            return pts;
        }

        public void Start()
        {
            State.Players.Clear();
            State.Players.Add(new Player
            {
                PlayerID = 0,
                X = CurrentGameWidth / 2 - PlayerWidth / 2,
                Y = 700,
                Lives = 3,
                Score = 0,
                IsAlive = true
            });
            State.Enemies.Clear();
            State.Bullets.Clear();
            State.WaveCount = 0;
            State.WaveTimer = 3.0f;
            State.WaveInterval = 3.0f;
            State.SpawnsPerWave = 3;
            State.IsGameOver = false;
            State.HostScore = 0;
            State.ClientScore = 0;

            nextBulletID = 1;
            nextEnemyID = 1;
            shootCooldown = 0;
            enemyFireTimer = 0;
            keyW = keyA = keyS = keyD = keySpace = false;
            ScrollOffset = 0;
            IsHostMode = true;
            IsDisconnected = false;

            gameTimer.Start();
        }

        public void Stop()
        {
            gameTimer.Stop();
        }

        public void SetClientInput(byte keyFlags)
        {
            clientW = (keyFlags & 0x01) != 0;
            clientA = (keyFlags & 0x02) != 0;
            clientS = (keyFlags & 0x04) != 0;
            clientD = (keyFlags & 0x08) != 0;
            clientSpace = (keyFlags & 0x10) != 0;
        }

        public void AddClientPlayer()
        {
            State.Players.Add(new Player
            {
                PlayerID = 1,
                X = CurrentGameWidth / 2 - PlayerWidth / 2 + 60,
                Y = 700,
                Lives = 3,
                Score = 0,
                IsAlive = true
            });
        }

        public void ApplyReceivedState(GameState received)
        {
            State.Players.Clear();
            State.Players.AddRange(received.Players);
            State.Enemies.Clear();
            State.Enemies.AddRange(received.Enemies);
            State.Bullets.Clear();
            State.Bullets.AddRange(received.Bullets);
            State.WaveCount = received.WaveCount;
            State.IsGameOver = received.IsGameOver;
            State.HostScore = received.HostScore;
            State.ClientScore = received.ClientScore;
        }

        public void SetKeyState(Keys key, bool pressed)
        {
            switch (key)
            {
                case Keys.W: keyW = pressed; break;
                case Keys.A: keyA = pressed; break;
                case Keys.S: keyS = pressed; break;
                case Keys.D: keyD = pressed; break;
                case Keys.Space: keySpace = pressed; break;
            }
        }

        public event Action OnUpdated;

        private void OnTick(object sender, EventArgs e)
        {
            float dt = gameTimer.Interval / 1000.0f;
            Update(dt);
            mainForm.InvalidateGamePanel();
            OnUpdated?.Invoke();
        }

        public void Update(float dt)
        {
            if (!IsHostMode) return;
            if (State.IsGameOver) return;

            ScrollOffset += 50 * dt;
            if (ScrollOffset > CurrentGameHeight) ScrollOffset -= CurrentGameHeight;

            ProcessPlayerInput(State.Players[0], keyW, keyA, keyS, keyD, keySpace, ref shootCooldown, 0, dt);

            if (State.Players.Count > 1)
                ProcessPlayerInput(State.Players[1], clientW, clientA, clientS, clientD, clientSpace, ref clientShootCooldown, 1, dt);

            State.WaveTimer -= dt;
            if (State.WaveTimer <= 0)
            {
                SpawnWave();
                State.WaveTimer = State.WaveInterval;
            }

            foreach (var enemy in State.Enemies)
            {
                switch (enemy.State)
                {
                    case EnemyState.Entering:
                        enemy.EnterTimer -= dt;
                        enemy.Y += enemy.Speed;
                        if (enemy.EnterTimer <= 0)
                            enemy.State = EnemyState.Fighting;
                        break;
                    case EnemyState.Fighting:
                        enemy.Y += enemy.Speed * GetSpeedMultiplier();
                        break;
                    case EnemyState.Exploding:
                        enemy.ExplodeTimer -= dt;
                        if (enemy.ExplodeTimer <= 0)
                            enemy.State = EnemyState.Dead;
                        break;
                }
            }
            State.Enemies.RemoveAll(e => e.State == EnemyState.Dead || e.Y > CurrentGameHeight);

            foreach (var bullet in State.Bullets)
            {
                bullet.X += bullet.DirX * bullet.Speed;
                bullet.Y += bullet.DirY * bullet.Speed;
            }
            State.Bullets.RemoveAll(b => b.Y < -20 || b.Y > CurrentGameHeight + 20 || b.X < -20 || b.X > CurrentGameWidth + 20);

            var bulletsToRemove = new List<int>();
            foreach (var bullet in State.Bullets)
            {
                if (bullet.Owner != BulletOwner.Player) continue;
                var owner = State.Players.Find(p => p.PlayerID == bullet.OwnerID);
                if (owner == null) continue;

                foreach (var enemy in State.Enemies)
                {
                    if (enemy.State != EnemyState.Fighting) continue;
                    int ew = EnemyWidth(enemy.Type);
                    int eh = EnemyHeight(enemy.Type);
                    if (bullet.X >= enemy.X && bullet.X <= enemy.X + ew &&
                        bullet.Y >= enemy.Y && bullet.Y <= enemy.Y + eh)
                    {
                        bulletsToRemove.Add(bullet.BulletID);
                        enemy.HP--;
                        if (enemy.HP <= 0)
                        {
                            enemy.State = EnemyState.Exploding;
                            enemy.ExplodeTimer = 0.3f;
                            owner.Score += enemy.ScoreValue;
                            UpdateHostScore();
                        }
                        break;
                    }
                }
            }
            State.Bullets.RemoveAll(b => bulletsToRemove.Contains(b.BulletID));

            foreach (var p in State.Players)
            {
                if (!p.IsAlive) continue;
                foreach (var bullet in State.Bullets)
                {
                    if (bullet.Owner != BulletOwner.Enemy) continue;
                    if (bullet.X >= p.X && bullet.X <= p.X + PlayerWidth &&
                        bullet.Y >= p.Y && bullet.Y <= p.Y + PlayerHeight)
                    {
                        bulletsToRemove.Add(bullet.BulletID);
                        p.Lives--;
                        if (p.Lives <= 0)
                        {
                            p.IsAlive = false;
                            State.IsGameOver = State.Players.TrueForAll(pl => !pl.IsAlive);
                        }
                        break;
                    }
                }
            }
            State.Bullets.RemoveAll(b => bulletsToRemove.Contains(b.BulletID));

            foreach (var p in State.Players)
            {
                if (!p.IsAlive) continue;
                foreach (var enemy in State.Enemies)
                {
                    if (enemy.State != EnemyState.Fighting) continue;
                    int ew = EnemyWidth(enemy.Type);
                    int eh = EnemyHeight(enemy.Type);
                    if (p.X < enemy.X + ew && p.X + PlayerWidth > enemy.X &&
                        p.Y < enemy.Y + eh && p.Y + PlayerHeight > enemy.Y)
                    {
                        enemy.State = EnemyState.Exploding;
                        enemy.ExplodeTimer = 0.3f;
                        p.Lives--;
                        if (p.Lives <= 0)
                        {
                            p.IsAlive = false;
                            State.IsGameOver = State.Players.TrueForAll(pl => !pl.IsAlive);
                        }
                        break;
                    }
                }
            }

            bool anyAlive = State.Players.Exists(p => p.IsAlive);
            int anyScore = 0;
            foreach (var p in State.Players)
                anyScore += p.Score;

            if (anyAlive && anyScore >= 3000)
            {
                enemyFireTimer -= dt;
                if (enemyFireTimer <= 0)
                {
                    var fighters = State.Enemies.FindAll(e => e.State == EnemyState.Fighting);
                    if (fighters.Count > 0)
                    {
                        var target = FindNearestAlivePlayer(fighters[0]);
                        if (target != null)
                        {
                            var shooter = fighters[rand.Next(fighters.Count)];
                            float dx = target.X + PlayerWidth / 2 - (shooter.X + EnemyWidth(shooter.Type) / 2);
                            float dy = target.Y + PlayerHeight / 2 - (shooter.Y + EnemyHeight(shooter.Type) / 2);
                            float len = (float)Math.Sqrt(dx * dx + dy * dy);
                            if (len > 0)
                            {
                                State.Bullets.Add(new Bullet
                                {
                                    BulletID = nextBulletID++,
                                    Owner = BulletOwner.Enemy,
                                    OwnerID = shooter.EnemyID,
                                    X = shooter.X + EnemyWidth(shooter.Type) / 2 - 2,
                                    Y = shooter.Y + EnemyHeight(shooter.Type),
                                    Speed = EnemyBulletSpeed,
                                    DirX = dx / len,
                                    DirY = dy / len
                                });
                            }
                        }
                    }
                    enemyFireTimer = EnemyFireInterval;
                }
            }

            UpdateHostScore();
        }

        private Player FindNearestAlivePlayer(Enemy from)
        {
            float ex = from.X + EnemyWidth(from.Type) / 2;
            float ey = from.Y + EnemyHeight(from.Type) / 2;
            Player nearest = null;
            float minDist = float.MaxValue;
            foreach (var p in State.Players)
            {
                if (!p.IsAlive) continue;
                float dx = p.X + PlayerWidth / 2 - ex;
                float dy = p.Y + PlayerHeight / 2 - ey;
                float d = dx * dx + dy * dy;
                if (d < minDist) { minDist = d; nearest = p; }
            }
            return nearest;
        }

        private void UpdateHostScore()
        {
            if (State.Players.Count > 0) State.HostScore = State.Players[0].Score;
            if (State.Players.Count > 1) State.ClientScore = State.Players[1].Score;
        }

        private void ProcessPlayerInput(Player p, bool w, bool a, bool s, bool d, bool space, ref float cooldown, int ownerID, float dt)
        {
            if (!p.IsAlive) return;
            if (w) p.Y -= PlayerSpeed;
            if (s) p.Y += PlayerSpeed;
            if (a) p.X -= PlayerSpeed;
            if (d) p.X += PlayerSpeed;
            p.X = Math.Max(0, Math.Min(CurrentGameWidth - PlayerWidth, p.X));
            p.Y = Math.Max(0, Math.Min(CurrentGameHeight - PlayerHeight, p.Y));

            cooldown -= dt;
            if (space && cooldown <= 0)
                {
                    State.Bullets.Add(new Bullet
                    {
                        BulletID = nextBulletID++,
                        Owner = BulletOwner.Player,
                        OwnerID = ownerID,
                        X = p.X + PlayerWidth / 2 - 2,
                        Y = p.Y - 10,
                        Speed = PlayerBulletSpeed,
                        DirX = 0,
                        DirY = -1
                    });
                    muzzleFlashTimers[ownerID] = 0.08f;
                    cooldown = ShootCooldownTime;
                }
        }

        private void SpawnWave()
        {
            State.WaveCount++;
            float interval = Math.Max(MinWaveInterval, MaxWaveInterval - State.WaveCount * 0.2f);
            State.WaveInterval = Math.Max(MinWaveInterval, interval);
            int spawns = Math.Min(MaxSpawnsPerWave, 3 + State.WaveCount / 2);
            State.SpawnsPerWave = spawns;
            int score = State.Players[0].Score;

            for (int i = 0; i < spawns; i++)
            {
                EnemyType type;
                if (score < 1000)
                    type = EnemyType.Scout;
                else if (score < 3000)
                    type = rand.Next(3) < 2 ? EnemyType.Scout : EnemyType.Fighter;
                else
                {
                    int r = rand.Next(10);
                    if (r < 4) type = EnemyType.Scout;
                    else if (r < 7) type = EnemyType.Fighter;
                    else type = EnemyType.Tank;
                }

                float x = rand.Next(50, CurrentGameWidth - 50);
                float y = -rand.Next(20, 100) - i * 30;

                int hp;
                float speed;
                switch (type)
                {
                    case EnemyType.Scout: hp = 1; speed = 2f; break;
                    case EnemyType.Fighter: hp = 3; speed = 1.5f; break;
                    case EnemyType.Tank: hp = 5; speed = 1f; break;
                    default: hp = 1; speed = 2f; break;
                }

                State.Enemies.Add(new Enemy
                {
                    EnemyID = nextEnemyID++,
                    Type = type,
                    HP = hp,
                    MaxHP = hp,
                    X = x,
                    Y = y,
                    Speed = speed,
                    State = EnemyState.Entering,
                    EnterTimer = 0.5f,
                    ExplodeTimer = 0.3f
                });
            }
        }

        private float GetSpeedMultiplier()
        {
            int score = State.Players[0].Score;
            return Math.Min(1.0f + score / 5000.0f, MaxEnemySpeedMult);
        }

        public static int EnemyWidth(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Scout: return 25;
                case EnemyType.Fighter: return 35;
                case EnemyType.Tank: return 50;
                default: return 25;
            }
        }

        public static int EnemyHeight(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Scout: return 25;
                case EnemyType.Fighter: return 35;
                case EnemyType.Tank: return 50;
                default: return 25;
            }
        }

        public void Render(Graphics g)
        {
            frameCounter++;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // === Background ===
            using (var bg = new SolidBrush(Color.FromArgb(10, 10, 34)))
                g.FillRectangle(bg, 0, 0, CurrentGameWidth, CurrentGameHeight);

            // Nebula effect: 3 large semi-transparent ellipses drifting slowly
            float[] nebX = { 100, 700, 400 };
            float[] nebY = { 200, 500, -100 };
            float[] nebW = { 300, 200, 250 };
            float[] nebH = { 200, 150, 180 };
            Color[] nebColors = {
                Color.FromArgb(15, 80, 40, 120),
                Color.FromArgb(12, 120, 30, 80),
                Color.FromArgb(18, 40, 60, 140)
            };
            for (int i = 0; i < 3; i++)
            {
                float ny = (nebY[i] + ScrollOffset * 0.2f) % (CurrentGameHeight + 100) - 100;
                using (var brush = new SolidBrush(nebColors[i]))
                    g.FillEllipse(brush, nebX[i], ny, nebW[i], nebH[i]);
            }

            // Parallax stars: large (40, fast) + small (80, slow)
            foreach (var pt in largeStars)
            {
                float y = (pt.Y + ScrollOffset * 2) % CurrentGameHeight;
                int bright = 180 + (pt.X % 75);
                using (var brush = new SolidBrush(Color.FromArgb(bright, bright, bright)))
                    g.FillRectangle(brush, pt.X, y, 2, 2);
            }
            foreach (var pt in smallStars)
            {
                float y = (pt.Y + ScrollOffset) % CurrentGameHeight;
                int bright = 80 + (pt.X % 100);
                using (var brush = new SolidBrush(Color.FromArgb(bright, bright, bright)))
                    g.FillRectangle(brush, pt.X, y, 1, 1);
            }

            // === Player Airplane ===
            foreach (var p in State.Players)
            {
                if (!p.IsAlive) continue;
                Color primary = p.PlayerID == 0
                    ? Color.FromArgb(0, 255, 136)
                    : Color.FromArgb(0, 212, 255);
                Color glow = p.PlayerID == 0
                    ? Color.FromArgb(80, 0, 255, 136)
                    : Color.FromArgb(80, 0, 212, 255);
                Color cockpitColor = p.PlayerID == 0
                    ? Color.FromArgb(120, 180, 255, 200)
                    : Color.FromArgb(120, 180, 240, 255);

                float px = p.X, py = p.Y;

                // Engine flame (flickering triangle)
                float flameLen = 14 + 6 * (float)Math.Sin(frameCounter * 0.25f + p.PlayerID * 1.5);
                PointF[] flame = {
                    new PointF(px + 14, py + 35),
                    new PointF(px + 26, py + 35),
                    new PointF(px + 20, py + 35 + flameLen)
                };
                using (var flameBrush = new SolidBrush(Color.FromArgb(255, 200, 50)))
                    g.FillPolygon(flameBrush, flame);

                // Outer glow around player
                using (var glowBrush = new SolidBrush(glow))
                    g.FillEllipse(glowBrush, px - 5, py - 5, PlayerWidth + 10, PlayerHeight + 10);

                // Fuselage (5-point polygon: nose, left wingtip, left wing root, right wing root, right wingtip)
                PointF[] fuselage = {
                    new PointF(px + 20, py + 2),         // nose
                    new PointF(px + 2, py + 16),          // left wingtip
                    new PointF(px + 8, py + 36),          // left wing root
                    new PointF(px + 32, py + 36),         // right wing root
                    new PointF(px + 38, py + 16)          // right wingtip
                };
                using (var bodyBrush = new SolidBrush(primary))
                    g.FillPolygon(bodyBrush, fuselage);

                // Cockpit
                using (var cockpitBrush = new SolidBrush(cockpitColor))
                    g.FillRectangle(cockpitBrush, px + 16, py + 8, 8, 12);

                // Muzzle flash
                if (muzzleFlashTimers[p.PlayerID] > 0)
                {
                    using (var flash = new SolidBrush(Color.FromArgb(200, 255, 255, 200)))
                        g.FillEllipse(flash, px + 16, py - 6, 8, 8);
                    muzzleFlashTimers[p.PlayerID] -= 0.016f;
                }
            }

            // === Enemies ===
            foreach (var enemy in State.Enemies)
            {
                int ew = EnemyWidth(enemy.Type);
                int eh = EnemyHeight(enemy.Type);
                float cx = enemy.X + ew / 2f;
                float cy = enemy.Y + eh / 2f;

                Color enemyColor;
                switch (enemy.Type)
                {
                    case EnemyType.Scout: enemyColor = Color.FromArgb(255, 51, 102); break;
                    case EnemyType.Fighter: enemyColor = Color.FromArgb(204, 68, 255); break;
                    case EnemyType.Tank: enemyColor = Color.FromArgb(136, 0, 170); break;
                    default: enemyColor = Color.FromArgb(255, 51, 102); break;
                }

                switch (enemy.State)
                {
                    case EnemyState.Entering:
                    case EnemyState.Fighting:
                        // Entering glow effect
                        if (enemy.State == EnemyState.Entering)
                        {
                            float pulse = 0.5f + 0.5f * (float)Math.Sin(frameCounter * 0.2f);
                            using (var glowBrush = new SolidBrush(Color.FromArgb((int)(60 * pulse), enemyColor.R, enemyColor.G, enemyColor.B)))
                                g.FillEllipse(glowBrush, cx - ew * 0.6f, cy - eh * 0.6f, ew * 1.2f, eh * 1.2f);
                        }

                        // Draw shape per type
                        using (var brush = new SolidBrush(enemyColor))
                        {
                            switch (enemy.Type)
                            {
                                case EnemyType.Scout:
                                    // Diamond (4-point)
                                    PointF[] diamond = {
                                        new PointF(cx, cy - eh / 2f),
                                        new PointF(cx + ew / 2f, cy),
                                        new PointF(cx, cy + eh / 2f),
                                        new PointF(cx - ew / 2f, cy)
                                    };
                                    g.FillPolygon(brush, diamond);
                                    break;

                                case EnemyType.Fighter:
                                    // Hexagon (6-point)
                                    PointF[] hex = {
                                        new PointF(cx, cy - eh / 2f),
                                        new PointF(cx + ew / 2f, cy - eh / 4f),
                                        new PointF(cx + ew / 2f, cy + eh / 4f),
                                        new PointF(cx, cy + eh / 2f),
                                        new PointF(cx - ew / 2f, cy + eh / 4f),
                                        new PointF(cx - ew / 2f, cy - eh / 4f)
                                    };
                                    g.FillPolygon(brush, hex);
                                    break;

                                case EnemyType.Tank:
                                    // Octagon (8-point)
                                    float ow = ew / 2f, oh = eh / 2f;
                                    PointF[] oct = {
                                        new PointF(cx - ow * 0.4f, cy - oh),
                                        new PointF(cx + ow * 0.4f, cy - oh),
                                        new PointF(cx + ow, cy - oh * 0.4f),
                                        new PointF(cx + ow, cy + oh * 0.4f),
                                        new PointF(cx + ow * 0.4f, cy + oh),
                                        new PointF(cx - ow * 0.4f, cy + oh),
                                        new PointF(cx - ow, cy + oh * 0.4f),
                                        new PointF(cx - ow, cy - oh * 0.4f)
                                    };
                                    g.FillPolygon(brush, oct);
                                    break;
                            }
                        }

                        // HP bar with border
                        if (enemy.MaxHP > 1)
                        {
                            float ratio = (float)enemy.HP / enemy.MaxHP;
                            Color hpColor;
                            if (ratio > 0.6f)
                                hpColor = Color.FromArgb(0, 255, 136);
                            else if (ratio > 0.3f)
                                hpColor = Color.FromArgb(255, 204, 0);
                            else
                                hpColor = Color.FromArgb(255, 51, 102);
                            int barWidth = ew;
                            using (var borderPen = new Pen(Color.FromArgb(255, 255, 255, 255), 1))
                                g.DrawRectangle(borderPen, enemy.X, enemy.Y - 6, barWidth, 4);
                            using (var hpBrush = new SolidBrush(hpColor))
                                g.FillRectangle(hpBrush, enemy.X + 1, enemy.Y - 5, (int)((barWidth - 2) * ratio), 2);
                        }
                        break;

                    case EnemyState.Exploding:
                        // Multi-layer explosion
                        float progress = 1 - (enemy.ExplodeTimer / 0.3f);
                        float baseSize = Math.Max(ew, eh);

                        // Outer glow (red, semi-transparent)
                        float outerR = baseSize * (0.8f + progress * 1.2f);
                        using (var outer = new SolidBrush(Color.FromArgb(100, 255, 0, 0)))
                            g.FillEllipse(outer, cx - outerR / 2, cy - outerR / 2, outerR, outerR);

                        // Mid layer (orange)
                        float midR = baseSize * (0.6f + progress * 0.8f);
                        using (var mid = new SolidBrush(Color.FromArgb(255, 255, 136, 0)))
                            g.FillEllipse(mid, cx - midR / 2, cy - midR / 2, midR, midR);

                        // Core (white)
                        float coreR = baseSize * (0.7f - progress * 0.3f);
                        using (var core = new SolidBrush(Color.FromArgb(255, 255, 255, 255)))
                            g.FillEllipse(core, cx - coreR / 2, cy - coreR / 2, coreR, coreR);

                        // Debris particles: 6 small rectangles flying outward
                        if (progress < 0.9f)
                        {
                            Random debrisRng = new Random(enemy.EnemyID);
                            for (int i = 0; i < 6; i++)
                            {
                                float angle = (float)(debrisRng.NextDouble() * Math.PI * 2);
                                float speed = 30 + (float)debrisRng.NextDouble() * 40;
                                float dx = (float)Math.Cos(angle) * speed * progress;
                                float dy = (float)Math.Sin(angle) * speed * progress;
                                float size = 2 + (float)debrisRng.NextDouble() * 3;
                                Color debrisColor = i < 2
                                    ? Color.FromArgb(255, 255, 200, 50)
                                    : Color.FromArgb(255, 255, 100, 0);
                                using (var debris = new SolidBrush(debrisColor))
                                    g.FillRectangle(debris, cx + dx, cy + dy, size, size);
                            }
                        }
                        break;
                }
            }

            // === Bullets ===
            foreach (var bullet in State.Bullets)
            {
                if (bullet.Owner == BulletOwner.Player)
                {
                    // Laser beam: elongated ellipse + glow
                    using (var glow = new SolidBrush(Color.FromArgb(80, 0, 255, 204)))
                        g.FillEllipse(glow, bullet.X - 5, bullet.Y - 5, 16, 34);
                    using (var core = new SolidBrush(Color.FromArgb(0, 255, 204)))
                        g.FillEllipse(core, bullet.X - 2, bullet.Y - 1, 10, 24);
                }
                else
                {
                    // Energy ball: filled circle + glow
                    using (var glow = new SolidBrush(Color.FromArgb(80, 255, 68, 119)))
                        g.FillEllipse(glow, bullet.X - 7, bullet.Y - 7, 20, 20);
                    using (var core = new SolidBrush(Color.FromArgb(255, 68, 119)))
                        g.FillEllipse(core, bullet.X - 3, bullet.Y - 3, 14, 14);
                }
            }

            // === HUD ===
            // Semi-transparent dark navy panel (60-30-10: 30% secondary)
            using (var hudBg = new SolidBrush(Color.FromArgb(170, 12, 18, 42)))
                g.FillRectangle(hudBg, 0, 0, CurrentGameWidth, 70);
            using (var hudLine = new Pen(Color.FromArgb(180, 0, 212, 255)))
                g.DrawLine(hudLine, 0, 70, CurrentGameWidth, 70);

            int hudY = 8;
            using (var font = FontLoader.CreatePixelFont(12))
            {
                foreach (var p in State.Players)
                {
                    Color pc = p.PlayerID == 0
                        ? Color.FromArgb(0, 255, 136)
                        : Color.FromArgb(0, 212, 255);
                    string label = $"P{p.PlayerID + 1}";

                    // Player icon (small triangle)
                    PointF[] icon = {
                        new PointF(16, hudY + 10),
                        new PointF(6, hudY + 18),
                        new PointF(26, hudY + 18)
                    };
                    using (var iconBrush = new SolidBrush(pc))
                        g.FillPolygon(iconBrush, icon);

                    using (var textBrush = new SolidBrush(pc))
                        g.DrawString(label, font, textBrush, 32, hudY + 2);

                    // Lives as small triangles
                    for (int i = 0; i < p.Lives; i++)
                    {
                        PointF[] lifeIcon = {
                            new PointF(68 + i * 16, hudY + 6),
                            new PointF(62 + i * 16, hudY + 18),
                            new PointF(74 + i * 16, hudY + 18)
                        };
                        using (var lifeBrush = new SolidBrush(pc))
                            g.FillPolygon(lifeBrush, lifeIcon);
                    }

                    using (var scoreBrush = new SolidBrush(Color.FromArgb(0, 212, 255)))
                        g.DrawString($"Score: {p.Score}", font, scoreBrush, 68 + p.Lives * 16 + 8, hudY + 2);
                    hudY += 22;
                }

                // Wave indicator
                string waveText = $"WAVE {State.WaveCount}";
                var waveSz = g.MeasureString(waveText, font);
                using (var waveBg = new SolidBrush(Color.FromArgb(60, 255, 255, 255)))
                    g.FillRectangle(waveBg, CurrentGameWidth - waveSz.Width - 20, 8, waveSz.Width + 12, 22);
                using (var waveBrush = new SolidBrush(Color.FromArgb(0, 212, 255)))
                    g.DrawString(waveText, font, waveBrush, CurrentGameWidth - waveSz.Width - 14, 10);

            }

            // === Messages ===
            if (IsDisconnected)
            {
                using (var font = FontLoader.CreatePixelFont(24))
                {
                    var text = "Connection Lost";
                    var sz = g.MeasureString(text, font);
                    g.DrawString(text, font, Brushes.Red, (CurrentGameWidth - sz.Width) / 2, 100);
                }
                return;
            }

            if (State.IsGameOver)
            {
                using (var font = FontLoader.CreatePixelFont(48))
                {
                    var text = "GAME OVER";
                    var sz = g.MeasureString(text, font);
                    g.DrawString(text, font, Brushes.Red, (CurrentGameWidth - sz.Width) / 2, (CurrentGameHeight - sz.Height) / 2);
                }
                using (var font = FontLoader.CreatePixelFont(24))
                {
                    var scores = "";
                    foreach (var p in State.Players)
                        scores += $"P{p.PlayerID + 1}: {p.Score}  ";
                    var scoresSz = g.MeasureString(scores, font);
                    g.DrawString(scores, font, Brushes.White, (CurrentGameWidth - scoresSz.Width) / 2, CurrentGameHeight / 2 + 40);
                    var escText = "Press ESC to return to menu";
                    var escSz = g.MeasureString(escText, font);
                    g.DrawString(escText, font, Brushes.Gray, (CurrentGameWidth - escSz.Width) / 2, CurrentGameHeight / 2 + 80);
                }
            }
        }
    }
}
