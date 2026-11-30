# Project Overview
- **Game Title:** Eco Warrior.
- **High-Level Concept:** A single-player educational forest-cleanup game. Explore with a third-person chibi character, collect litter into a five-item bag, sort it at colored stations, and earn a result with responsible-consumption educational feedback.
- **Players:** Single player; no networking integration.
- **Inspiration / Reference Games:** No specific reference game supplied. Preserve existing Eco Warrior presentation and supplied sorting-screen artwork.
- **Tone / Art Direction:** Existing low-poly forest, Mini Chibi character, Indonesian text and illustrated wooden-board uGUI. Reuse assets; no generated models, textures or animation services.
- **Target Platform:** Standalone Windows 64-bit.
- **Screen Orientation / Resolution:** Landscape; existing Canvas reference 1920x1080. Test 1280x720, 1920x1080 and 1024x768 without clipping important controls.
- **Render Pipeline:** URP 17.3.0, existing PC_RPAsset; Unity 6000.3.27f1.

## Approved design choices from consultation
1. Preserve the current visual project and local scene edits while integrating latest main and bagian-kevin in a separate local integration branch.
2. Preserve Kevin's rules: 15 trash items, capacity 5, 300-second mission, +10 correct sorting, -5 incorrect sorting with score clamped to zero, win threshold 100. Keep completionBonus at its existing zero default.
3. Adapt Kevin's player scripts to third-person movement/camera using the existing chibi character and compatible input backend.

## Read-only findings and version provenance
- Local HEAD: visual @ ea4f4490578ede94e6a22551b230bd6cb1827187.
- Local cached main: 2fb1455d8c448a35f591d03bc8f3ba5489f02313; cached Kevin: 91562251f969b7aa8c0ab74229a8bf87fe06b144.
- Verified upstream heads via read-only `git ls-remote`: main @ 60c79b2fb60050cf3d17194842735ea37ef12dfb; bagian-kevin @ ab35b907b7dd06f0b5a7c13e4fda3b0db50076b7. Cached refs are stale; fetch only during approved implementation. If heads change materially, reassess before proceeding.
- Git reports one tracked local modification: Assets/Environment/Scenes/Level01.unity (202 insertions, 265 deletions at inspection). The Editor scene is saved and not dirty. Protect this work; never assume the previous attempted trash distribution succeeded.
- No prior Assets/Plans directory or approved plan file was found. This is the initial plan for this integration.
- Latest main has the eight presentation scripts; Kevin supplies Interaction/, Player/, Managers/ and SceneController.cs. Kevin's prototype scene is Assets/Scenes/Level01.unity, while the visual scene is Assets/Environment/Scenes/Level01.unity.
- Loaded visual Level01: Character has valid human Avatar, 28-bone skinned meshes, but no Animator Controller assigned. Compatible embedded Idle 01, Walk 01 and Run 01 clips exist and already loop; animation events are absent.
- There are no physics colliders, CharacterController, PlayerInput or gameplay-mechanics components in current Level01. TrashCans has no children/renderers; no TrashBag instances currently exist. Existing source trash FBX remains available.
- HUD currently shows 15 collected / 15 sorted / 100 coins, but tutorial still says 10 / 10 / 35 and timer shows 03:00. Sorting panel exists with three category Buttons, five inventory slots, Back and inactive feedback Images; it is currently inactive.
- SettingsManager.volumeSlider and fullscreenToggle are null in Level01; Console confirms NullReferenceException in SettingsManager.Start at line 16. Failure-screen buttons incorrectly target TutorialManager methods.
- Input activeInputHandler=1: New Input System. Existing InputSystem_Actions has Move, Look, Sprint and Interact (E / gamepad north, Hold). UI currently uses package DefaultInputActions through InputSystemUIInputModule.
- Build settings contain missing Environment/Scenes/Result.unity and UpgradeGear.unity entries. Preserve the integrated in-scene results workflow rather than adding duplicate result scenes.

# Game Mechanics
## Core Gameplay Loop
Main menu -> tutorial -> Start Mission -> explore -> hold Interact near trash -> store up to five items -> approach a sorting station -> choose inventory slot and category -> receive visual feedback and scoring -> repeat until all 15 items are processed or timer expires -> show win/loss plus education -> retry or return to menu.

Maintain Kevin's existing end-condition semantics: mission ends on all 15 sorted or timeout, then final score >=100 determines win. Do not silently require all 15 on timeout or change scoring. Display collection progress, total processed/sorted progress and score distinctly; incorrect sorting still consumes the item as Kevin's code currently does. Explain these rules in tutorial text.

