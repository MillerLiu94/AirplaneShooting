namespace AirplaneShooting.Entities
{
    public enum BulletOwner
    {
        Player = 0,
        Enemy = 1
    }

    public class Bullet
    {
        public int BulletID { get; set; }
        public BulletOwner Owner { get; set; }
        public int OwnerID { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Speed { get; set; }
        public float DirX { get; set; }
        public float DirY { get; set; }
    }
}
