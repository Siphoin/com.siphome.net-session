# API Reference — `com.siphome.net-session`

_Auto-generated from XML documentation comments in `Runtime/`._
## Siphome.NetSession.Core.Data — `Runtime/Core/Data/CustomDataContainer.cs`

### `public sealed class CustomDataContainer : ICustomDataContainer`

Default `ICustomDataContainer` implementation that avoids struct boxing on repeated reads and writes.

#### `public CustomDataContainer(int initialCapacity = 4)` _(Constructor)_

Initializes a new `CustomDataContainer`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `initialCapacity` | `int` | Optional initial dictionary capacity. |

#### `public void Set<T>(T value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryGet<T>(out T value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public T GetOrCreate<T>(Func<T> factory)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool Contains<T>()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool Remove<T>()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Clear()` _(Method)_

_(Inherits interface/base documentation)_

---

## Siphome.NetSession.Core.Data — `Runtime/Core/Data/ICustomDataContainer.cs`

### `public interface ICustomDataContainer`

Type-keyed container allowing rooms and players to attach arbitrary game-specific state.

#### `void Set<T>(T value)` _(Method)_

Stores or overwrites custom data associated with type `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `T` | Value to store. |

#### `bool TryGet<T>(out T value)` _(Method)_

Attempts to retrieve custom data associated with type `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `out T` | Outputs the stored value if found; otherwise default. |

- **Returns:** True if data of type `T` is present.

#### `T GetOrCreate<T>(Func<T> factory)` _(Method)_

Retrieves custom data of type `T`, creating and storing it via `factory` if absent.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `factory` | `Func<T>` | Factory invoked only when the key is missing. |

- **Returns:** Existing or newly created value.

#### `bool Contains<T>()` _(Method)_

Checks whether custom data of type `T` is stored.

- **Returns:** True if present; otherwise false.

#### `bool Remove<T>()` _(Method)_

Removes custom data associated with type `T`.

- **Returns:** True if an entry existed and was removed.

#### `void Clear()` _(Method)_

Removes all stored custom data entries.

---

## Siphome.NetSession.Core — `Runtime/Core/Identifiers/PlayerId.cs`

### `public readonly struct PlayerId : IEquatable<PlayerId>`

Immutable identifier representing a connected player or transport client.

#### `public static readonly PlayerId Invalid` _(Field)_

Sentinel value representing an unassigned or invalid player identifier.

#### `public bool IsValid { get; }` _(Property)_

Gets a value indicating whether this identifier refers to a valid player.

#### `public ulong Value` _(Field)_

Gets the underlying raw transport client identifier.

#### `public static PlayerId FromClientId(ulong clientId)` _(Method)_

Creates a `PlayerId` from a raw transport client identifier.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `clientId` | `ulong` | Raw client identifier (e.g. NGO ClientId, including 0 for Host). |

- **Returns:** Valid `PlayerId` wrapping `clientId`.

#### `public bool TryGetValue(out ulong clientId)` _(Method)_

Attempts to retrieve the raw client identifier without throwing if invalid.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `clientId` | `out ulong` | Outputs the raw client identifier when valid. |

- **Returns:** True if valid; otherwise false.

#### `public bool Equals(PlayerId other)` _(Method)_

Determines whether this identifier equals another `PlayerId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `other` | `PlayerId` | Identifier to compare against. |

- **Returns:** True if both identifiers are equal.

#### `public override bool Equals(object obj)` _(Method)_

Determines whether this identifier equals an arbitrary object.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `obj` | `object` | Object to compare against. |

- **Returns:** True if `obj` is an equal `PlayerId`.

#### `public override int GetHashCode()` _(Method)_

Returns a hash code for this player identifier.

- **Returns:** 32-bit hash code.

#### `public override string ToString()` _(Method)_

Returns a human-readable representation of this identifier.

- **Returns:** Formatted identifier string.

#### `public static bool operator ==(PlayerId left, PlayerId right)` _(Operator)_

Checks equality between two `PlayerId` values.

- **Returns:** True if equal.

#### `public static bool operator !=(PlayerId left, PlayerId right)` _(Operator)_

Checks inequality between two `PlayerId` values.

- **Returns:** True if not equal.

---

## Siphome.NetSession.Core — `Runtime/Core/Identifiers/RoomId.cs`

### `public readonly struct RoomId : IEquatable<RoomId>`

Immutable identifier representing a room instance on a server or host.

#### `public static readonly RoomId Invalid` _(Field)_

Sentinel value representing an unassigned or invalid room identifier.

#### `public RoomId(uint value)` _(Constructor)_

Initializes a new `RoomId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `uint` | Non-zero numeric room identifier. |

#### `public uint Value { get; }` _(Property)_

Gets the underlying numeric room identifier (0 indicates invalid).

#### `public bool IsValid { get; }` _(Property)_

Gets a value indicating whether this identifier refers to a valid room.

#### `public bool Equals(RoomId other)` _(Method)_

Determines whether this identifier equals another `RoomId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `other` | `RoomId` | Identifier to compare against. |

- **Returns:** True if equal.

#### `public override bool Equals(object obj)` _(Method)_

Determines whether this identifier equals an arbitrary object.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `obj` | `object` | Object to compare against. |

- **Returns:** True if `obj` is an equal `RoomId`.

#### `public override int GetHashCode()` _(Method)_

Returns a hash code for this room identifier.

- **Returns:** 32-bit hash code.

#### `public override string ToString()` _(Method)_

Returns a human-readable representation of this identifier.

- **Returns:** Formatted identifier string.

#### `public static bool operator ==(RoomId left, RoomId right)` _(Operator)_

Checks equality between two `RoomId` values.

- **Returns:** True if equal.

#### `public static bool operator !=(RoomId left, RoomId right)` _(Operator)_

Checks inequality between two `RoomId` values.

- **Returns:** True if not equal.

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/INetworkMessage.cs`

### `public interface INetworkMessage`

Contract for strongly-typed binary messages (prefer `struct` implementations for zero-GC dispatch).

#### `void Serialize(IPacketWriter writer)` _(Method)_

Serializes this message's payload into `writer`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `writer` | `IPacketWriter` | Target packet writer. |

#### `void Deserialize(IPacketReader reader)` _(Method)_

Deserializes this message's payload from `reader`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `reader` | `IPacketReader` | Source packet reader. |

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/INetworkMessageBus.cs`

### `public interface INetworkMessageBus`

Strongly-typed, zero-allocation binary message bus for Client-to-Server commands and Server-to-Client snapshots.

#### `MessageRegistry Registry { get; }` _(Property)_

Gets the message type registry used by this bus.

#### `void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

Sends a typed message from the local client to the server.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `message` | `in T` | Message payload. |
| `delivery` | `PacketDelivery` | Transport delivery guarantee. |

#### `void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

Sends a typed message from the server to a specific player.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | Destination player identifier. |
| `message` | `in T` | Message payload. |
| `delivery` | `PacketDelivery` | Transport delivery guarantee. |

#### `void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default) where T : INetworkMessage, new()` _(Method)_

Broadcasts a typed message from the server only to players inside `roomId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Target room identifier. |
| `message` | `in T` | Message payload. |
| `delivery` | `PacketDelivery` | Transport delivery guarantee. |
| `excludePlayerId` | `PlayerId` | Optional player identifier to exclude from the broadcast. |

#### `void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a client-side handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | Callback invoked on arrival. |