The correct category is not revealed before selection. Item names/icons and informative outcome feedback support player learning and competence; immediate, predictable feedback makes the educational loop understandable rather than arbitrary.

## Controls and Input Methods
- Reuse InputSystem_Actions with PlayerInput/InputActions and event-driven callbacks. WASD/arrows or left stick move, Shift/stick press sprint, mouse delta/right stick orbit camera, hold E/gamepad north interacts.
- Preserve Kevin's 0.8-second hold threshold and synchronize the ring to the same timer/action; do not run the existing independent two-second loading coroutine in parallel.
- Add a configurable Pause action bound to Escape/appropriate gamepad menu control if no existing suitable action is found after upstream reconciliation. Keep UI Cancel handling separate.
- Mouse delta is not multiplied by deltaTime a second time; stick look is time-scaled. Both use appropriate sensitivity settings.
- Third-person movement is camera-relative and turns the model toward travel; camera follows a target above the fitted capsule, clamps pitch and resolves terrain/obstacle collision. Keep the model visible, keep a single gameplay camera and AudioListener.
- Central mission/UI gating disables locomotion, look and interaction during tutorial, pause, sorting and results. The mission clock continues during sorting, but not tutorial/pause/results. Sorting-feedback timers use unscaled time where needed.

# UI
## Reuse, do not rebuild
Preserve Canvas, sprites, TMP fonts, wooden sorting board, existing layouts and scene GUIDs. Only adjust elements required to fit actual data or fix existing wiring. No duplicate Canvas/EventSystem, prototype HUD or second inventory.

```text
GameplayHUD
  Top: [Pause] [Mission 0/15, 0/15, 0/100] [05:00] [Score]
  Bottom/side: [Bag 0/5] [Compass]
  Near interaction: [Hold E - item/station] [progress ring]

TrashSortingPanel
  [Wooden board: PILIH JENIS SAMPAH]               [Back]
  [Organic / green] [Anorganic / yellow] [Hazardous / red]
  [Slot 1] [Slot 2] [Slot 3] [Slot 4] [Slot 5]
  Active slot highlight; correct/incorrect feedback over chosen category.

Results
  Existing MissionAccomplished / MissionFailed
  Numeric score, remaining time where present, educational summary
  [Retry where present] [Main Menu]
```

## Inspector wiring contract
- InteractionController: current character/player, interact action, interaction layer mask/range, InteractionPrompt root + InteractionText, existing CircularLoading presenter and its LoadingRing, five ItemIcon Images; capacity 5. Extend it with collection/inventory notifications, not a second bag.
- Shared BinChoicePanelController (minimal presenter): TrashSortingPanel, 3 category Buttons, BackButton, 5 slot Buttons/Images, checked/unchecked slot sprites, ItemIcon Images, per-category CorrectFeedback/IncorrectFeedback. Optional selected-item label must not disclose the hidden category.
- Every TrashBinInteractable: reference the one shared sorting presenter; per-station trigger/collider. Presenter tracks the active station. Do not attach independent inventory/controllers to each bin.
- Every TrashInteractable: unique item identity if needed for idempotence, name, explicit category and matching existing sprite. Add collider on the proper interactable root; do not destroy an entire source-model/group accidentally.
- GameManager: existing result panels, existing numeric score labels, all three mission-progress labels, mission-start/pause/sorting coordination and terminal-state ownership.
- ScoreManager: GameplayHUD/Score/Text (TMP); output numeric score to fit existing artwork rather than the prototype 'Skor:' prefix.
- TimerManager: GameplayHUD/Timer/TimerCount; show MM:SS without prototype 'Waktu:' prefix; initialize 05:00 before mission begins.
- EducationManager: existing result FunFact TMP fields; optional HUD fact only if it fits without crowding existing layout. Avoid new educational UI solely to fill an optional field.
- TutorialManager: keep assigned pages/HUD, move its component host outside inactive tutorial ancestry or otherwise make startup reliable; StartMission delegates actual mission start/reset to GameManager.
- PauseManager: keep existing pause/settings references and Button methods, but delegate gameplay/cursor/input gate ownership to GameManager rather than competing globals.
- SettingsManager: assign actual scene VolumeSlider and FullscreenToggle in each main/game scene; make lifecycle subscriptions safe and idempotent. CustomToggleVisual keeps its existing Toggle/Image/sprites and cleans up subscriptions if modified.
- PlayerMovement: fitted CharacterController, camera transform, model Animator; PlayerCamera: follow target, collision mask, sensitivities, pitch/distance; PlayerInput: compatible existing action asset.

