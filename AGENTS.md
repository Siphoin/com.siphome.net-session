# AGENTS.md — `com.siphome.net-session`

## Purpose
`com.siphome.net-session` is a genre-agnostic Unity 6 UPM networking wrapper over **Unity Netcode for GameObjects (NGO)** and **Unity Transport (UTP)**. It provides multi-room isolation inside a single process (Host or Dedicated Server), room lifecycle state machines with loading barriers, per-room/per-player custom data, per-room isolated object scopes, and a zero-GC binary message bus.

## Assembly Architecture & Hard Boundaries
- `Runtime/Core` (`Siphome.NetSession.Core`, `noEngineReferences: true`):
  - **Pure C# 9.0 only.** Never reference `UnityEngine`, `Unity.Netcode`, `MonoBehaviour`, or `ScriptableObject`.
  - **No static mutable state or singletons.** Everything (`RoomManager`, `NetworkMessageBus`, `MessageRegistry`) is instance-based.
- `Runtime/NgoAdapter` (`Siphome.NetSession.NgoAdapter`):
  - Bridges `Core` interfaces onto `NetworkManager`, `CustomMessagingManager`, `FastBufferWriter`/`FastBufferReader`, and `UnityTransport`.
  - **Never** rely on `NetworkManager.Singleton` or `NetworkManager.SceneManager` (`EnableSceneManagement` must remain `false` so independent rooms do not force global scene swaps).
  - **Never** use `NetworkObject` / `NetworkBehaviour` / `NetworkTransform` for gameplay entities; all gameplay state flows through `INetworkMessageBus`.
- `Demo` (`Siphome.NetSession.Demo`):
  - Minimal Multiplayer Play Mode and headless `.exe` sandbox.
- `Tests/Runtime` (`Siphome.NetSession.Tests`):
  - Pure C# NUnit unit tests for `Core` (must run without scenes or NGO).
- `Tests/Runtime/Ngo` (`Siphome.NetSession.NgoTests`):
  - PlayMode integration tests over real `NetworkManager` + `UnityTransport` instances.

## Coding Standards & Critical Invariants
1. **Language & Style:** Unity 6, C# 9.0 (`allowUnsafeCode: false`, block-scoped namespaces). Use `_camelCase` for private/protected fields, `PascalCase` for public members/types, `I` prefix for interfaces.
2. **XML Documentation:** Every public/protected type, field, property, method, and enum must have concise English XML `<summary>` (`<param>` / `<returns>` where applicable). Keep `//` comments strictly for non-obvious invariants or Unity/NGO edge cases.
3. **Zero-GC Hot Path:**
   - Binary messages (`INetworkMessage`) should be `struct`s implementing `Serialize(IPacketWriter)` and `Deserialize(IPacketReader)`.
   - `NgoPacketTransport` uses `SendUnnamedMessage` + reusable `FastBufferWriter(Allocator.Persistent)` instead of `SendNamedMessage` (which allocates on UTF-8 hashing).
   - Avoid LINQ, `foreach` over non-struct enumerators, closures, and allocations in `Tick`, `Update`, or packet send/receive paths.
4. **NGO `ClientId == 0` Edge Case:** `PlayerId` offsets raw client IDs by `+1` internally so `default(PlayerId)` is `Invalid` while NGO Host `ServerClientId` (`0`) remains a valid `PlayerId`. Never treat `0` as invalid.
5. **NGO Host Loopback Edge Case:** `NgoPacketTransport` prefixes packets with a 1-byte direction (`ClientToServer` / `ServerToClient`) so Host (`IsServer && IsClient`) never misroutes local loopback packets between server and client handlers.
6. **Unity Lifecycle & `UnityEngine.Object` Null Checks:**
   - Never use `?.` or `??` on `NetworkManager`, `MonoBehaviour`, or `GameObject` references; use explicit `!= null` / `== null`.
   - When hosting NGO in MonoBehaviours, shut down `INetworkSession` in `OnApplicationQuit()` as well as `OnDestroy()` so `NetworkManager.Shutdown()` executes before `UnityTransport.OnDestroy()` disposes its `NativeList` driver.
   - Always unsubscribe event handlers **before** disposing/nulling `RoomProtocolController` and `INetworkSession`.
7. **Headless Server Builds:** Use `ServerLaunchConfig.Parse(...)` (`-dedicatedServer`, `-port`, `-bind`, `-tickRate`, `-autoRooms`, `-roomName`, `-maxPlayers`) and cap `Application.targetFrameRate` when auto-starting in standalone/headless mode. Do not auto-start solely on `Application.isBatchMode` inside the Unity Editor, or CI `-batchmode` test runs will bind sockets unexpectedly.

## Verification Checklist
After any change:
1. Run `Siphome.NetSession.Tests` in Unity Test Runner (all Core unit tests must pass).
2. Run `Siphome.NetSession.NgoTests` in Unity Test Runner PlayMode (all NGO multi-room / barrier / lifecycle integration tests must pass with zero warnings or `ObjectDisposedException`s).
3. If public API XML docs in `Runtime/` changed, run `generate_api_docs.py` if documentation regeneration is desired.