#### `void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a client-side handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | Previously registered callback. |

#### `void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a server-side session-level handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | Callback invoked on arrival. |

#### `void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a server-side session-level handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | Previously registered callback. |

#### `void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a server-side room-routed handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | Callback invoked only when the sender belongs to an active room. |

#### `void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a server-side room-routed handler for `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | Previously registered callback. |

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/IPacketReader.cs`

### `public interface IPacketReader`

Zero-allocation binary packet reader abstraction implemented by transport adapters.

#### `int RemainingBytes { get; }` _(Property)_

Gets the number of unread bytes remaining in the current packet.

#### `byte ReadByte()` _(Method)_

Reads a single unsigned byte.

- **Returns:** Read byte.

#### `bool ReadBool()` _(Method)_

Reads a boolean value.

- **Returns:** Read boolean.

#### `short ReadInt16()` _(Method)_

Reads a 16-bit signed integer.

- **Returns:** Read value.

#### `ushort ReadUInt16()` _(Method)_

Reads a 16-bit unsigned integer.

- **Returns:** Read value.

#### `int ReadInt32()` _(Method)_

Reads a 32-bit signed integer.

- **Returns:** Read value.

#### `uint ReadUInt32()` _(Method)_

Reads a 32-bit unsigned integer.

- **Returns:** Read value.

#### `long ReadInt64()` _(Method)_

Reads a 64-bit signed integer.

- **Returns:** Read value.

#### `ulong ReadUInt64()` _(Method)_

Reads a 64-bit unsigned integer.

- **Returns:** Read value.

#### `float ReadSingle()` _(Method)_

Reads a 32-bit IEEE 754 floating-point value.

- **Returns:** Read value.

#### `double ReadDouble()` _(Method)_

Reads a 64-bit IEEE 754 floating-point value.

- **Returns:** Read value.

#### `string ReadString()` _(Method)_

Reads a length-prefixed UTF-8 string.

- **Returns:** Decoded string.

#### `int ReadBytes(Span<byte> destination)` _(Method)_

Reads a length-prefixed byte sequence into `destination`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `destination` | `Span<byte>` | Caller-owned destination span. |

- **Returns:** Number of bytes written into `destination`.

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/IPacketTransport.cs`

### `public interface IPacketTransport`

Low-level packet transport sink bridging `INetworkMessageBus` to NGO or in-memory test loopback.

#### `event Action<uint, IPacketReader> OnClientPacketReceived` _(Event)_

Raised on the client when a packet arrives from the server as (messageId, reader).

#### `event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived` _(Event)_

Raised on the server when a packet arrives from a client as (senderId, messageId, reader).

#### `IPacketWriter BeginWrite(uint messageId)` _(Method)_

Begins writing an outbound packet, returning a reusable writer already positioned after the `messageId` header.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `messageId` | `uint` | Unique registered message identifier. |

- **Returns:** Reusable packet writer.

#### `void EndWriteToServer(PacketDelivery delivery)` _(Method)_

Sends the packet prepared via `BeginWrite` from the local client to the server.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `delivery` | `PacketDelivery` | Delivery guarantee. |

#### `void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)` _(Method)_

Sends the packet prepared via `BeginWrite` from the server to a specific player.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | Target client identifier. |
| `delivery` | `PacketDelivery` | Delivery guarantee. |

#### `void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)` _(Method)_

Broadcasts the packet prepared via `BeginWrite` from the server to all players in `roomId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Target room identifier. |
| `delivery` | `PacketDelivery` | Delivery guarantee. |
| `excludePlayerId` | `PlayerId` | Optional player identifier to exclude (or `PlayerId.Invalid` for none). |

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/IPacketWriter.cs`

### `public interface IPacketWriter`

Zero-allocation binary packet writer abstraction implemented by transport adapters.

#### `int Length { get; }` _(Property)_

Gets the number of bytes written so far into the current packet.

#### `void WriteByte(byte value)` _(Method)_

Writes a single unsigned byte.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `byte` | Byte value. |

#### `void WriteBool(bool value)` _(Method)_

Writes a boolean value.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `bool` | Boolean value. |

#### `void WriteInt16(short value)` _(Method)_

Writes a 16-bit signed integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `short` | Value to write. |

#### `void WriteUInt16(ushort value)` _(Method)_

Writes a 16-bit unsigned integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `ushort` | Value to write. |

#### `void WriteInt32(int value)` _(Method)_

Writes a 32-bit signed integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `int` | Value to write. |

#### `void WriteUInt32(uint value)` _(Method)_

Writes a 32-bit unsigned integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `uint` | Value to write. |

#### `void WriteInt64(long value)` _(Method)_

Writes a 64-bit signed integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `long` | Value to write. |

#### `void WriteUInt64(ulong value)` _(Method)_

Writes a 64-bit unsigned integer.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `ulong` | Value to write. |

#### `void WriteSingle(float value)` _(Method)_

Writes a 32-bit IEEE 754 floating-point value.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `float` | Value to write. |

#### `void WriteDouble(double value)` _(Method)_

Writes a 64-bit IEEE 754 floating-point value.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `double` | Value to write. |

#### `void WriteString(string value)` _(Method)_

Writes a length-prefixed UTF-8 string (or null marker if null).

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `value` | `string` | String to write. |

#### `void WriteBytes(ReadOnlySpan<byte> source)` _(Method)_

Writes raw bytes from `source` prefixed by their length.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `source` | `ReadOnlySpan<byte>` | Source byte span. |

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/MessageRegistry.cs`

### `public sealed class MessageRegistry`

Instance-based deterministic registry mapping `INetworkMessage` types to 32-bit wire identifiers.

#### `public MessageRegistry(int initialCapacity = 32)` _(Constructor)_

Initializes a new `MessageRegistry`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `initialCapacity` | `int` | Initial capacity for registered message types. |

#### `public int Count { get; }` _(Property)_

Gets the number of registered message types.

#### `public uint Register<T>() where T : INetworkMessage, new()` _(Method)_

Registers message type `T` using a deterministic FNV-1a hash of its full type name.

- **Returns:** Assigned 32-bit message identifier.

#### `public void Register<T>(uint messageId) where T : INetworkMessage, new()` _(Method)_

Registers message type `T` with an explicit wire identifier.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `messageId` | `uint` | Explicit non-zero wire identifier. |

#### `public bool TryGetMessageId<T>(out uint messageId) where T : INetworkMessage, new()` _(Method)_

Attempts to resolve the wire identifier for `T` in O(1) time with zero allocations.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `messageId` | `out uint` | Outputs the registered identifier. |

- **Returns:** True if registered; otherwise false.

#### `public bool IsRegistered<T>() where T : INetworkMessage, new()` _(Method)_

Checks whether `T` is registered.

- **Returns:** True if registered; otherwise false.

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/NetworkMessageBus.cs`

### `public sealed class NetworkMessageBus : INetworkMessageBus, IDisposable`

Instance-based, zero-allocation binary message bus routing packets between `IPacketTransport` and typed handlers.

#### `public NetworkMessageBus(IPacketTransport transport, IRoomService roomService, MessageRegistry registry = null)` _(Constructor)_