# Key Asset & Context
## Preserve
- Assets/Environment/Scenes/Level01.unity and MainMenu.unity plus existing .meta GUIDs.
- Assets/UI/TrashSorting and TrashSprites artwork, HUD, tutorial, result sprites/fonts.
- Existing character FBX at Assets/Environment/Mini Chibi Free Demo/Models/mini chibi kid animations.fbx; valid Avatar and embedded humanoid clips. Do not regenerate or rerig it.
- Existing trash source Assets/Environment/Models/trash-and-garbage-low-poly/source/poubelle sktech.fbx (Poubelle, Deco_Box00/001, Cannette submeshes and accessories).
- Existing render pipeline and package stack; both branches use the same Editor and core Input System/URP versions.

## Import from Kevin with source .meta identity, then adapt narrowly
- Assets/Scripts/Interaction/IInteractable.cs, InteractionController.cs, TrashInteractable.cs, TrashBinInteractable.cs, MissionBoardInteractable.cs.
- Assets/Scripts/Player/PlayerMovement.cs, PlayerCamera.cs.
- Assets/Scripts/Managers/GameManager.cs, ScoreManager.cs, TimerManager.cs, EducationManager.cs.
- SceneController.cs only if an actual surviving scene callback needs it; otherwise keep existing MenuNavigation/PauseManager navigation without duplicate routing.

## Modify/create as integration requires
- Existing Assets/Scripts/TutorialManager.cs, PauseManager.cs, SettingsManager.cs, CircularLoading.cs; CustomToggleVisual only lifecycle fixes if needed. ExitGame/MenuNavigation scene wiring rather than needless replacement.
- New Assets/Scripts/Interaction/BinChoicePanelController.cs: extract/refactor Kevin's selection UI responsibility into one shared presenter while retaining TrashBinInteractable and IInteractable. This is separation of existing functionality, not another sorting mechanic.
- Extend Kevin GameManager as sole gameplay state authority and InteractionController as sole inventory authority. A separate MissionManager is unnecessary.
- Assets/Environment/Prefabs/Gameplay/Player.prefab, TrashSortingStation.prefab, TrashCollectible.prefab and/or a small set of source-mesh variants; create only needed reusable assets.
- Assets/Environment/Animations/EcoWarriorPlayer.controller: project-owned controller with Speed locomotion using existing humanMotion clips; preserve source asset/controller.
- Project-owned green/yellow/red materials under Assets/Environment/Materials if absent; do not recolor embedded shared FBX materials globally.
- Assets/InputSystem_Actions.inputactions only relevant binding/hold-duration/Pause fixes; preserve GUID.
- ProjectSettings/EditorBuildSettings.asset: valid main menu and integrated level only for this release slice; do not delete prototype scenes automatically.
- Assets/Tests/EditMode and Assets/Tests/PlayMode plus minimal test asmdefs only if test infrastructure requires them; runtime compilation must remain independent of editor tests.
- Assets/Plans/eco-warrior-integration-report.md (implementation outcome, provenance, conflicts, changed files, inspector wiring, tests and deferred work).

## Known defects to correct while connecting systems
- Kevin's legacy Input.GetAxis/GetKey calls are incompatible with active input backend; migrate project scripts, not package source.
- Hold progress currently carries across changing nearest targets; reset on target change, release, cancellation, UI transitions, range/visibility loss, destroyed/collected targets and terminal states.
- Kevin calls RegisterSortedTrash before removing the final bag item, and CloseChoicePanel then locks the cursor unconditionally. Make each sort a single guarded transaction and ensure results own cursor/input after terminal state; prevent repeated category clicks applying duplicate rewards.
- Multiple station scripts must not each hide/shared-panel initialize or register repeated UI listeners. One presenter owns UI initialization and active station routing.
- Timer currently auto-starts, and TutorialManager only toggles UI. Add explicit mission start, initial timer UI refresh and reliable tutorial bootstrap.
- ScoreManager/GameManager prototype messages do not fit numeric score placeholders. Keep numeric and summary fields separate.
- EducationManager's 'minimum 10 correct' loss message is misleading under penalties; describe actual score >=100, actual accuracy and processed counts. Preserve SDG12 theme; qualify unsupported numerical claims rather than presenting uncited exact statistics as fact.
- Existing scene scale is far larger than Kevin's prototype: Character root scale is approximately55.79 and forest spans thousands of world units. Derive controller/camera/speed/interaction distances from actual model/world bounds; do not apply 2.5-unit interaction range or 5-unit movement blindly and do not rescale the whole environment destructively.

