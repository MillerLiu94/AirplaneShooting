# UDP Protocol Contract: Airplane Shooting Game

## Overview

Binary protocol over UDP. Each message starts with a 1-byte message type header.

## Message Types

| Code | Name | Direction | Description |
|------|------|-----------|-------------|
| 0x01 | JOIN_REQ | Client → Host | Request to join game |
| 0x02 | JOIN_ACCEPT | Host → Client | Accept join, assign PlayerID |
| 0x03 | GAME_STATE | Host → Client | World state snapshot (60 FPS) |
| 0x04 | INPUT | Client → Host | Local player keyboard input |

## Message Formats

### 0x01 JOIN_REQ

```
Offset  Size  Field
0       1     MessageType = 0x01
```

**No payload.** Just announces the Client's presence to the Host.

### 0x02 JOIN_ACCEPT

```
Offset  Size  Field
0       1     MessageType = 0x02
1       1     PlayerID (0=Host, 1=Client)
2       4     InitialScore (int32)
6       1     InitialLives
```

### 0x03 GAME_STATE

```
Offset  Size  Field
0       1     MessageType = 0x03
1       1     PlayerCount (1 or 2)
2       4     HostScore (int32)
6       4     ClientScore (int32)
10      1     HostLives
11      1     ClientLives
12      1     HostAlive (bool)
13      1     ClientAlive (bool)
14      8     HostX (double)
22      8     HostY (double)
30      8     ClientX (double)
38      8     ClientY (double)
46      1     IsGameOver (bool)
47      2     EnemyCount (uint16)

--- For each Enemy (repeating) ---
49      4     EnemyID (int32)
53      1     EnemyType (0=Scout, 1=Fighter, 2=Tank)
54      1     HP
55      8     X (double)
63      8     Y (double)
71      1     State (0=Entering, 1=Fighting, 2=Exploding)

--- After enemies ---
72      2     BulletCount (uint16)
74      4     BulletID (int32) — repeated
78      8     BulletX (double) — repeated
86      8     BulletY (double) — repeated
```

**Note**: Total packet size varies based on entity counts. Typical packet under 500 bytes.

### 0x04 INPUT

```
Offset  Size  Field
0       1     MessageType = 0x04
1       1     PlayerID
2       1     KeyFlags (bitmask)
               Bit 0 = W (up)
               Bit 1 = A (left)
               Bit 2 = S (down)
               Bit 3 = D (right)
               Bit 4 = Space (shoot)
```

## Timing

- Host sends GAME_STATE every Timer tick (~16ms, 60 FPS)
- Client sends INPUT every Timer tick (~16ms)
- JOIN_REQ/ACCEPT only sent during connection handshake

## Error Handling

- Messages with unknown MessageType are silently dropped
- Malformed packets (wrong size) are silently dropped
- Client timeout: no GAME_STATE received for 2 seconds → connection lost
- Host timeout: no INPUT received for 2 seconds → mark Client disconnected
