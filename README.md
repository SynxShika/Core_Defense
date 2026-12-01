Core Defense

Final Project – INFR 3110U Game Engine Design & Implementation

Name: Dylan Quan, ID: 100982485, Role: Solo dev

Video: [PASTE VIDEO LINK]  |  Build (Release): [PASTE RELEASE LINK]

1. Game Description

Core Defense is a top-down 2D defense game made in Unity 6. A reactor core sits in the middle of a single arena, and enemies attack it from every direction. The player fights directly with a mouse-aimed weapon and builds automated turrets around the core between waves. This final version builds on Assignment 1 (Singleton, Factory, Command, C++ plugin) and adds Object Pooling, Observer and State, with profiling to prove the performance gains.

2. Interactive Media Scenario

The purpose is to protect a central reactor core while enemies attack from every direction. The player must survive 10 waves. Each wave starts with a 20-second build phase in which the player spends scrap to place Gun and Cannon turrets on a grid around the core and can sell, undo or redo any placement. In the defend phase, Walkers, Runners and Brutes pour in from the arena edges; the player moves, aims and shoots manually while turrets fire automatically at the nearest enemy. Enemies drop scrap, Runners explode on contact and Brutes wreck turrets. Kills and building unlock achievements. All controls can be rebound in the Controls menu. The game is lost if the core's health reaches zero and won when wave 10 is cleared.

Why this scene suits the project: constant gunfire from the player and turrets makes object pooling worthwhile; kills, waves and turret placement are natural events for Observer; the Build, Defend and end phases are natural states; and dozens of enemies moving at once make steering a meaningful job for a native plugin.

<img width="821" height="459" alt="image" src="https://github.com/user-attachments/assets/c8dbe0d0-bb07-46cd-a795-fb1d7f70545d" />
<img width="816" height="458" alt="image" src="https://github.com/user-attachments/assets/ed81fba7-538b-45b0-be9d-287d35d38b50" />
<img width="815" height="459" alt="image" src="https://github.com/user-attachments/assets/f3ddd68a-6f34-4b6d-b780-1f91c0b29f9f" />

Controls

Move - W A S D

Aim - Mouse

Shoot - Left Click (hold)

Dash - Space

Select Gun / Cannon turret - 1 / 2

Place turret / Sell turret - Right Click / X

Cancel selection - Esc

Undo / Redo (build phase) - Z / Y

Start wave early - Enter

Controls menu - Tab

