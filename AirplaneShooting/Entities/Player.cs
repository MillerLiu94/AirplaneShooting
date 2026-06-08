namespace AirplaneShooting.Entities
{
    public class Player
    {
        public int PlayerID { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public int Lives { get; set; } = 3;
        public int Score { get; set; } = 0;
        public bool IsAlive { get; set; } = true;
    }
}
