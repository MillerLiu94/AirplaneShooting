# Quickstart Validation Guide: Airplane Shooting Game

## Prerequisites

- Windows machine with .NET Framework 4.7.2
- Visual Studio 2019+ or MSBuild toolchain
- Two computers on same LAN (for co-op testing)

## Setup

```powershell
# Build the project
msbuild AirplaneShooting.sln /t:Rebuild /p:Configuration=Debug
```

Or open `AirplaneShooting.sln` in Visual Studio and press **F5**.

## Validation Scenarios

### Scenario 1: Main Menu Display

1. Launch the application
2. **Expected**: Main menu Panel visible with scrolling background, high score display, and two buttons

### Scenario 2: Single Player Mode

1. Click "Single Player" button
2. **Expected**: Game Panel opens, player airplane appears, enemies start spawning in waves
3. Press WASD — airplane moves in corresponding direction
4. Press Space — bullet fires with visual cooldown

### Scenario 3: Enemy Spawning & Scoring

1. Let enemies spawn and fly down
2. Shoot enemies until they explode
3. **Expected**: Score increments by enemy type (100/250/500), explosion animation plays

### Scenario 4: Game Over

1. Allow enemies to hit the player 3 times
2. **Expected**: Game Over screen displays after lives reach 0

### Scenario 5: Room Setup (Host)

1. Click "2 Player" on main menu
2. Select "Host" radio button
3. **Expected**: Local IP and Port field displayed

### Scenario 6: Room Setup (Client)

1. Click "2 Player" on main menu
2. Select "Client" radio button
3. **Expected**: IP address input field displayed for Host address

### Scenario 7: LAN Co-op Connection

1. Computer A: Host mode, note IP, start listening
2. Computer B: Client mode, enter Host IP, click Connect
3. **Expected**: Both computers transition to Game Panel with two airplanes

### Scenario 8: Co-op Gameplay

1. Both players in game
2. Host kills an enemy — both screens show score increase
3. Client moves and shoots — both screens show Client airplane movement
4. Either player hit — both screens show life decrease

### Scenario 9: High Score Persistence

1. Play single player, achieve a score
2. Close and reopen the application
3. **Expected**: Main menu shows the previously achieved high score