Switch steering backend (C++ / C#) - F2

3. Group Formation

I completed this project solo as my own producer, splitting the work into small milestones with planned dates, tracking each task from to-do to done, and committing to the repository after every milestone. I covered every role: producer, gameplay, systems, plugin and UI programming, QA, and documentation.

Contribution: Dylan Quan (100982485) – 100%.

4. Improvements from Assignment 1

Improvement 1: Scrap moved out of the GameManager Singleton into its own ScrapWallet component.

Why: the Singleton was doing more than it needed to. Now it only controls the game flow.

Improvement 2: GameManager now uses State classes (Build, Defend, End).

Why: each phase has its own behaviour, so phases are easier to change and extend.

Improvement 3: Bullets and cannon shells are pooled instead of created and destroyed.

Why: turrets and the player fire many shots per second, so pooling gives a smoother frame rate in large waves.

Improvement 4: The Factory spawners now create enemies from the object pool instead of Instantiate, and enemies are returned to the pool when they die.

Why: a wave spawns and destroys dozens of enemies, which caused memory allocations. The Factory still decides which enemy to make, and the WaveManager code did not change, so the two patterns work together.

Improvement 5: The C++ steering plugin is now measured against the C# version in the Profiler with a large number of enemies.

Why: this gives proof that the plugin helps, instead of only saying it should. If the DLL is missing, the game still runs on the C# version.

[DRAG AND DROP BEFORE/AFTER SCREENSHOTS HERE]

5. Singleton – GameManager (improved)

[DRAG AND DROP singleton.png HERE]

How: generic Singleton<T> keeps one persistent instance (DontDestroyOnLoad); GameManager now only holds the game flow (state, wave, core, player). Scrap lives in a separate ScrapWallet component that listens to game events.

Why: the game needs exactly one flow controller that many systems reach (HUD, WaveManager, CommandInvoker). Scrap does not need to be global.

Benefit: consistent game flow and restart, lower coupling, and a Singleton used only where one global instance is truly needed.

6. Factory – Enemy spawners

<img width="771" height="757" alt="image" src="https://github.com/user-attachments/assets/7814499e-1261-4fe8-b315-21f476b1cfdf" />

How: WaveManager only calls the abstract SpawnEnemy(); each spawner creates its own enemy type.

Why: new enemy types are added without changing the wave code.

Benefit: waves mix Walkers, Runners and Brutes and are balanced from the Inspector.

7. Command – Undo/redo turret building and key rebinding

<img width="1160" height="533" alt="image" src="https://github.com/user-attachments/assets/7e21273d-0161-4993-ba78-c3db4b240650" />
<img width="720" height="202" alt="image" src="https://github.com/user-attachments/assets/a9ffd00d-d80f-4d9f-961b-4dd2c0f6ff6d" />

How: every key press runs a command object; placing and selling turrets are undoable commands kept in undo/redo stacks.

Why: it separates input from game logic, and each command remembers enough to reverse itself.

Benefit: free undo/redo while planning the turret layout, and every key can be rebound (saved between sessions).

8. Plugin – C++ enemy steering (DLL)

<img width="494" height="958" alt="image" src="https://github.com/user-attachments/assets/25b316d6-240c-4069-8656-d724c4066232" />
<img width="321" height="96" alt="image" src="https://github.com/user-attachments/assets/7fc26fde-68cc-474f-ac81-46db60b4b2a6" />

How: SteeringPlugin.dll (C++, extern "C") computes all enemy velocities in one call per physics step; Unity calls it with [DllImport]. Each enemy seeks the core and is pushed away from enemies that are too close (separation).

Why: comparing every enemy with every other one is heavy math that suits native code; a C# fallback keeps the game running if the DLL is missing.

Benefit: enemies spread out and surround the core instead of clumping, so every side must be defended.

9. Optimization – Object Pool

[DRAG AND DROP pool_flow.png HERE]

How: Pooling.Spawn takes a bullet, cannon shell or enemy from a pool (Unity's ObjectPool) instead of Instantiate; when it hits something, dies or its lifetime ends, Pooling.Despawn disables it and returns it to the pool. Each pool keeps at most 300 spare objects. Reused objects reset themselves (health, timers, velocity).

Why: turrets, the player and the waves create and destroy many objects per second, and Instantiate and Destroy cause memory allocations and garbage collection spikes.

Benefit: smoother frame times in big waves, and new turret or enemy types reuse the same pool.

[DRAG AND DROP HIERARCHY SCREENSHOTS (Bullet(Clone) vs Pools) HERE]

10. Observer – Game events

[DRAG AND DROP observer.png HERE]

How: a static GameEvents hub raises EnemyKilled, WaveCleared and TurretPlaced. AchievementTracker (kills counter and achievement banners) and ScrapWallet (rewards) subscribe; the HUD and CommandInvoker also listen to GameManager events.

Why: enemies, turrets and the wave logic should not know about the UI, achievements or scrap.

Benefit: progress tracking and feedback with no extra coupling; new listeners (sounds, cutscenes) can be added without touching gameplay code.

[DRAG AND DROP ACHIEVEMENT SCREENSHOT HERE]

11. State – Game phases

[DRAG AND DROP state.png HERE]

[DRAG AND DROP state_uml.png HERE]

How: IGameState (Enter, Tick, Exit) is implemented by BuildState, DefendState and EndState. GameManager holds the current state and switches with ChangeState().

Why: each phase's behaviour lives in its own class instead of if-checks in one big manager.

Benefit: predictable Build, Defend and end screens, and new phases can be added as new classes.

12. Performance Profiling

Tool: Unity Profiler. Test: a stress spawner fires bullets continuously with pooling off and on, same settings both times.

Before pooling (pool off):

Instantiate and Destroy calls per frame: [XX]

Memory allocated per frame (GC Alloc): [XX] KB

Frame time: [XX] ms

[DRAG AND DROP PROFILER SCREENSHOT – BEFORE (pool off) HERE]

After pooling (pool on):

Instantiate and Destroy calls per frame: [XX]

Memory allocated per frame (GC Alloc): [XX] KB

Frame time: [XX] ms

[DRAG AND DROP PROFILER SCREENSHOT – AFTER (pool on) HERE]

Findings: [WRITE 2–3 SENTENCES WITH YOUR NUMBERS]

Optional – C++ plugin vs C# steering:

Number of enemies tested: [XX]

C++ frame time: [XX] ms

C# frame time: [XX] ms

[DRAG AND DROP PLUGIN PROFILER SCREENSHOT HERE]

13. How to Run

Download the zip from the latest Release, extract it, and run the .exe (Windows 10+, 64-bit).

14. Bonus

[STATE YOUR CHOSEN BONUS, WHY, AND ITS IMPACT ON THE GAME]

15. Contribution Statement

Dylan Quan (100982485) – 100%. I declare that I am the sole member of this project and responsible for all submitted work.

16. Credits

- Unity 6, UnityEngine.Pool and TextMeshPro – Unity Technologies
- INFR 3110U Lectures 03, 06 and 09 (Singleton, Factory, Command, native plugins, Observer, State, Object Pooling, Profiler)
- https://refactoring.guru/design-patterns and https://gameprogrammingpatterns.com/
- AI assistance: [DESCRIBE HOW YOU USED AI, PER COURSE POLICY]
- All art made from Unity's built-in shapes; no third-party assets.
