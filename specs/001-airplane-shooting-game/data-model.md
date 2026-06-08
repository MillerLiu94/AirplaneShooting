# Data Model: Airplane Shooting Game

## Entities

### Player

| Field | Type | Description |
|-------|------|-------------|
| PlayerID | int | 0 = Host, 1 = Client |
| X | float | Horizontal position (0~1024) |
| Y | float | Vertical position (0~768) |
| Lives | int | Initial 3, decrement on hit |
| Score | int | Current score, accumulated by killing enemies |
| IsAlive | bool | False when Lives == 0 |

**Constraints**:
- X clamped to [0, 1024 - playerWidth]
- Y clamped to [0, 768 - playerHeight]
- Lives must not go below 0

### Enemy

| Field | Type | Description |
|-------|------|-------------|
| EnemyID | int | Unique identifier per session |
| Type | enum (Scout/Fighter/Tank) | Determines HP, score, size, speed |
| HP | int | Scout=1, Fighter=3, Tank=5 |
| MaxHP | int | Same as initial HP |
| X | float | Horizontal position |
| Y | float | Vertical position |
| Speed | float | Movement speed in px/frame |
| State | enum (Entering/Fighting/Exploding/Dead) | Lifecycle state |
| EnterTimer | float | Countdown for slide-in animation (~0.5s) |
| ExplodeTimer | float | Countdown for explosion animation |

**State Transitions**:
```
Entering → (timer ends) → Fighting
Fighting → (HP == 0) → Exploding
Exploding → (timer ends) → Dead
```

### Bullet

| Field | Type | Description |
|-------|------|-------------|
| BulletID | int | Unique identifier per session |
| Owner | enum (Player/Enemy) | Who fired this bullet |
| OwnerID | int | Which player or enemy fired it |
| X | float | Horizontal position |
| Y | float | Vertical position |
| Speed | float | Bullet speed in px/frame |
| Direction | (float dx, float dy) | Normalized movement vector |

**Constraints**:
- Bullet removed when Y < 0 or Y > 768 or X < 0 or X > 1024

### GameState

| Field | Type | Description |
|-------|------|-------------|
| Players | List\<Player\> | All players (1 for solo, 2 for co-op) |
| Enemies | List\<Enemy\> | All active enemies |
| Bullets | List\<Bullet\> | All active bullets |
| WaveCount | int | Current wave number (cumulative) |
| WaveTimer | float | Time until next wave |
| WaveInterval | float | Current interval between waves |
| SpawnsPerWave | int | Current number of enemies per wave |
| IsGameOver | bool | Any player has 0 lives |
| HostScore | int | Host player's score |
| ClientScore | int | Client player's score (0 in solo) |

## Relationships

```
GameState (1)
  ├── Player (1..2)       — 1 for solo, 2 for co-op
  ├── Enemy (0..N)        — Active enemies on screen
  └── Bullet (0..N)       — Active bullets from both players and enemies
```

## Validation Rules

- Enemy count must not exceed display capacity (no hard limit, but generation throttled)
- Bullet count bounded by fire rate × lifetime
- PlayerID must be unique within a GameState
- EnemyID must be unique within a GameState
- GameState is fully authoritative — generated only by Host, consumed by Client