# Implementation Steps
1. **Protect work and reconcile Git provenance.** Dependency: approval of this plan. Recheck Git status and scene dirty state; save only intended scene work. Record current HEAD and create a verified recoverable local snapshot of tracked AND untracked project edits before any branch changes. Fetch latest main and Kevin, verify recorded hashes or review material changes. Create a local integration branch. Use explicit local safety/checkpoint and merge commits if required to preserve current work and branch ancestry; never stage credentials, Library/Temp or unrelated files. No force reset, git clean, automatic remote push or replacing main. Stop for user input if previously unknown conflicting local work appears.
2. **Reconcile both branches without losing the visual scene.** Dependency: Step1. Three-way merge latest main and Kevin with manual resolution of delete/modify and scene relocation conflicts. Retain current visual Level01/MainMenu hierarchy and local changes; port mechanics/configuration from Assets/Scenes/Level01 deliberately, not by replacing the visual scene with prototype YAML. Retain imported script .meta GUIDs and audit duplicate GUIDs. Preserve current packages/URP/input settings; resolve manifests and lockfile normally without dropping unrelated installed packages or bypassing compatibility guards. Compile before scene setup. Keep nonshipping prototype scenes out of build rather than deleting them automatically.
3. **Integrate state, scoring, timing and educational managers.** Dependency: Step2. Adapt Kevin Managers files for explicit mission start, single authority, idempotent terminal transition, timer pause policy, numeric UI and reset semantics. Keep existing GameState terminal values and derive UI/input gating without contradictory checks that disable scoring while sorting. Reuse the current GameManager scene object and add exactly one of each manager. Fix TutorialManager bootstrap/StartMission and PauseManager delegation. Implement collection and score/progress notifications without a second mission/inventory system. Verify tutorial timer remains300 until Start.
4. **Validate and wire the existing character before gameplay controls.** Dependency: Steps2-3. Reuse valid human Avatar; verify embedded Idle01/Walk01/Run01 clips and controller first. Build project-owned Speed controller and fitted capsule/player prefab around the existing Character visual, preserving appearance and scene position. Add/adapt Kevin PlayerMovement and PlayerCamera afterward for event-driven input and third-person orbit/follow, ground handling and collision. Keep capsule root scale stable and visual scale isolated where needed. Tune all distances/speeds to the actual map; preserve a single camera/listener. Verify grounded idle/walk/run/sprint and all modal gates. No generated animation or rigging.
5. **Restore world interactables using existing assets.** Dependency: Step4. Reinspect upstream/current layout. Reuse existing TrashCans parent and any recovered station/bag objects; if empty as inspected, reconstruct three stations from source Poubelle/accessories, each with Organic green, Anorganic yellow and B3 red bins. Create exactly15 collectible items using available trash models/bag mesh and distinct category/name/sprite assignments, with representative items across all three categories. Preserve valid upstream placements where possible; otherwise place on reachable ground near sensible exploration routes with no water/tree/rock overlaps. Add static ground MeshColliders only on required walkable/path meshes and selective obstacle colliders, rather than colliders on every flower/grass renderer. Add safe boundary/fall recovery if needed. Each collectible has one interaction component; each station delegates to one shared UI presenter. Verify object counts/ground contact/clearance with visual captures.
6. **Connect collection/inventory/hold UI.** Dependency: Steps3-5. Migrate InteractionController to input events and existing Interact hold action, reset target-specific hold and ensure exactly-once collection, capacity enforcement and safe world-object removal. Extend CircularLoading as a progress presenter driven by the interaction authority (keep public start/cancel APIs if still used); stop independent progress coroutine competition. Assign InteractionPrompt root/text, all styled bag-capacity TMP layers and five inventory ItemIcons; blank placeholder previews until actual items are collected. Use existing Interactable layer for filtered overlap queries; enforce proximity and line of sight as appropriate. Verify sixth-item rejection and interruption behavior.
7. **Connect shared sorting panel and result feedback.** Dependency: Step6. Refactor UI selection into BinChoicePanelController, delegate from station scripts, wire slots, category buttons and Back. Explicit category mapping is Organic=Organik(0), yellow=Anorganik(2), red=BahanBerbahaya(1); do not assume visual order equals enum order. Assign slot selection sprites and category feedback Images; prevent feedback images intercepting clicks. Consume item once, apply score/progress once, show brief correct/incorrect feedback and select next valid item. Last-item processing/timeout closes sorting and opens the correct result panel with usable cursor. Back closes sorting without sorting/removing an item. Timer continues in sorting. Correct failure MainMenu/Retry callbacks; bind education to result FunFact and remaining-time/score placeholders.
8. **Finish presentation/configuration integration.** Dependency: Steps3-7. Wire actual SettingsManager references in both game scenes and lifecycle cleanup; repair main-menu Exit target; unify tutorial/HUD controls,15/15/100 objectives and05:00. Initialize tutorial visible, sorting/results/pause hidden, gameplay input disabled until Start. Reuse compass needle with actual player yaw if currently static, without another navigation system. Adjust only UI text/layout required for readable results/instructions. Remove nonexistent build entries; retain valid main menu and integrated level. Revalidate every required reference and persistent callback. Leave unrelated content intact.
9. **Tests, visual checks and Windows smoke build.** Dependency: Steps1-8. Perform tests below, inspect gameplay and sorting/result captures, and fix integration defects incrementally. Run a StandaloneWindows64 development smoke build to a project-safe Builds directory after checking available support; if Windows module is unavailable, report blocker rather than claim a build. Report final branch/conflict decisions, changed files, restored objects, inspector assignments and actual test results. Do not automatically push or update remote main. Final game commits/publishing beyond required local merge/checkpoint history remain user-reviewed.