Initializes a new `NetworkMessageBus` bound to `transport` and `roomService`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `transport` | `IPacketTransport` | Underlying binary packet transport. |
| `roomService` | `IRoomService` | Room router used to resolve sender rooms on server-side room handlers. |
| `registry` | `MessageRegistry` | Optional pre-populated message registry. |

#### `public MessageRegistry Registry { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Detaches transport listeners and clears all registered handler slots.

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/NetworkPingMonitor.cs`

### `public sealed class NetworkPingMonitor : IDisposable`

Zero-allocation client-to-server RTT (ping) monitor operating over `INetworkMessageBus`.

#### `public NetworkPingMonitor(INetworkMessageBus messageBus, float probeIntervalSeconds = DefaultProbeIntervalSeconds)` _(Constructor)_

Initializes a new `NetworkPingMonitor` bound to `messageBus`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `messageBus` | `INetworkMessageBus` | Message bus used to send and receive ping probes. |
| `probeIntervalSeconds` | `float` | Interval between automatic client probes in seconds. |

#### `public bool HasValidPing { get; private set; }` _(Property)_

Gets a value indicating whether at least one valid RTT sample has been measured.

#### `public int CurrentPingMs { get; private set; }` _(Property)_

Gets the smoothed round-trip time in milliseconds, or -1 if unavailable.

#### `public event Action<int> OnPingUpdated` _(Event)_

Raised when `CurrentPingMs` changes on a client.

#### `public void Tick(float deltaTime, bool isClientActive)` _(Method)_

Advances probe scheduling when running as a connected pure client.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed time step in seconds. |
| `isClientActive` | `bool` | True only when the session is a connected pure client. |

#### `public void SendPingNow()` _(Method)_

Immediately transmits an unreliable ping probe to the server.

#### `public void Reset()` _(Method)_

Clears cached ping state (e.g. on disconnect).

#### `public void Dispose()` _(Method)_

Detaches message handlers from the bus.

---

## Siphome.NetSession.Core.Messaging — `Runtime/Core/Messaging/PacketDelivery.cs`

### `public enum PacketDelivery`

Transport delivery guarantees abstracting NGO delivery modes.

- `Unreliable = 0` — Unreliable, unordered delivery (best for high-frequency state snapshots).
- `UnreliableSequenced = 1` — Unreliable delivery dropping stale out-of-order packets.
- `Reliable = 2` — Reliable delivery without ordering guarantees.
- `ReliableSequenced = 3` — Reliable and strictly ordered delivery (best for commands and lifecycle events).
---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/IRoomInstance.cs`

### `public interface IRoomInstance`

Represents a single isolated room with its own players, state machine, custom data, and scoped objects.

#### `RoomId Id { get; }` _(Property)_

Gets the unique identifier of this room.

#### `RoomConfig Config { get; }` _(Property)_

Gets the configuration used to create this room.

#### `RoomState State { get; }` _(Property)_

Gets the current lifecycle state of this room.

#### `float StateElapsedTime { get; }` _(Property)_

Gets the elapsed time in seconds since entering the current `State`.

#### `PlayerId HostPlayerId { get; }` _(Property)_

Gets the host player identifier, or `PlayerId.Invalid` on a dedicated server with no host player.

#### `int PlayerCount { get; }` _(Property)_

Gets the number of players currently inside this room.

#### `ICustomDataContainer CustomData { get; }` _(Property)_

Gets the per-room custom data container for game-specific metadata or state.

#### `IRoomObjectContainer Objects { get; }` _(Property)_

Gets the isolated object scope belonging exclusively to this room.

#### `event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised whenever the room transitions between states as (previousState, nextState).

#### `event Action<ISessionPlayer> OnPlayerJoined` _(Event)_

Raised when a player joins this room.

#### `event Action<ISessionPlayer> OnPlayerLeft` _(Event)_

Raised when a player leaves or is removed from this room.

#### `bool ContainsPlayer(PlayerId playerId)` _(Method)_

Checks whether `playerId` is currently in this room.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player identifier. |

- **Returns:** True if present; otherwise false.

#### `bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player)` _(Method)_

Attempts to retrieve the read-only player view for `playerId`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player identifier. |
| `player` | `out ISessionPlayer` | Outputs the player if present. |

- **Returns:** True if found; otherwise false.

#### `int GetPlayerIds(Span<PlayerId> destination)` _(Method)_

Copies all active player identifiers in this room into `destination` without allocations.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `destination` | `Span<PlayerId>` | Caller-owned buffer. |

- **Returns:** Number of player identifiers written.

#### `bool AreAllPlayersLobbyReady()` _(Method)_

Checks whether all players in this room have marked lobby-ready.

- **Returns:** True if at least one player is present and every player is lobby-ready.

#### `bool OpenLobby()` _(Method)_

Opens the room from `RoomState.Idle` to `RoomState.Lobby`.

- **Returns:** True if transitioned.

#### `bool SetPlayerLobbyReady(PlayerId playerId, bool isReady)` _(Method)_

Updates a player's lobby readiness flag while in `RoomState.Lobby`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Target player identifier. |
| `isReady` | `bool` | New lobby-ready state. |

- **Returns:** True if updated; otherwise false.

#### `bool BeginLoading()` _(Method)_

Transitions from `RoomState.Lobby` to `RoomState.Loading` and arms the readiness barrier.

- **Returns:** True if transitioned.

#### `bool MarkPlayerLoaded(PlayerId playerId)` _(Method)_

Reports that `playerId` has finished loading. Transitions to `RoomState.InGame` once all players report.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player identifier. |

- **Returns:** True if accepted by the loading barrier.

#### `bool ForceCompleteLoading()` _(Method)_

Forces the loading barrier to complete immediately and enters `RoomState.InGame`.

- **Returns:** True if forced from `RoomState.Loading`.

#### `bool EndGame()` _(Method)_

Transitions from `RoomState.InGame` to `RoomState.PostGame`.

- **Returns:** True if transitioned.

#### `bool ReturnToLobby()` _(Method)_

Transitions from `RoomState.PostGame` back to `RoomState.Lobby` and resets readiness flags.

- **Returns:** True if transitioned.

#### `void ResetToIdle()` _(Method)_

Resets the room back to `RoomState.Idle` and clears readiness flags.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/IRoomLifecycle.cs`

### `public interface IRoomLifecycle`

Optional lifecycle callbacks invoked when an object is attached to or detached from a room scope.

#### `void OnAttached(IRoomInstance room)` _(Method)_

Called when the object is registered inside `room`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `room` | `IRoomInstance` | Owning room instance. |

#### `void OnDetached()` _(Method)_

Called when the object is removed from its room or when the room is disposed.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/IRoomObjectContainer.cs`

### `public interface IRoomObjectContainer`

Isolated per-room registry managing lifecycle, ticking, and disposal of simulation worlds and objects.

#### `int Count { get; }` _(Property)_

Gets the number of registered type bindings in this room.

#### `void Register<T>(T instance) where T : class` _(Method)_

Registers an object instance under type `T` within this room.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `instance` | `T` | Instance to bind to this room. |

#### `bool TryGet<T>(out T instance) where T : class` _(Method)_

Attempts to retrieve a registered room object of type `T`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `instance` | `out T` | Outputs the instance if registered. |

- **Returns:** True if found; otherwise false.

#### `T GetRequired<T>() where T : class` _(Method)_

Retrieves a registered room object of type `T` or throws if missing.

- **Returns:** Registered instance.

#### `bool Contains<T>() where T : class` _(Method)_

