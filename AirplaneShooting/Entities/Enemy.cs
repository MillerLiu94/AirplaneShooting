namespace AirplaneShooting.Entities
{
    public enum EnemyType
    {
        Scout = 0,
        Fighter = 1,
        Tank = 2
    }

    public enum EnemyState
    {
        Entering = 0,
        Fighting = 1,
        Exploding = 2,
        Dead = 3
    }

    public class Enemy
    {
        public int EnemyID { get; set; }
        public EnemyType Type { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Speed { get; set; }
        public EnemyState State { get; set; } = EnemyState.Entering;
        public float EnterTimer { get; set; } = 0.5f;
        public float ExplodeTimer { get; set; } = 0.3f;

        public int ScoreValue
        {
            get
            {
                switch (Type)
                {
                    case EnemyType.Scout: return 100;
                    case EnemyType.Fighter: return 250;
                    case EnemyType.Tank: return 500;
                    default: return 100;
                }
            }
        }
    }
}