For every source/scene/prefab/material changed during execution, perform dependency/dependent impact inspection first, verify current file contents and preserve its GUID. After each step report modifications and verification; do not claim completion from code edits alone.

# Verification & Testing
## Repository/data integrity
- Snapshot restores original local visual work; current scene and .meta remain preserved; no credentials/unrelated files staged.
- Latest upstream hashes documented; no duplicate script classes/GUIDs and no accidental source asset/package edits.
- Only one canonical player, inventory controller, shared sorting presenter, each manager, gameplay camera, AudioListener and EventSystem.
- Exactly3 sorting stations with3 colored bins each and15 collectibles; no missing MonoBehaviours or required serialized references.

## EditMode/unit checks
- Category mapping0/2/1 matches green/yellow/red; representative sprites/names/categories match.
- Correct +10, incorrect -5 and zero clamp; no bonus by default; threshold100. Score updates format numeric text.
- Collected progress and sorted progress are separate cumulative counts; bag occupancy is not collected progress.
- Invalid slot/category indices do nothing; collection/sorting transaction is idempotent; full bag rejects sixth item without deleting it.
- Result-summary wording uses actual score/accuracy and no hardcoded misleading ten-correct claim.
- Hold duration is synchronized and no duplicate completion clock exists.

## PlayMode/runtime checks
- MainMenu -> Level01; tutorial visible, cursor free, player/input/timer gated. Start begins at05:00 with score0, bag0/5 and all progress reset.
- WASD/stick movement, mouse/stick orbit and sprint; grounded capsule, valid animation transitions, camera stays outside trees/terrain and no doubled mouse delta scaling.
- Partial hold + release, swap target, walk away, pause, open UI, target destroyed or timeout: no unintended collection; ring resets. Complete hold collects exactlyone target and updates inventory/mission/UI.
- Collect5; sixth remains in world and shows bag-full feedback. Empty bag cannot open station UI.
- Any of the3 stations opens the same screen; callbacks route to active station; no multiply-registered listeners or stale selected slot.
- Sort correct/incorrect items: exactlyone removal, score/statistics update, matching feedback, dynamic slot highlight/icons and no category leaks before answer.
- Back leaves bag unchanged and restores movement. Sorting timer continues. Pause/settings stop timer and input and resume restores the proper mode; Escape is routed once.
- Sort final item and timeout during sorting/feedback: exactlyone result screen, no cursor relock or post-terminal score mutation; no pause panel over results.
- Test all15 correct (150 points, win); all wrong (zero, loss); threshold boundary; timeout below100 loss and timeout>=100 win per Kevin semantics.
- Retry and MainMenu work from failure/success/pause; repeat runs show no stale singleton state, listeners, counts, score, timer or UI.
- Settings adjust audio/fullscreen without NullReferenceException; Exit works in player (not expected to terminate Editor).

## Visual/build acceptance
- Capture third-person exploration, interaction prompt/ring, full/empty inventory, sorting selection/correct/incorrect feedback and win/loss.
- Preserve existing art direction; no floating/sinking objects, unreachable pickups, camera occlusion or unreadable/clipped important UI at tested resolutions.
- Console has no new gameplay errors; distinguish existing external Editor/VS port warning from runtime integration defects.
- Windows development build contains only valid shipping scenes, launches from MainMenu and supports one complete collect/sort/result/retry loop.
- Report tests actually run and any blocked/manual checks. No online services, new levels, upgrade economy, ads, package-source edits or AI asset generation in this scope.