Checks whether an object is registered under type `T`.

- **Returns:** True if registered.

#### `bool Remove<T>() where T : class` _(Method)_

Unregisters the binding for `T` and detaches/disposes the object if no other keys reference it.

- **Returns:** True if removed; otherwise false.

#### `void Clear()` _(Method)_

Detaches and disposes all registered objects in this room.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/IRoomService.cs`

### `public interface IRoomService`

Multi-room coordinator managing room creation, destruction, player-to-room routing, and per-room ticks.

#### `int RoomCount { get; }` _(Property)_

Gets the number of currently active rooms.

#### `event Action<IRoomInstance> OnRoomCreated` _(Event)_

Raised after a new room is created.

#### `event Action<IRoomInstance> OnRoomDestroyed` _(Event)_

Raised right before a room is destroyed and disposed.

#### `event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom` _(Event)_

Raised after a player joins a room as (room, player).

#### `event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom` _(Event)_

Raised after a player leaves a room as (room, player).

#### `IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default)` _(Method)_

Creates a new isolated room with the specified configuration.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `RoomConfig` | Room settings. |
| `hostPlayerId` | `PlayerId` | Optional host player identifier, or `PlayerId.Invalid`. |

- **Returns:** Created room instance.

#### `bool DestroyRoom(RoomId roomId)` _(Method)_

Removes all remaining players from `roomId` and disposes the room.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Room identifier. |

- **Returns:** True if the room existed and was destroyed.

#### `bool TryGetRoom(RoomId roomId, out IRoomInstance room)` _(Method)_

Attempts to retrieve a room by its identifier.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Room identifier. |
| `room` | `out IRoomInstance` | Outputs the room if found. |

- **Returns:** True if found; otherwise false.

#### `bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room)` _(Method)_

Routes a player identifier to the room they currently occupy in O(1) time.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player identifier. |
| `room` | `out IRoomInstance` | Outputs the player's current room if found. |

- **Returns:** True if the player belongs to an active room.

#### `bool TryJoinRoom(RoomId roomId, SessionPlayer player)` _(Method)_

Attempts to place `player` into `roomId`.
Fails if the player is already inside another room or if the target room rejects entry.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Target room identifier. |
| `player` | `SessionPlayer` | Player to admit. |

- **Returns:** True if joined successfully.

#### `bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId)` _(Method)_

Removes `playerId` from whichever room they currently occupy.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player identifier. |
| `leftRoomId` | `out RoomId` | Outputs the room identifier the player was removed from. |

- **Returns:** True if the player was in a room and removed.

#### `int GetRoomIds(Span<RoomId> destination)` _(Method)_

Copies all active room identifiers into `destination` without allocations.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `destination` | `Span<RoomId>` | Caller-owned buffer. |

- **Returns:** Number of room identifiers written.

#### `void TickAll(float deltaTime)` _(Method)_

Advances all active rooms by `deltaTime` seconds.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed time step in seconds. |

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/IRoomTickable.cs`

### `public interface IRoomTickable`

Implemented by room-scoped objects or simulation worlds that update during their owning room's tick.

#### `void Tick(float deltaTime)` _(Method)_

Advances this object's simulation state by `deltaTime` seconds.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed simulation step in seconds. |

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/ISessionPlayer.cs`

### `public interface ISessionPlayer`

Read-only view of a player participating in a network session and room.

#### `PlayerId Id { get; }` _(Property)_

Gets the unique transport-backed identifier of this player.

#### `string DisplayName { get; }` _(Property)_

Gets the player's display name.

#### `bool IsHost { get; }` _(Property)_

Gets a value indicating whether this player is the current host of the room.

#### `bool IsLobbyReady { get; }` _(Property)_

Gets a value indicating whether this player marked ready in the lobby.

#### `bool IsLoaded { get; }` _(Property)_

Gets a value indicating whether this player has passed the current loading barrier.

#### `ICustomDataContainer CustomData { get; }` _(Property)_

Gets the per-player custom data container for game-specific state.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomConfig.cs`

### `public sealed class RoomConfig`

Immutable configuration parameters used when creating a room instance.

#### `public string Name { get; }` _(Property)_

Gets the human-readable room name.

#### `public int MaxPlayers { get; }` _(Property)_

Gets the maximum number of concurrent players allowed in the room.

#### `public bool AllowJoinInProgress { get; }` _(Property)_

Gets a value indicating whether players are allowed to join while the room is already in `RoomState.InGame`.

#### `public RoomConfig(string name, int maxPlayers, bool allowJoinInProgress = false)` _(Constructor)_

