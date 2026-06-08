using System.Collections.Generic;

namespace AirplaneShooting.Entities
{
    public class GameState
    {
        public List<Player> Players { get; set; } = new List<Player>();
        public List<Enemy> Enemies { get; set; } = new List<Enemy>();
        public List<Bullet> Bullets { get; set; } = new List<Bullet>();
        public int WaveCount { get; set; } = 0;
        public float WaveTimer { get; set; } = 3.0f;
        public float WaveInterval { get; set; } = 3.0f;
        public int SpawnsPerWave { get; set; } = 3;
        public bool IsGameOver { get; set; } = false;
        public int HostScore { get; set; } = 0;
        public int ClientScore { get; set; } = 0;
    }
}