Initializes a new `RoomConfig`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `name` | `string` | Room display name. |
| `maxPlayers` | `int` | Maximum player capacity (must be at least 1). |
| `allowJoinInProgress` | `bool` | True to allow joining mid-match; false to allow joining only in Lobby. |

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomInstance.cs`

### `public sealed class RoomInstance : IRoomInstance, IDisposable`

Concrete isolated room simulation unit holding player roster, state machine, custom data, and scoped objects.

#### `public RoomInstance(RoomId id, RoomConfig config, PlayerId hostPlayerId = default)` _(Constructor)_

Initializes a new `RoomInstance`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `id` | `RoomId` | Unique room identifier. |
| `config` | `RoomConfig` | Room configuration. |
| `hostPlayerId` | `PlayerId` | Optional host player identifier, or `PlayerId.Invalid`. |

#### `public RoomId Id { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public RoomConfig Config { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public RoomState State { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public float StateElapsedTime { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public PlayerId HostPlayerId { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public int PlayerCount { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public ICustomDataContainer CustomData { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public IRoomObjectContainer Objects { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<ISessionPlayer> OnPlayerJoined` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<ISessionPlayer> OnPlayerLeft` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<ISessionPlayer, bool> OnPlayerLobbyReadyChanged` _(Event)_

Raised when a player's lobby readiness changes as (player, isReady).

#### `public event Action<ISessionPlayer> OnPlayerLoaded` _(Event)_

Raised when a player reports completion of loading during `RoomState.Loading`.

#### `public bool ContainsPlayer(PlayerId playerId)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player)` _(Method)_

_(Inherits interface/base documentation)_

#### `public int GetPlayerIds(Span<PlayerId> destination)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool AreAllPlayersLobbyReady()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool CanAcceptPlayer()` _(Method)_

Checks whether a new player can currently join this room based on capacity and state rules.

- **Returns:** True if joining is permitted.

#### `public bool OpenLobby()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool SetPlayerLobbyReady(PlayerId playerId, bool isReady)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool BeginLoading()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool MarkPlayerLoaded(PlayerId playerId)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool ForceCompleteLoading()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool EndGame()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool ReturnToLobby()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void ResetToIdle()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Tick(float deltaTime)` _(Method)_

Advances this room's state timer and ticks all `IRoomTickable` objects inside this room.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed simulation time in seconds. |

#### `public void Dispose()` _(Method)_

Disposes all room-scoped objects and clears player and custom state.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomManager.cs`

### `public sealed class RoomManager : IRoomService, IDisposable`

Instance-based multi-room manager supporting both single-room Host and N-room Dedicated Server topologies.

#### `public RoomManager(int initialRoomCapacity = 8)` _(Constructor)_

Initializes a new `RoomManager`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `initialRoomCapacity` | `int` | Initial dictionary capacity for active rooms. |

#### `public int RoomCount { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public event Action<IRoomInstance> OnRoomCreated` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<IRoomInstance> OnRoomDestroyed` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom` _(Event)_

_(Inherits interface/base documentation)_

#### `public IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool DestroyRoom(RoomId roomId)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryGetRoom(RoomId roomId, out IRoomInstance room)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryJoinRoom(RoomId roomId, SessionPlayer player)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId)` _(Method)_

_(Inherits interface/base documentation)_

#### `public int GetRoomIds(Span<RoomId> destination)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void TickAll(float deltaTime)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Destroys all active rooms and disposes manager resources.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomObjectContainer.cs`

### `public sealed class RoomObjectContainer : IRoomObjectContainer, IDisposable`

Per-room object scope supporting tick-safe registration/removal and deterministic reverse-order disposal.

#### `public RoomObjectContainer(IRoomInstance ownerRoom)` _(Constructor)_

Initializes a new `RoomObjectContainer` owned by `ownerRoom`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `ownerRoom` | `IRoomInstance` | Owning room instance. |

#### `public int Count { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public void Register<T>(T instance) where T : class` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool TryGet<T>(out T instance) where T : class` _(Method)_

_(Inherits interface/base documentation)_

#### `public T GetRequired<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool Contains<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool Remove<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Tick(float deltaTime)` _(Method)_

Advances all `IRoomTickable` objects registered in this room.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed simulation time in seconds. |

#### `public void Clear()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Clears, detaches, and disposes all objects owned by this room.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomState.cs`

### `public enum RoomState`

Lifecycle states of an isolated `IRoomInstance`.

- `Idle = 0` — Room has been created or reset and is not yet open for players.
- `Lobby = 1` — Room is open in lobby phase waiting for players to join and ready up.
- `Loading = 2` — Room is waiting at the readiness barrier until all connected players finish loading.
- `InGame = 3` — Match or simulation is actively running inside this room.
- `PostGame = 4` — Match has finished and results or rematch transition are pending.
---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/RoomStateMachine.cs`

### `public sealed class RoomStateMachine`

Pure C# state machine governing room lifecycle transitions and the Loading-to-InGame client readiness barrier.

#### `public RoomStateMachine()` _(Constructor)_

Initializes a new `RoomStateMachine` starting in `RoomState.Idle`.

#### `public RoomState CurrentState { get; private set; }` _(Property)_

Gets the active state of the room.

#### `public int PendingBarrierCount { get; }` _(Property)_

Gets the number of players still awaited at the loading barrier.

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised after any state transition as (previousState, newState).

#### `public event Action OnLoadingBarrierCompleted` _(Event)_

Raised when all awaited players complete loading and the barrier opens.

#### `public bool TryOpenLobby()` _(Method)_

Transitions from `RoomState.Idle` to `RoomState.Lobby`.

- **Returns:** True if the transition succeeded.

#### `public bool TryBeginLoading(ReadOnlySpan<PlayerId> requiredPlayers)` _(Method)_

Transitions from `RoomState.Lobby` to `RoomState.Loading`
and initializes the readiness barrier with all `requiredPlayers`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `requiredPlayers` | `ReadOnlySpan<PlayerId>` | Players expected to report loaded before entering `RoomState.InGame`. |

- **Returns:** True if the transition succeeded (requires at least one player).

#### `public bool MarkPlayerLoaded(PlayerId playerId, int remainingPlayerCount)` _(Method)_

Marks `playerId` as loaded during `RoomState.Loading`.
Automatically transitions to `RoomState.InGame` once the last awaited player reports loaded.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player completing load. |
| `remainingPlayerCount` | `int` | Total active players currently in the room. |

- **Returns:** True if this call satisfied a pending barrier entry.

#### `public void NotifyPlayerRemoved(PlayerId playerId, int remainingPlayerCount)` _(Method)_

Updates the loading barrier when a player leaves or disconnects during `RoomState.Loading`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `playerId` | `PlayerId` | Player removed from the room. |
| `remainingPlayerCount` | `int` | Total active players remaining in the room. |

#### `public bool TryForceCompleteLoading()` _(Method)_

Forces completion of the loading barrier and enters `RoomState.InGame`.

- **Returns:** True if the room was in `RoomState.Loading` and transitioned.

#### `public bool TryEndGame()` _(Method)_

Transitions from `RoomState.InGame` to `RoomState.PostGame`.

- **Returns:** True if the transition succeeded.

#### `public bool TryReturnToLobby()` _(Method)_

Transitions from `RoomState.PostGame` back to `RoomState.Lobby`.

- **Returns:** True if the transition succeeded.

#### `public void Reset()` _(Method)_

Resets the state machine unconditionally back to `RoomState.Idle`.

---

## Siphome.NetSession.Core.Rooms — `Runtime/Core/Rooms/SessionPlayer.cs`

### `public sealed class SessionPlayer : ISessionPlayer`

Mutable runtime model of a player inside a room, storing readiness flags and arbitrary custom data.

#### `public SessionPlayer(PlayerId id, string displayName, bool isHost = false)` _(Constructor)_

Initializes a new `SessionPlayer`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `id` | `PlayerId` | Valid player identifier. |
| `displayName` | `string` | Display name. |
| `isHost` | `bool` | True if this player acts as host. |

#### `public PlayerId Id { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public string DisplayName { get; set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public bool IsHost { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public bool IsLobbyReady { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public bool IsLoaded { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public ICustomDataContainer CustomData { get; }` _(Property)_

_(Inherits interface/base documentation)_

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/ILobbyProvider.cs`

### `public interface ILobbyProvider`

Abstraction over matchmaking, room discovery, and transport establishment
(implemented by Direct IP initially, replaceable by Steam or Unity Relay/Lobby).

#### `Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default)` _(Method)_

Hosts or creates a new lobby/room and prepares the underlying session transport.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `RoomConfig` | Desired room configuration. |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Asynchronous operation result containing the created `RoomId`.

#### `Task<LobbyOperationResult> JoinLobbyAsync(RoomSummary summary, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Joins an existing lobby/room described by `summary`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `summary` | `RoomSummary` | Target lobby descriptor. |
| `playerName` | `string` | Local player display name. |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Asynchronous operation result.

#### `Task LeaveLobbyAsync(CancellationToken cancellationToken = default)` _(Method)_

Leaves the current lobby and shuts down the active session connection.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Task completing when leave finishes.

#### `Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default)` _(Method)_

Queries available lobbies/rooms from the underlying backend.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Read-only list of discovered room summaries.

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/INetworkSession.cs`

### `public interface INetworkSession : IDisposable`

Top-level instance-based network session facade unifying transport role, room routing, and binary messaging.

#### `SessionRole Role { get; }` _(Property)_

Gets the active network role of this session.

#### `SessionConnectionState ConnectionState { get; }` _(Property)_

Gets the current connection state.

#### `PlayerId LocalPlayerId { get; }` _(Property)_

Gets the local client's `PlayerId`, or `PlayerId.Invalid` on a headless server or when disconnected.

#### `IRoomService Rooms { get; }` _(Property)_

Gets the multi-room service managing rooms and player-to-room routing.

#### `INetworkMessageBus MessageBus { get; }` _(Property)_

Gets the typed zero-allocation binary message bus.

#### `int PingMs { get; }` _(Property)_

Gets the smoothed round-trip ping to the server in milliseconds for connected clients, or -1 if unavailable.

#### `event Action<int> OnPingUpdated` _(Event)_

Raised when the measured client `PingMs` changes.

#### `bool TryGetPingMs(out int pingMs)` _(Method)_

Attempts to retrieve the current client-to-server ping in milliseconds.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `pingMs` | `out int` | Outputs the ping in milliseconds when available. |

- **Returns:** True when running as a connected client with a measured RTT sample.

#### `event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged` _(Event)_

Raised whenever `ConnectionState` changes as (previousState, newState).

#### `event Action<PlayerId> OnClientConnected` _(Event)_

Raised on Host/Server when a remote or local transport client connects.

#### `event Action<PlayerId> OnClientDisconnected` _(Event)_

Raised on Host/Server when a transport client disconnects.

#### `bool StartHost(SessionHostConfig config)` _(Method)_

Starts a combined Host session (authoritative server + local client).

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `SessionHostConfig` | Host configuration. |

- **Returns:** True if startup succeeded.

#### `bool StartServer(SessionServerConfig config)` _(Method)_

Starts a headless Dedicated Server session capable of running N concurrent rooms.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `SessionServerConfig` | Server configuration. |

- **Returns:** True if startup succeeded.

#### `bool StartClient(SessionClientConfig config)` _(Method)_

Starts a Client session and initiates connection to a Host or Dedicated Server.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `SessionClientConfig` | Client connection configuration. |

- **Returns:** True if connection attempt started.

#### `void Shutdown()` _(Method)_

Shuts down the active transport session and destroys all local rooms.

#### `void Tick(float deltaTime)` _(Method)_

Advances all active rooms and session timers by `deltaTime` seconds.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `deltaTime` | `float` | Elapsed step in seconds. |

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/LobbyOperationResult.cs`

### `public readonly struct LobbyOperationResult`

Result returned by asynchronous `ILobbyProvider` operations.

#### `public bool Success { get; }` _(Property)_

Gets a value indicating whether the operation succeeded.

#### `public RoomId RoomId { get; }` _(Property)_

Gets the associated room identifier on success, or `RoomId.Invalid`.

#### `public string ErrorMessage { get; }` _(Property)_

Gets a diagnostic error message on failure, or null on success.

#### `public static LobbyOperationResult Succeeded(RoomId roomId = default)` _(Method)_

Creates a successful `LobbyOperationResult`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Associated room identifier. |

- **Returns:** Successful result.

#### `public static LobbyOperationResult Failed(string errorMessage)` _(Method)_

Creates a failed `LobbyOperationResult`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `errorMessage` | `string` | Human-readable failure reason. |

- **Returns:** Failed result.

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/RoomSummary.cs`

### `public readonly struct RoomSummary`

Lightweight lobby listing snapshot describing an available room.

#### `public RoomSummary(RoomId roomId, string name, int currentPlayers, int maxPlayers, RoomState state, string address = "", ushort port = 0)` _(Constructor)_

Initializes a new `RoomSummary`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Room identifier. |
| `name` | `string` | Room display name. |
| `currentPlayers` | `int` | Occupied player slots. |
| `maxPlayers` | `int` | Maximum player capacity. |
| `state` | `RoomState` | Current lifecycle state. |
| `address` | `string` | Optional direct connection address. |
| `port` | `ushort` | Optional direct connection port. |

#### `public RoomId RoomId { get; }` _(Property)_

Gets the room identifier.

#### `public string Name { get; }` _(Property)_

Gets the room display name.

#### `public int CurrentPlayers { get; }` _(Property)_

Gets the number of currently joined players.

#### `public int MaxPlayers { get; }` _(Property)_

Gets the maximum capacity of the room.

#### `public RoomState State { get; }` _(Property)_

Gets the current room state.

#### `public string Address { get; }` _(Property)_

Gets the server address associated with this lobby entry.

#### `public ushort Port { get; }` _(Property)_

Gets the server port associated with this lobby entry.

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/ServerLaunchConfig.cs`

### `public sealed class ServerLaunchConfig`

Parsed startup parameters controlling Dedicated Server auto-launch and initial room provisioning.

#### `public bool ShouldAutoStart { get; private set; }` _(Property)_

Gets a value indicating whether the process should automatically start as a Dedicated Server.

#### `public string BindAddress { get; private set; }` _(Property)_

Gets the IP address to bind the server socket to.

#### `public ushort Port { get; private set; }` _(Property)_

Gets the UDP listen port.

#### `public int TickRate { get; private set; }` _(Property)_

Gets the target server simulation tick rate in Hz.

#### `public int AutoCreateRooms { get; private set; }` _(Property)_

Gets the number of initial lobby rooms to pre-create on startup.

#### `public string DefaultRoomName { get; private set; }` _(Property)_

Gets the base display name used for auto-created rooms.

#### `public int DefaultMaxPlayers { get; private set; }` _(Property)_

Gets the maximum players per auto-created room.

#### `public bool AllowJoinInProgress { get; private set; }` _(Property)_

Gets a value indicating whether auto-created rooms allow joining mid-match.

#### `public static ServerLaunchConfig Parse(string[] args, bool isDedicatedServerBuild, bool isBatchMode, bool isEditor)` _(Method)_

Parses runtime environment flags and command-line arguments into a `ServerLaunchConfig`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `args` | `string[]` | Command-line arguments (e.g. `Environment.GetCommandLineArgs`). |
| `isDedicatedServerBuild` | `bool` | True when compiled with Unity's Dedicated Server target (`UNITY_SERVER`). |
| `isBatchMode` | `bool` | True when running in headless batch mode. |
| `isEditor` | `bool` | True when running inside the Unity Editor. |

- **Returns:** Populated `ServerLaunchConfig`.

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/SessionConfigs.cs`

### `public sealed class SessionHostConfig`

Connection settings for starting a combined Host session.

#### `public string BindAddress { get; set; }` _(Property)_

Gets or sets the local bind IP address.

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the UDP listen port.

#### `public string HostPlayerName { get; set; }` _(Property)_

Gets or sets the local host player display name.

### `public sealed class SessionServerConfig`

Connection settings for starting a headless Dedicated Server session.

#### `public string BindAddress { get; set; }` _(Property)_

Gets or sets the local bind IP address.

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the UDP listen port.

### `public sealed class SessionClientConfig`

Connection settings for joining a Host or Dedicated Server as a Client.

#### `public string Address { get; set; }` _(Property)_

Gets or sets the remote server IP address or hostname.

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the remote server UDP port.

#### `public string PlayerName { get; set; }` _(Property)_

Gets or sets the local client player display name.

---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/SessionConnectionState.cs`

### `public enum SessionConnectionState`

High-level transport connection state of an `INetworkSession`.

- `Disconnected = 0` — Not connected and not listening.
- `Connecting = 1` — Transport handshake is currently in progress.
- `Connected = 2` — Actively connected (client) or listening (host/server).
- `Disconnecting = 3` — Graceful shutdown is in progress.
---

## Siphome.NetSession.Core.Session — `Runtime/Core/Session/SessionRole.cs`

### `public enum SessionRole`

Active network role of a session instance.

- `None = 0` — Session is inactive or disconnected.
- `Client = 1` — Pure remote client connected to a host or dedicated server.
- `Host = 2` — Combined server and local player client.
- `DedicatedServer = 3` — Headless authoritative server hosting one or more independent rooms.
---

## Siphome.NetSession.NgoAdapter — `Runtime/NgoAdapter/LocalDirectLobbyProvider.cs`

### `public sealed class LocalDirectLobbyProvider : ILobbyProvider`

Local Direct-IP / Localhost implementation of `ILobbyProvider` over `NgoNetworkSession`
and `RoomProtocolController` for rapid debugging and Multiplayer Play Mode testing.

#### `public LocalDirectLobbyProvider(INetworkSession session, RoomProtocolController protocol, SessionHostConfig defaultHostConfig = null)` _(Constructor)_

Initializes a new `LocalDirectLobbyProvider`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `session` | `INetworkSession` | Network session instance. |
| `protocol` | `RoomProtocolController` | Room synchronization controller attached to `session`. |
| `defaultHostConfig` | `SessionHostConfig` | Optional default host configuration when creating a local host. |

#### `public async Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

#### `public async Task<LobbyOperationResult> JoinLobbyAsync(RoomSummary summary, string playerName, CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

#### `public Task LeaveLobbyAsync(CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

#### `public async Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

---

## Siphome.NetSession.NgoAdapter — `Runtime/NgoAdapter/NgoNetworkSession.cs`

### `public sealed class NgoNetworkSession : INetworkSession`

NGO-backed implementation of `INetworkSession` using `NetworkManager` purely for
connections and binary messaging, keeping scene management disabled for multi-room isolation.

#### `public int PingMs { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public event Action<int> OnPingUpdated` _(Event)_

_(Inherits interface/base documentation)_

#### `public bool TryGetPingMs(out int pingMs)` _(Method)_

_(Inherits interface/base documentation)_

#### `public NgoNetworkSession(NetworkManager networkManager, MessageRegistry registry = null)` _(Constructor)_

Initializes a new `NgoNetworkSession` bound to a dedicated `NetworkManager` instance.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `networkManager` | `NetworkManager` | Scene or spawned NGO `NetworkManager`. |
| `registry` | `MessageRegistry` | Optional pre-configured `MessageRegistry`. |

#### `public SessionRole Role { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public SessionConnectionState ConnectionState { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public PlayerId LocalPlayerId` _(Field)_

_(Inherits interface/base documentation)_

#### `public IRoomService Rooms { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public INetworkMessageBus MessageBus { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<PlayerId> OnClientConnected` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<PlayerId> OnClientDisconnected` _(Event)_

_(Inherits interface/base documentation)_

#### `public bool StartHost(SessionHostConfig config)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool StartServer(SessionServerConfig config)` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool StartClient(SessionClientConfig config)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Shutdown()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Tick(float deltaTime)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Shuts down the session, detaches NGO callbacks, and disposes owned resources.

---

## Siphome.NetSession.NgoAdapter — `Runtime/NgoAdapter/NgoPacketReader.cs`

### `public sealed class NgoPacketReader : IPacketReader`

Reusable `IPacketReader` adapter wrapping an incoming NGO `FastBufferReader`.

#### `public int RemainingBytes { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public byte ReadByte()` _(Method)_

_(Inherits interface/base documentation)_

#### `public bool ReadBool()` _(Method)_

_(Inherits interface/base documentation)_

#### `public short ReadInt16()` _(Method)_

_(Inherits interface/base documentation)_

#### `public ushort ReadUInt16()` _(Method)_

_(Inherits interface/base documentation)_

#### `public int ReadInt32()` _(Method)_

_(Inherits interface/base documentation)_

#### `public uint ReadUInt32()` _(Method)_

_(Inherits interface/base documentation)_

#### `public long ReadInt64()` _(Method)_

_(Inherits interface/base documentation)_

#### `public ulong ReadUInt64()` _(Method)_

_(Inherits interface/base documentation)_

#### `public float ReadSingle()` _(Method)_

_(Inherits interface/base documentation)_

#### `public double ReadDouble()` _(Method)_

_(Inherits interface/base documentation)_

#### `public string ReadString()` _(Method)_

_(Inherits interface/base documentation)_

#### `public int ReadBytes(Span<byte> destination)` _(Method)_

_(Inherits interface/base documentation)_

---

## Siphome.NetSession.NgoAdapter — `Runtime/NgoAdapter/NgoPacketTransport.cs`

### `public sealed class NgoPacketTransport : IPacketTransport, IDisposable`

Zero-GC `IPacketTransport` implementation over NGO `CustomMessagingManager` unnamed messages.

#### `public NgoPacketTransport(NetworkManager networkManager, IRoomService roomService)` _(Constructor)_

Initializes a new `NgoPacketTransport` bound to a specific `NetworkManager` and `IRoomService`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `networkManager` | `NetworkManager` | Target NGO manager instance. |
| `roomService` | `IRoomService` | Room service used to resolve room member client IDs for room-scoped broadcasts. |

#### `public event Action<uint, IPacketReader> OnClientPacketReceived` _(Event)_

_(Inherits interface/base documentation)_

#### `public event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived` _(Event)_

_(Inherits interface/base documentation)_

#### `public void Attach()` _(Method)_

Subscribes to `CustomMessagingManager.OnUnnamedMessage` once NGO has initialized messaging.

#### `public void Detach()` _(Method)_

Unsubscribes from `CustomMessagingManager.OnUnnamedMessage`.

#### `public IPacketWriter BeginWrite(uint messageId)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void EndWriteToServer(PacketDelivery delivery)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Detaches from NGO messaging and frees the native write buffer.

---

## Siphome.NetSession.NgoAdapter — `Runtime/NgoAdapter/NgoPacketWriter.cs`

### `public sealed class NgoPacketWriter : IPacketWriter, IDisposable`

Reusable zero-GC `IPacketWriter` backed by an NGO `FastBufferWriter`.

#### `public NgoPacketWriter(int initialCapacity = 2048, int maxCapacity = 1048576)` _(Constructor)_

Initializes a new `NgoPacketWriter` with persistent native buffer backing.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `initialCapacity` | `int` | Initial capacity in bytes. |
| `maxCapacity` | `int` | Maximum auto-growth capacity in bytes. |

#### `public int Length { get; }` _(Property)_

_(Inherits interface/base documentation)_

#### `public void Reset()` _(Method)_

Resets write cursor and length to zero without releasing the underlying allocation.

#### `public void WriteByte(byte value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteBool(bool value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteInt16(short value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteUInt16(ushort value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteInt32(int value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteUInt32(uint value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteInt64(long value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteUInt64(ulong value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteSingle(float value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteDouble(double value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteString(string value)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void WriteBytes(ReadOnlySpan<byte> source)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Disposes the underlying persistent `FastBufferWriter`.

---

## Siphome.NetSession.NgoAdapter.Protocol — `Runtime/NgoAdapter/Protocol/ClientRoomView.cs`

### `public sealed class ClientRoomPlayerInfo`

Client-side synchronized view of a player inside the locally joined room.

#### `public PlayerId Id { get; internal set; }` _(Property)_

Gets the player identifier.

#### `public string DisplayName { get; internal set; }` _(Property)_

Gets the player display name.

#### `public bool IsHost { get; internal set; }` _(Property)_

Gets a value indicating whether this player is the room host.

#### `public bool IsLobbyReady { get; internal set; }` _(Property)_

Gets a value indicating whether this player is lobby-ready.

#### `public bool IsLoaded { get; internal set; }` _(Property)_

Gets a value indicating whether this player completed loading at the barrier.

### `public sealed class ClientRoomView`

Client-side mirror of the room the local player currently occupies, driven by server protocol snapshots.

#### `public bool IsInRoom { get; }` _(Property)_

Gets a value indicating whether the local client is currently inside a room.

#### `public RoomId RoomId { get; private set; }` _(Property)_

Gets the current room identifier.

#### `public string RoomName { get; private set; }` _(Property)_

Gets the current room display name.

#### `public int MaxPlayers { get; private set; }` _(Property)_

Gets the maximum capacity of the current room.

#### `public RoomState State { get; private set; }` _(Property)_

Gets the current synchronized `RoomState`.

#### `public PlayerId HostPlayerId { get; private set; }` _(Property)_

Gets the host player identifier, or `PlayerId.Invalid`.

#### `public IReadOnlyList<ClientRoomPlayerInfo> Players { get; }` _(Property)_

Gets a read-only list of players currently visible in the room.

#### `public event Action<RoomId> OnJoinedRoom` _(Event)_

Raised when the local client joins a room.

#### `public event Action<RoomId> OnLeftRoom` _(Event)_

Raised when the local client leaves or is removed from the room.

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised when the synchronized room state changes as (previousState, newState).

#### `public event Action<ClientRoomPlayerInfo> OnPlayerUpdated` _(Event)_

Raised when a player joins or updates their readiness state.

#### `public event Action<PlayerId> OnPlayerRemoved` _(Event)_

Raised when a player is removed from the room.

---

## Siphome.NetSession.NgoAdapter.Protocol — `Runtime/NgoAdapter/Protocol/RoomProtocolController.cs`

### `public sealed class RoomProtocolController : IDisposable`

Synchronizes room creation, joining, lobby readiness, loading barriers, and state changes
between server `IRoomService` and client `ClientRoomView` over `INetworkMessageBus`.

#### `public RoomProtocolController(INetworkSession session)` _(Constructor)_

Initializes a new `RoomProtocolController` attached to `session`.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `session` | `INetworkSession` | Active network session. |

#### `public ClientRoomView ClientRoom { get; }` _(Property)_

Gets the client-side synchronized mirror of the currently joined room.

#### `public Task<LobbyOperationResult> RequestCreateRoomAsync(RoomConfig config, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to create and join a new room on the server.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `config` | `RoomConfig` | Room configuration. |
| `playerName` | `string` | Creator display name. |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Operation result with the created `RoomId`.

#### `public Task<LobbyOperationResult> RequestJoinRoomAsync(RoomId roomId, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to join an existing room (or `RoomId.Invalid` for quick-join).

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `roomId` | `RoomId` | Target room identifier, or invalid for first open lobby. |
| `playerName` | `string` | Joining player display name. |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** Operation result.

#### `public Task<IReadOnlyList<RoomSummary>> RequestQueryRoomsAsync(CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to query all active rooms on the server.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | Optional cancellation token. |

- **Returns:** List of room summaries.

#### `public void RequestLeaveRoom()` _(Method)_

Sends a client request to leave the current room.

#### `public void RequestSetLobbyReady(bool isReady)` _(Method)_

Sends a client request updating the local player's lobby readiness flag.

| Parameter | Type | Description |
| :--- | :--- | :--- |
| `isReady` | `bool` | New lobby-ready state. |

#### `public void RequestStartLoading()` _(Method)_

Sends a client request asking the room to transition from Lobby to Loading.

#### `public void NotifyClientLoaded()` _(Method)_

Notifies the server that this client finished loading so the Loading barrier can advance to InGame.

#### `public void Dispose()` _(Method)_

Detaches all protocol listeners and cancels pending async requests.

---

## Siphome.NetSession.NgoAdapter.Protocol — `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`

### `public struct CreateRoomRequestMsg : INetworkMessage`

Client-to-server request to create a new room and join it immediately.

#### `public string RoomName` _(Field)_

Desired room display name.

#### `public int MaxPlayers` _(Field)_

Maximum allowed players.

#### `public bool AllowJoinInProgress` _(Field)_

Whether players may join after the match starts.

#### `public string PlayerName` _(Field)_

Creator's display name.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct JoinRoomRequestMsg : INetworkMessage`

Client-to-server request to join an existing room (0 joins the first open lobby room).

#### `public uint RoomIdValue` _(Field)_

Target room identifier, or 0 for quick-join into the first open lobby.

#### `public string PlayerName` _(Field)_

Joining player's display name.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct LeaveRoomRequestMsg : INetworkMessage`

Client-to-server request to leave the currently joined room.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct RoomJoinedResponseMsg : INetworkMessage`

Server-to-client response confirming room entry or explaining rejection.

#### `public bool Success` _(Field)_

True if the player was admitted into the room.

#### `public uint RoomIdValue` _(Field)_

Assigned room identifier.

#### `public string RoomName` _(Field)_

Room display name.

#### `public int MaxPlayers` _(Field)_

Maximum player capacity.

#### `public byte RoomStateByte` _(Field)_

Current `RoomState` cast as a byte.

#### `public bool HasHost` _(Field)_

True if the room has an assigned host player.

#### `public ulong HostPlayerIdRaw` _(Field)_

Raw host `PlayerId` when `HasHost` is true.

#### `public string ErrorMessage` _(Field)_

Optional error message if `Success` is false.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct RoomStateChangedMsg : INetworkMessage`

Server-to-room notification emitted whenever a room transitions state.

#### `public uint RoomIdValue` _(Field)_

Room identifier.

#### `public byte PreviousStateByte` _(Field)_

Previous `RoomState` byte.

#### `public byte NewStateByte` _(Field)_

New `RoomState` byte.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct RoomPlayerSnapshotMsg : INetworkMessage`

Server-to-room snapshot describing a player joining or updating readiness inside the room.

#### `public uint RoomIdValue` _(Field)_

Room identifier.

#### `public ulong PlayerIdRaw` _(Field)_

Raw player identifier.

#### `public string DisplayName` _(Field)_

Player display name.

#### `public bool IsHost` _(Field)_

True if host of the room.

#### `public bool IsLobbyReady` _(Field)_

True if lobby-ready.

#### `public bool IsLoaded` _(Field)_

True if loaded at the barrier.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct RoomPlayerRemovedMsg : INetworkMessage`

Server-to-room notice that a player left or disconnected from the room.

#### `public uint RoomIdValue` _(Field)_

Room identifier.

#### `public ulong PlayerIdRaw` _(Field)_

Removed player's raw identifier.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct SetLobbyReadyRequestMsg : INetworkMessage`

Client-to-server request toggling the sender's lobby readiness flag.

#### `public bool IsReady` _(Field)_

Desired lobby-ready state.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct StartRoomLoadingRequestMsg : INetworkMessage`

Client-to-server request asking the room to enter `RoomState.Loading`.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct ClientLoadedNoticeMsg : INetworkMessage`

Client-to-server notice confirming local scene/world loading completed for the barrier.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct QueryRoomsRequestMsg : INetworkMessage`

Client-to-server request querying active rooms on the server.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

### `public struct QueryRoomsResponseMsg : INetworkMessage`

Server-to-client response containing active room summaries.

#### `public List<RoomSummary> Rooms` _(Field)_

List of room summaries returned by the server.

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

---
