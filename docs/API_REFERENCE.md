# API Reference — `com.siphome.net-session`

_Auto-generated from C# signatures and XML documentation comments in `Runtime/`._

## Table of Contents

- [`Siphome.NetSession.Core`](#siphomenetsessioncore)
  - [`public readonly struct PlayerId`](#public-readonly-struct-playerid)
  - [`public readonly struct RoomId`](#public-readonly-struct-roomid)
- [`Siphome.NetSession.Core.Data`](#siphomenetsessioncoredata)
  - [`public sealed class CustomDataContainer`](#public-sealed-class-customdatacontainer)
  - [`public interface ICustomDataContainer`](#public-interface-icustomdatacontainer)
- [`Siphome.NetSession.Core.Messaging`](#siphomenetsessioncoremessaging)
  - [`public interface INetworkMessage`](#public-interface-inetworkmessage)
  - [`public delegate void ClientMessageHandler<T>(in T message) where T : INetworkMessage, new()`](#public-delegate-void-clientmessagehandlertin-t-message-where-t-inetworkmessage-new-delegate)
  - [`public delegate void ServerSessionMessageHandler<T>(PlayerId senderId, in T message) where T : INetworkMessage, new()`](#public-delegate-void-serversessionmessagehandlertplayerid-senderid-in-t-message-where-t-inetworkmessage-new-delegate)
  - [`public delegate void ServerRoomMessageHandler<T>(IRoomInstance room, PlayerId senderId, in T message) where T : INetworkMessage, new()`](#public-delegate-void-serverroommessagehandlertiroominstance-room-playerid-senderid-in-t-message-where-t-inetworkmessage-new-delegate)
  - [`public interface INetworkMessageBus`](#public-interface-inetworkmessagebus)
  - [`public interface IPacketReader`](#public-interface-ipacketreader)
  - [`public interface IPacketTransport`](#public-interface-ipackettransport)
  - [`public interface IPacketWriter`](#public-interface-ipacketwriter)
  - [`public sealed class MessageRegistry`](#public-sealed-class-messageregistry)
  - [`public sealed class NetworkMessageBus`](#public-sealed-class-networkmessagebus)
  - [`public sealed class NetworkPingMonitor`](#public-sealed-class-networkpingmonitor)
  - [`public enum PacketDelivery`](#public-enum-packetdelivery)
- [`Siphome.NetSession.Core.Rooms`](#siphomenetsessioncorerooms)
  - [`public interface IRoomInstance`](#public-interface-iroominstance)
  - [`public interface IRoomLifecycle`](#public-interface-iroomlifecycle)
  - [`public interface IRoomObjectContainer`](#public-interface-iroomobjectcontainer)
  - [`public interface IRoomService`](#public-interface-iroomservice)
  - [`public interface IRoomTickable`](#public-interface-iroomtickable)
  - [`public interface ISessionPlayer`](#public-interface-isessionplayer)
  - [`public sealed class RoomConfig`](#public-sealed-class-roomconfig)
  - [`public sealed class RoomInstance`](#public-sealed-class-roominstance)
  - [`public sealed class RoomManager`](#public-sealed-class-roommanager)
  - [`public sealed class RoomObjectContainer`](#public-sealed-class-roomobjectcontainer)
  - [`public enum RoomState`](#public-enum-roomstate)
  - [`public sealed class RoomStateMachine`](#public-sealed-class-roomstatemachine)
  - [`public sealed class SessionPlayer`](#public-sealed-class-sessionplayer)
- [`Siphome.NetSession.Core.Session`](#siphomenetsessioncoresession)
  - [`public interface ILobbyProvider`](#public-interface-ilobbyprovider)
  - [`public interface INetworkSession`](#public-interface-inetworksession)
  - [`public readonly struct LobbyOperationResult`](#public-readonly-struct-lobbyoperationresult)
  - [`public readonly struct RoomSummary`](#public-readonly-struct-roomsummary)
  - [`public sealed class ServerLaunchConfig`](#public-sealed-class-serverlaunchconfig)
  - [`public sealed class SessionHostConfig`](#public-sealed-class-sessionhostconfig)
  - [`public sealed class SessionServerConfig`](#public-sealed-class-sessionserverconfig)
  - [`public sealed class SessionClientConfig`](#public-sealed-class-sessionclientconfig)
  - [`public enum SessionConnectionState`](#public-enum-sessionconnectionstate)
  - [`public enum SessionRole`](#public-enum-sessionrole)
- [`Siphome.NetSession.NgoAdapter`](#siphomenetsessionngoadapter)
  - [`public sealed class LocalDirectLobbyProvider`](#public-sealed-class-localdirectlobbyprovider)
  - [`public sealed class NgoNetworkSession`](#public-sealed-class-ngonetworksession)
  - [`public sealed class NgoPacketReader`](#public-sealed-class-ngopacketreader)
  - [`public sealed class NgoPacketTransport`](#public-sealed-class-ngopackettransport)
  - [`public sealed class NgoPacketWriter`](#public-sealed-class-ngopacketwriter)
- [`Siphome.NetSession.NgoAdapter.Protocol`](#siphomenetsessionngoadapterprotocol)
  - [`public sealed class ClientRoomPlayerInfo`](#public-sealed-class-clientroomplayerinfo)
  - [`public sealed class ClientRoomView`](#public-sealed-class-clientroomview)
  - [`public sealed class RoomProtocolController`](#public-sealed-class-roomprotocolcontroller)
  - [`public struct CreateRoomRequestMsg`](#public-struct-createroomrequestmsg)
  - [`public struct JoinRoomRequestMsg`](#public-struct-joinroomrequestmsg)
  - [`public struct LeaveRoomRequestMsg`](#public-struct-leaveroomrequestmsg)
  - [`public struct RoomJoinedResponseMsg`](#public-struct-roomjoinedresponsemsg)
  - [`public struct RoomStateChangedMsg`](#public-struct-roomstatechangedmsg)
  - [`public struct RoomPlayerSnapshotMsg`](#public-struct-roomplayersnapshotmsg)
  - [`public struct RoomPlayerRemovedMsg`](#public-struct-roomplayerremovedmsg)
  - [`public struct SetLobbyReadyRequestMsg`](#public-struct-setlobbyreadyrequestmsg)
  - [`public struct StartRoomLoadingRequestMsg`](#public-struct-startroomloadingrequestmsg)
  - [`public struct ClientLoadedNoticeMsg`](#public-struct-clientloadednoticemsg)
  - [`public struct QueryRoomsRequestMsg`](#public-struct-queryroomsrequestmsg)
  - [`public struct QueryRoomsResponseMsg`](#public-struct-queryroomsresponsemsg)

---

## Siphome.NetSession.Core

_Defined in `Runtime/Core/Identifiers/PlayerId.cs`_

### `public readonly struct PlayerId`

- **Inherits / Implements:** `IEquatable<PlayerId>`

Immutable identifier representing a connected player or transport client.

**Fields & Constants**

#### `public static readonly PlayerId Invalid = default` _(Field)_

Sentinel value representing an unassigned or invalid player identifier.

- **Type:** `PlayerId`

#### `public ulong Value` _(Field)_

Gets the underlying raw transport client identifier.

- **Type:** `ulong`

**Properties**

#### `public bool IsValid { get; }` _(Property)_

Gets a value indicating whether this identifier refers to a valid player.

- **Type:** `bool`

**Methods**

#### `public static PlayerId FromClientId(ulong clientId)` _(Method)_

Creates a `PlayerId` from a raw transport client identifier.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `clientId` | `ulong` | - | Raw client identifier (e.g. NGO ClientId, including 0 for Host). |

- **Returns:** `PlayerId` — Valid `PlayerId` wrapping `clientId`.

#### `public bool TryGetValue(out ulong clientId)` _(Method)_

Attempts to retrieve the raw client identifier without throwing if invalid.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `clientId` | `out ulong` | - | Outputs the raw client identifier when valid. |

- **Returns:** `bool` — True if valid; otherwise false.

#### `public bool Equals(PlayerId other)` _(Method)_

Determines whether this identifier equals another `PlayerId`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `other` | `PlayerId` | - | Identifier to compare against. |

- **Returns:** `bool` — True if both identifiers are equal.

#### `public override bool Equals(object obj)` _(Method)_

Determines whether this identifier equals an arbitrary object.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `obj` | `object` | - | Object to compare against. |

- **Returns:** `bool` — True if `obj` is an equal `PlayerId`.

#### `public override int GetHashCode()` _(Method)_

Returns a hash code for this player identifier.

- **Returns:** `int` — 32-bit hash code.

#### `public override string ToString()` _(Method)_

Returns a human-readable representation of this identifier.

- **Returns:** `string` — Formatted identifier string.

**Operators**

#### `public static bool operator ==(PlayerId left, PlayerId right)` _(Operator)_

Checks equality between two `PlayerId` values.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `left` | `PlayerId` | - | Left operand. |
| `right` | `PlayerId` | - | Right operand. |

#### `public static bool operator !=(PlayerId left, PlayerId right)` _(Operator)_

Checks inequality between two `PlayerId` values.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `left` | `PlayerId` | - | Left operand. |
| `right` | `PlayerId` | - | Right operand. |

---

_Defined in `Runtime/Core/Identifiers/RoomId.cs`_

### `public readonly struct RoomId`

- **Inherits / Implements:** `IEquatable<RoomId>`

Immutable identifier representing a room instance on a server or host.

**Fields & Constants**

#### `public static readonly RoomId Invalid = default` _(Field)_

Sentinel value representing an unassigned or invalid room identifier.

- **Type:** `RoomId`

**Properties**

#### `public uint Value { get; }` _(Property)_

Gets the underlying numeric room identifier (0 indicates invalid).

- **Type:** `uint`

#### `public bool IsValid { get; }` _(Property)_

Gets a value indicating whether this identifier refers to a valid room.

- **Type:** `bool`

**Constructors**

#### `public RoomId(uint value)` _(Constructor)_

Initializes a new `RoomId`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `uint` | - | Non-zero numeric room identifier. |

**Methods**

#### `public bool Equals(RoomId other)` _(Method)_

Determines whether this identifier equals another `RoomId`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `other` | `RoomId` | - | Identifier to compare against. |

- **Returns:** `bool` — True if equal.

#### `public override bool Equals(object obj)` _(Method)_

Determines whether this identifier equals an arbitrary object.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `obj` | `object` | - | Object to compare against. |

- **Returns:** `bool` — True if `obj` is an equal `RoomId`.

#### `public override int GetHashCode()` _(Method)_

Returns a hash code for this room identifier.

- **Returns:** `int` — 32-bit hash code.

#### `public override string ToString()` _(Method)_

Returns a human-readable representation of this identifier.

- **Returns:** `string` — Formatted identifier string.

**Operators**

#### `public static bool operator ==(RoomId left, RoomId right)` _(Operator)_

Checks equality between two `RoomId` values.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `left` | `RoomId` | - | Left operand. |
| `right` | `RoomId` | - | Right operand. |

#### `public static bool operator !=(RoomId left, RoomId right)` _(Operator)_

Checks inequality between two `RoomId` values.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `left` | `RoomId` | - | Left operand. |
| `right` | `RoomId` | - | Right operand. |

---

## Siphome.NetSession.Core.Data

_Defined in `Runtime/Core/Data/CustomDataContainer.cs`_

### `public sealed class CustomDataContainer`

- **Inherits / Implements:** `ICustomDataContainer`

Default `ICustomDataContainer` implementation that avoids struct boxing on repeated reads and writes.

**Constructors**

#### `public CustomDataContainer(int initialCapacity = 4)` _(Constructor)_

Initializes a new `CustomDataContainer`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `initialCapacity` | `int` | `4` | Optional initial dictionary capacity. |

**Methods**

#### `public void Set<T>(T value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `T` | - | - |

#### `public bool TryGet<T>(out T value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `out T` | - | - |

- **Returns:** `bool`

#### `public T GetOrCreate<T>(Func<T> factory)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `factory` | `Func<T>` | - | - |

- **Returns:** `T`

#### `public bool Contains<T>()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool Remove<T>()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public void Clear()` _(Method)_

_(Inherits interface/base documentation)_

---

_Defined in `Runtime/Core/Data/ICustomDataContainer.cs`_

### `public interface ICustomDataContainer`

Type-keyed container allowing rooms and players to attach arbitrary game-specific state.

**Methods**

#### `void Set<T>(T value)` _(Method)_

Stores or overwrites custom data associated with type `T`.

**Type Parameters:**
- `T`: Data type key.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `T` | - | Value to store. |

#### `bool TryGet<T>(out T value)` _(Method)_

Attempts to retrieve custom data associated with type `T`.

**Type Parameters:**
- `T`: Data type key.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `out T` | - | Outputs the stored value if found; otherwise default. |

- **Returns:** `bool` — True if data of type `T` is present.

#### `T GetOrCreate<T>(Func<T> factory)` _(Method)_

Retrieves custom data of type `T`, creating and storing it via `factory` if absent.

**Type Parameters:**
- `T`: Data type key.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `factory` | `Func<T>` | - | Factory invoked only when the key is missing. |

- **Returns:** `T` — Existing or newly created value.

#### `bool Contains<T>()` _(Method)_

Checks whether custom data of type `T` is stored.

**Type Parameters:**
- `T`: Data type key.

- **Returns:** `bool` — True if present; otherwise false.

#### `bool Remove<T>()` _(Method)_

Removes custom data associated with type `T`.

**Type Parameters:**
- `T`: Data type key.

- **Returns:** `bool` — True if an entry existed and was removed.

#### `void Clear()` _(Method)_

Removes all stored custom data entries.

---

## Siphome.NetSession.Core.Messaging

_Defined in `Runtime/Core/Messaging/INetworkMessage.cs`_

### `public interface INetworkMessage`

Contract for strongly-typed binary messages (prefer `struct` implementations for zero-GC dispatch).

**Methods**

#### `void Serialize(IPacketWriter writer)` _(Method)_

Serializes this message's payload into `writer`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | Target packet writer. |

#### `void Deserialize(IPacketReader reader)` _(Method)_

Deserializes this message's payload from `reader`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | Source packet reader. |

---

_Defined in `Runtime/Core/Messaging/INetworkMessageBus.cs`_

#### `public delegate void ClientMessageHandler<T>(in T message) where T : INetworkMessage, new()` _(Delegate)_

Delegate invoked on a client when a typed message arrives from the server.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `message` | `in T` | - | Deserialized message payload. |

---

_Defined in `Runtime/Core/Messaging/INetworkMessageBus.cs`_

#### `public delegate void ServerSessionMessageHandler<T>(PlayerId senderId, in T message) where T : INetworkMessage, new()` _(Delegate)_

Delegate invoked on the server for session-level messages not scoped to a specific room.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `senderId` | `PlayerId` | - | Originating client identifier. |
| `message` | `in T` | - | Deserialized message payload. |

---

_Defined in `Runtime/Core/Messaging/INetworkMessageBus.cs`_

#### `public delegate void ServerRoomMessageHandler<T>(IRoomInstance room, PlayerId senderId, in T message) where T : INetworkMessage, new()` _(Delegate)_

Delegate invoked on the server for room-scoped messages routed to the sender's current room.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `room` | `IRoomInstance` | - | Room currently occupied by `senderId`. |
| `senderId` | `PlayerId` | - | Originating client identifier. |
| `message` | `in T` | - | Deserialized message payload. |

---

_Defined in `Runtime/Core/Messaging/INetworkMessageBus.cs`_

### `public interface INetworkMessageBus`

Strongly-typed, zero-allocation binary message bus for Client-to-Server commands and Server-to-Client snapshots.

**Properties**

#### `MessageRegistry Registry { get; }` _(Property)_

Gets the message type registry used by this bus.

- **Type:** `MessageRegistry`

**Methods**

#### `void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

Sends a typed message from the local client to the server.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `message` | `in T` | - | Message payload. |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | Transport delivery guarantee. |

#### `void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

Sends a typed message from the server to a specific player.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | - | Destination player identifier. |
| `message` | `in T` | - | Message payload. |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | Transport delivery guarantee. |

#### `void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default) where T : INetworkMessage, new()` _(Method)_

Broadcasts a typed message from the server only to players inside `roomId`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Target room identifier. |
| `message` | `in T` | - | Message payload. |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | Transport delivery guarantee. |
| `excludePlayerId` | `PlayerId` | `default` | Optional player identifier to exclude from the broadcast. |

#### `void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a client-side handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | - | Callback invoked on arrival. |

#### `void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a client-side handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | - | Previously registered callback. |

#### `void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a server-side session-level handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | - | Callback invoked on arrival. |

#### `void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a server-side session-level handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | - | Previously registered callback. |

#### `void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Subscribes a server-side room-routed handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | - | Callback invoked only when the sender belongs to an active room. |

#### `void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

Unsubscribes a server-side room-routed handler for `T`.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | - | Previously registered callback. |

---

_Defined in `Runtime/Core/Messaging/IPacketReader.cs`_

### `public interface IPacketReader`

Zero-allocation binary packet reader abstraction implemented by transport adapters.

**Properties**

#### `int RemainingBytes { get; }` _(Property)_

Gets the number of unread bytes remaining in the current packet.

- **Type:** `int`

**Methods**

#### `byte ReadByte()` _(Method)_

Reads a single unsigned byte.

- **Returns:** `byte` — Read byte.

#### `bool ReadBool()` _(Method)_

Reads a boolean value.

- **Returns:** `bool` — Read boolean.

#### `short ReadInt16()` _(Method)_

Reads a 16-bit signed integer.

- **Returns:** `short` — Read value.

#### `ushort ReadUInt16()` _(Method)_

Reads a 16-bit unsigned integer.

- **Returns:** `ushort` — Read value.

#### `int ReadInt32()` _(Method)_

Reads a 32-bit signed integer.

- **Returns:** `int` — Read value.

#### `uint ReadUInt32()` _(Method)_

Reads a 32-bit unsigned integer.

- **Returns:** `uint` — Read value.

#### `long ReadInt64()` _(Method)_

Reads a 64-bit signed integer.

- **Returns:** `long` — Read value.

#### `ulong ReadUInt64()` _(Method)_

Reads a 64-bit unsigned integer.

- **Returns:** `ulong` — Read value.

#### `float ReadSingle()` _(Method)_

Reads a 32-bit IEEE 754 floating-point value.

- **Returns:** `float` — Read value.

#### `double ReadDouble()` _(Method)_

Reads a 64-bit IEEE 754 floating-point value.

- **Returns:** `double` — Read value.

#### `string ReadString()` _(Method)_

Reads a length-prefixed UTF-8 string.

- **Returns:** `string` — Decoded string.

#### `int ReadBytes(Span<byte> destination)` _(Method)_

Reads a length-prefixed byte sequence into `destination`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<byte>` | - | Caller-owned destination span. |

- **Returns:** `int` — Number of bytes written into `destination`.

---

_Defined in `Runtime/Core/Messaging/IPacketTransport.cs`_

### `public interface IPacketTransport`

Low-level packet transport sink bridging `INetworkMessageBus` to NGO or in-memory test loopback.

**Methods**

#### `IPacketWriter BeginWrite(uint messageId)` _(Method)_

Begins writing an outbound packet, returning a reusable writer already positioned after the `messageId` header.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `messageId` | `uint` | - | Unique registered message identifier. |

- **Returns:** `IPacketWriter` — Reusable packet writer.

#### `void EndWriteToServer(PacketDelivery delivery)` _(Method)_

Sends the packet prepared via `BeginWrite` from the local client to the server.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `delivery` | `PacketDelivery` | - | Delivery guarantee. |

#### `void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)` _(Method)_

Sends the packet prepared via `BeginWrite` from the server to a specific player.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | - | Target client identifier. |
| `delivery` | `PacketDelivery` | - | Delivery guarantee. |

#### `void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)` _(Method)_

Broadcasts the packet prepared via `BeginWrite` from the server to all players in `roomId`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Target room identifier. |
| `delivery` | `PacketDelivery` | - | Delivery guarantee. |
| `excludePlayerId` | `PlayerId` | `default` | Optional player identifier to exclude (or `PlayerId.Invalid` for none). |

**Events**

#### `event Action<uint, IPacketReader> OnClientPacketReceived` _(Event)_

Raised on the client when a packet arrives from the server as (messageId, reader).

- **Type:** `Action<uint, IPacketReader>`

#### `event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived` _(Event)_

Raised on the server when a packet arrives from a client as (senderId, messageId, reader).

- **Type:** `Action<PlayerId, uint, IPacketReader>`

---

_Defined in `Runtime/Core/Messaging/IPacketWriter.cs`_

### `public interface IPacketWriter`

Zero-allocation binary packet writer abstraction implemented by transport adapters.

**Properties**

#### `int Length { get; }` _(Property)_

Gets the number of bytes written so far into the current packet.

- **Type:** `int`

**Methods**

#### `void WriteByte(byte value)` _(Method)_

Writes a single unsigned byte.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `byte` | - | Byte value. |

#### `void WriteBool(bool value)` _(Method)_

Writes a boolean value.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `bool` | - | Boolean value. |

#### `void WriteInt16(short value)` _(Method)_

Writes a 16-bit signed integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `short` | - | Value to write. |

#### `void WriteUInt16(ushort value)` _(Method)_

Writes a 16-bit unsigned integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `ushort` | - | Value to write. |

#### `void WriteInt32(int value)` _(Method)_

Writes a 32-bit signed integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `int` | - | Value to write. |

#### `void WriteUInt32(uint value)` _(Method)_

Writes a 32-bit unsigned integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `uint` | - | Value to write. |

#### `void WriteInt64(long value)` _(Method)_

Writes a 64-bit signed integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `long` | - | Value to write. |

#### `void WriteUInt64(ulong value)` _(Method)_

Writes a 64-bit unsigned integer.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `ulong` | - | Value to write. |

#### `void WriteSingle(float value)` _(Method)_

Writes a 32-bit IEEE 754 floating-point value.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `float` | - | Value to write. |

#### `void WriteDouble(double value)` _(Method)_

Writes a 64-bit IEEE 754 floating-point value.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `double` | - | Value to write. |

#### `void WriteString(string value)` _(Method)_

Writes a length-prefixed UTF-8 string (or null marker if null).

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `string` | - | String to write. |

#### `void WriteBytes(ReadOnlySpan<byte> source)` _(Method)_

Writes raw bytes from `source` prefixed by their length.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `source` | `ReadOnlySpan<byte>` | - | Source byte span. |

---

_Defined in `Runtime/Core/Messaging/MessageRegistry.cs`_

### `public sealed class MessageRegistry`

Instance-based deterministic registry mapping `INetworkMessage` types to 32-bit wire identifiers.

**Properties**

#### `public int Count { get; }` _(Property)_

Gets the number of registered message types.

- **Type:** `int`

**Constructors**

#### `public MessageRegistry(int initialCapacity = 32)` _(Constructor)_

Initializes a new `MessageRegistry`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `initialCapacity` | `int` | `32` | Initial capacity for registered message types. |

**Methods**

#### `public uint Register<T>() where T : INetworkMessage, new()` _(Method)_

Registers message type `T` using a deterministic FNV-1a hash of its full type name.

**Type Parameters:**
- `T`: Message type.

- **Returns:** `uint` — Assigned 32-bit message identifier.

#### `public void Register<T>(uint messageId) where T : INetworkMessage, new()` _(Method)_

Registers message type `T` with an explicit wire identifier.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `messageId` | `uint` | - | Explicit non-zero wire identifier. |

#### `public bool TryGetMessageId<T>(out uint messageId) where T : INetworkMessage, new()` _(Method)_

Attempts to resolve the wire identifier for `T` in O(1) time with zero allocations.

**Type Parameters:**
- `T`: Message type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `messageId` | `out uint` | - | Outputs the registered identifier. |

- **Returns:** `bool` — True if registered; otherwise false.

#### `public bool IsRegistered<T>() where T : INetworkMessage, new()` _(Method)_

Checks whether `T` is registered.

**Type Parameters:**
- `T`: Message type.

- **Returns:** `bool` — True if registered; otherwise false.

---

_Defined in `Runtime/Core/Messaging/NetworkMessageBus.cs`_

### `public sealed class NetworkMessageBus`

- **Inherits / Implements:** `INetworkMessageBus`, `IDisposable`

Instance-based, zero-allocation binary message bus routing packets between `IPacketTransport` and typed handlers.

**Properties**

#### `public MessageRegistry Registry { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `MessageRegistry`

**Constructors**

#### `public NetworkMessageBus(IPacketTransport transport, IRoomService roomService, MessageRegistry registry = null)` _(Constructor)_

Initializes a new `NetworkMessageBus` bound to `transport` and `roomService`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `transport` | `IPacketTransport` | - | Underlying binary packet transport. |
| `roomService` | `IRoomService` | - | Room router used to resolve sender rooms on server-side room handlers. |
| `registry` | `MessageRegistry` | `null` | Optional pre-populated message registry. |

**Methods**

#### `public void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `message` | `in T` | - | - |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | - |

#### `public void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | - | - |
| `message` | `in T` | - | - |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | - |

#### `public void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | - |
| `message` | `in T` | - | - |
| `delivery` | `PacketDelivery` | `PacketDelivery.ReliableSequenced` | - |
| `excludePlayerId` | `PlayerId` | `default` | - |

#### `public void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | - | - |

#### `public void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ClientMessageHandler<T>` | - | - |

#### `public void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | - | - |

#### `public void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerSessionMessageHandler<T>` | - | - |

#### `public void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | - | - |

#### `public void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `handler` | `ServerRoomMessageHandler<T>` | - | - |

#### `public void Dispose()` _(Method)_

Detaches transport listeners and clears all registered handler slots.

---

_Defined in `Runtime/Core/Messaging/NetworkPingMonitor.cs`_

### `public sealed class NetworkPingMonitor`

- **Inherits / Implements:** `IDisposable`

Zero-allocation client-to-server RTT (ping) monitor operating over `INetworkMessageBus`.

**Properties**

#### `public bool HasValidPing { get; private set; }` _(Property)_

Gets a value indicating whether at least one valid RTT sample has been measured.

- **Type:** `bool`

#### `public int CurrentPingMs { get; private set; }` _(Property)_

Gets the smoothed round-trip time in milliseconds, or -1 if unavailable.

- **Type:** `int`

**Constructors**

#### `public NetworkPingMonitor(INetworkMessageBus messageBus, float probeIntervalSeconds = DefaultProbeIntervalSeconds)` _(Constructor)_

Initializes a new `NetworkPingMonitor` bound to `messageBus`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `messageBus` | `INetworkMessageBus` | - | Message bus used to send and receive ping probes. |
| `probeIntervalSeconds` | `float` | `DefaultProbeIntervalSeconds` | Interval between automatic client probes in seconds. |

**Methods**

#### `public void Tick(float deltaTime, bool isClientActive)` _(Method)_

Advances probe scheduling when running as a connected pure client.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed time step in seconds. |
| `isClientActive` | `bool` | - | True only when the session is a connected pure client. |

#### `public void SendPingNow()` _(Method)_

Immediately transmits an unreliable ping probe to the server.

#### `public void Reset()` _(Method)_

Clears cached ping state (e.g. on disconnect).

#### `public void Dispose()` _(Method)_

Detaches message handlers from the bus.

**Events**

#### `public event Action<int> OnPingUpdated` _(Event)_

Raised when `CurrentPingMs` changes on a client.

- **Type:** `Action<int>`

---

_Defined in `Runtime/Core/Messaging/PacketDelivery.cs`_

### `public enum PacketDelivery`

Transport delivery guarantees abstracting NGO delivery modes.

- `Unreliable = 0` — Unreliable, unordered delivery (best for high-frequency state snapshots).
- `UnreliableSequenced = 1` — Unreliable delivery dropping stale out-of-order packets.
- `Reliable = 2` — Reliable delivery without ordering guarantees.
- `ReliableSequenced = 3` — Reliable and strictly ordered delivery (best for commands and lifecycle events).

---

## Siphome.NetSession.Core.Rooms

_Defined in `Runtime/Core/Rooms/IRoomInstance.cs`_

### `public interface IRoomInstance`

Represents a single isolated room with its own players, state machine, custom data, and scoped objects.

**Properties**

#### `RoomId Id { get; }` _(Property)_

Gets the unique identifier of this room.

- **Type:** `RoomId`

#### `RoomConfig Config { get; }` _(Property)_

Gets the configuration used to create this room.

- **Type:** `RoomConfig`

#### `RoomState State { get; }` _(Property)_

Gets the current lifecycle state of this room.

- **Type:** `RoomState`

#### `float StateElapsedTime { get; }` _(Property)_

Gets the elapsed time in seconds since entering the current `State`.

- **Type:** `float`

#### `PlayerId HostPlayerId { get; }` _(Property)_

Gets the host player identifier, or `PlayerId.Invalid` on a dedicated server with no host player.

- **Type:** `PlayerId`

#### `int PlayerCount { get; }` _(Property)_

Gets the number of players currently inside this room.

- **Type:** `int`

#### `ICustomDataContainer CustomData { get; }` _(Property)_

Gets the per-room custom data container for game-specific metadata or state.

- **Type:** `ICustomDataContainer`

#### `IRoomObjectContainer Objects { get; }` _(Property)_

Gets the isolated object scope belonging exclusively to this room.

- **Type:** `IRoomObjectContainer`

**Methods**

#### `bool ContainsPlayer(PlayerId playerId)` _(Method)_

Checks whether `playerId` is currently in this room.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player identifier. |

- **Returns:** `bool` — True if present; otherwise false.

#### `bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player)` _(Method)_

Attempts to retrieve the read-only player view for `playerId`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player identifier. |
| `player` | `out ISessionPlayer` | - | Outputs the player if present. |

- **Returns:** `bool` — True if found; otherwise false.

#### `int GetPlayerIds(Span<PlayerId> destination)` _(Method)_

Copies all active player identifiers in this room into `destination` without allocations.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<PlayerId>` | - | Caller-owned buffer. |

- **Returns:** `int` — Number of player identifiers written.

#### `bool AreAllPlayersLobbyReady()` _(Method)_

Checks whether all players in this room have marked lobby-ready.

- **Returns:** `bool` — True if at least one player is present and every player is lobby-ready.

#### `bool OpenLobby()` _(Method)_

Opens the room from `RoomState.Idle` to `RoomState.Lobby`.

- **Returns:** `bool` — True if transitioned.

#### `bool SetPlayerLobbyReady(PlayerId playerId, bool isReady)` _(Method)_

Updates a player's lobby readiness flag while in `RoomState.Lobby`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Target player identifier. |
| `isReady` | `bool` | - | New lobby-ready state. |

- **Returns:** `bool` — True if updated; otherwise false.

#### `bool BeginLoading()` _(Method)_

Transitions from `RoomState.Lobby` to `RoomState.Loading` and arms the readiness barrier.

- **Returns:** `bool` — True if transitioned.

#### `bool MarkPlayerLoaded(PlayerId playerId)` _(Method)_

Reports that `playerId` has finished loading. Transitions to `RoomState.InGame` once all players report.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player identifier. |

- **Returns:** `bool` — True if accepted by the loading barrier.

#### `bool ForceCompleteLoading()` _(Method)_

Forces the loading barrier to complete immediately and enters `RoomState.InGame`.

- **Returns:** `bool` — True if forced from `RoomState.Loading`.

#### `bool EndGame()` _(Method)_

Transitions from `RoomState.InGame` to `RoomState.PostGame`.

- **Returns:** `bool` — True if transitioned.

#### `bool ReturnToLobby()` _(Method)_

Transitions from `RoomState.PostGame` back to `RoomState.Lobby` and resets readiness flags.

- **Returns:** `bool` — True if transitioned.

#### `void ResetToIdle()` _(Method)_

Resets the room back to `RoomState.Idle` and clears readiness flags.

**Events**

#### `event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised whenever the room transitions between states as (previousState, nextState).

- **Type:** `Action<RoomState, RoomState>`

#### `event Action<ISessionPlayer> OnPlayerJoined` _(Event)_

Raised when a player joins this room.

- **Type:** `Action<ISessionPlayer>`

#### `event Action<ISessionPlayer> OnPlayerLeft` _(Event)_

Raised when a player leaves or is removed from this room.

- **Type:** `Action<ISessionPlayer>`

---

_Defined in `Runtime/Core/Rooms/IRoomLifecycle.cs`_

### `public interface IRoomLifecycle`

Optional lifecycle callbacks invoked when an object is attached to or detached from a room scope.

**Methods**

#### `void OnAttached(IRoomInstance room)` _(Method)_

Called when the object is registered inside `room`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `room` | `IRoomInstance` | - | Owning room instance. |

#### `void OnDetached()` _(Method)_

Called when the object is removed from its room or when the room is disposed.

---

_Defined in `Runtime/Core/Rooms/IRoomObjectContainer.cs`_

### `public interface IRoomObjectContainer`

Isolated per-room registry managing lifecycle, ticking, and disposal of simulation worlds and objects.

**Properties**

#### `int Count { get; }` _(Property)_

Gets the number of registered type bindings in this room.

- **Type:** `int`

**Methods**

#### `void Register<T>(T instance) where T : class` _(Method)_

Registers an object instance under type `T` within this room.

**Type Parameters:**
- `T`: Service or object key type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `instance` | `T` | - | Instance to bind to this room. |

#### `bool TryGet<T>(out T instance) where T : class` _(Method)_

Attempts to retrieve a registered room object of type `T`.

**Type Parameters:**
- `T`: Service or object key type.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `instance` | `out T` | - | Outputs the instance if registered. |

- **Returns:** `bool` — True if found; otherwise false.

#### `T GetRequired<T>() where T : class` _(Method)_

Retrieves a registered room object of type `T` or throws if missing.

**Type Parameters:**
- `T`: Service or object key type.

- **Returns:** `T` — Registered instance.

#### `bool Contains<T>() where T : class` _(Method)_

Checks whether an object is registered under type `T`.

**Type Parameters:**
- `T`: Service or object key type.

- **Returns:** `bool` — True if registered.

#### `bool Remove<T>() where T : class` _(Method)_

Unregisters the binding for `T` and detaches/disposes the object if no other keys reference it.

**Type Parameters:**
- `T`: Service or object key type.

- **Returns:** `bool` — True if removed; otherwise false.

#### `void Clear()` _(Method)_

Detaches and disposes all registered objects in this room.

---

_Defined in `Runtime/Core/Rooms/IRoomService.cs`_

### `public interface IRoomService`

Multi-room coordinator managing room creation, destruction, player-to-room routing, and per-room ticks.

**Properties**

#### `int RoomCount { get; }` _(Property)_

Gets the number of currently active rooms.

- **Type:** `int`

**Methods**

#### `IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default)` _(Method)_

Creates a new isolated room with the specified configuration.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `RoomConfig` | - | Room settings. |
| `hostPlayerId` | `PlayerId` | `default` | Optional host player identifier, or `PlayerId.Invalid`. |

- **Returns:** `IRoomInstance` — Created room instance.

#### `bool DestroyRoom(RoomId roomId)` _(Method)_

Removes all remaining players from `roomId` and disposes the room.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Room identifier. |

- **Returns:** `bool` — True if the room existed and was destroyed.

#### `bool TryGetRoom(RoomId roomId, out IRoomInstance room)` _(Method)_

Attempts to retrieve a room by its identifier.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Room identifier. |
| `room` | `out IRoomInstance` | - | Outputs the room if found. |

- **Returns:** `bool` — True if found; otherwise false.

#### `bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room)` _(Method)_

Routes a player identifier to the room they currently occupy in O(1) time.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player identifier. |
| `room` | `out IRoomInstance` | - | Outputs the player's current room if found. |

- **Returns:** `bool` — True if the player belongs to an active room.

#### `bool TryJoinRoom(RoomId roomId, SessionPlayer player)` _(Method)_

Attempts to place `player` into `roomId`.
Fails if the player is already inside another room or if the target room rejects entry.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Target room identifier. |
| `player` | `SessionPlayer` | - | Player to admit. |

- **Returns:** `bool` — True if joined successfully.

#### `bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId)` _(Method)_

Removes `playerId` from whichever room they currently occupy.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player identifier. |
| `leftRoomId` | `out RoomId` | - | Outputs the room identifier the player was removed from. |

- **Returns:** `bool` — True if the player was in a room and removed.

#### `int GetRoomIds(Span<RoomId> destination)` _(Method)_

Copies all active room identifiers into `destination` without allocations.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<RoomId>` | - | Caller-owned buffer. |

- **Returns:** `int` — Number of room identifiers written.

#### `void TickAll(float deltaTime)` _(Method)_

Advances all active rooms by `deltaTime` seconds.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed time step in seconds. |

**Events**

#### `event Action<IRoomInstance> OnRoomCreated` _(Event)_

Raised after a new room is created.

- **Type:** `Action<IRoomInstance>`

#### `event Action<IRoomInstance> OnRoomDestroyed` _(Event)_

Raised right before a room is destroyed and disposed.

- **Type:** `Action<IRoomInstance>`

#### `event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom` _(Event)_

Raised after a player joins a room as (room, player).

- **Type:** `Action<IRoomInstance, ISessionPlayer>`

#### `event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom` _(Event)_

Raised after a player leaves a room as (room, player).

- **Type:** `Action<IRoomInstance, ISessionPlayer>`

---

_Defined in `Runtime/Core/Rooms/IRoomTickable.cs`_

### `public interface IRoomTickable`

Implemented by room-scoped objects or simulation worlds that update during their owning room's tick.

**Methods**

#### `void Tick(float deltaTime)` _(Method)_

Advances this object's simulation state by `deltaTime` seconds.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed simulation step in seconds. |

---

_Defined in `Runtime/Core/Rooms/ISessionPlayer.cs`_

### `public interface ISessionPlayer`

Read-only view of a player participating in a network session and room.

**Properties**

#### `PlayerId Id { get; }` _(Property)_

Gets the unique transport-backed identifier of this player.

- **Type:** `PlayerId`

#### `string DisplayName { get; }` _(Property)_

Gets the player's display name.

- **Type:** `string`

#### `bool IsHost { get; }` _(Property)_

Gets a value indicating whether this player is the current host of the room.

- **Type:** `bool`

#### `bool IsLobbyReady { get; }` _(Property)_

Gets a value indicating whether this player marked ready in the lobby.

- **Type:** `bool`

#### `bool IsLoaded { get; }` _(Property)_

Gets a value indicating whether this player has passed the current loading barrier.

- **Type:** `bool`

#### `ICustomDataContainer CustomData { get; }` _(Property)_

Gets the per-player custom data container for game-specific state.

- **Type:** `ICustomDataContainer`

---

_Defined in `Runtime/Core/Rooms/RoomConfig.cs`_

### `public sealed class RoomConfig`

Immutable configuration parameters used when creating a room instance.

**Properties**

#### `public string Name { get; }` _(Property)_

Gets the human-readable room name.

- **Type:** `string`

#### `public int MaxPlayers { get; }` _(Property)_

Gets the maximum number of concurrent players allowed in the room.

- **Type:** `int`

#### `public bool AllowJoinInProgress { get; }` _(Property)_

Gets a value indicating whether players are allowed to join while the room is already in `RoomState.InGame`.

- **Type:** `bool`

**Constructors**

#### `public RoomConfig(string name, int maxPlayers, bool allowJoinInProgress = false)` _(Constructor)_

Initializes a new `RoomConfig`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `name` | `string` | - | Room display name. |
| `maxPlayers` | `int` | - | Maximum player capacity (must be at least 1). |
| `allowJoinInProgress` | `bool` | `false` | True to allow joining mid-match; false to allow joining only in Lobby. |

---

_Defined in `Runtime/Core/Rooms/RoomInstance.cs`_

### `public sealed class RoomInstance`

- **Inherits / Implements:** `IRoomInstance`, `IDisposable`

Concrete isolated room simulation unit holding player roster, state machine, custom data, and scoped objects.

**Properties**

#### `public RoomId Id { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `RoomId`

#### `public RoomConfig Config { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `RoomConfig`

#### `public RoomState State { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `RoomState`

#### `public float StateElapsedTime { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `float`

#### `public PlayerId HostPlayerId { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `PlayerId`

#### `public int PlayerCount { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

#### `public ICustomDataContainer CustomData { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `ICustomDataContainer`

#### `public IRoomObjectContainer Objects { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `IRoomObjectContainer`

**Constructors**

#### `public RoomInstance(RoomId id, RoomConfig config, PlayerId hostPlayerId = default)` _(Constructor)_

Initializes a new `RoomInstance`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `RoomId` | - | Unique room identifier. |
| `config` | `RoomConfig` | - | Room configuration. |
| `hostPlayerId` | `PlayerId` | `default` | Optional host player identifier, or `PlayerId.Invalid`. |

**Methods**

#### `public bool ContainsPlayer(PlayerId playerId)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |

- **Returns:** `bool`

#### `public bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |
| `player` | `out ISessionPlayer` | - | - |

- **Returns:** `bool`

#### `public int GetPlayerIds(Span<PlayerId> destination)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<PlayerId>` | - | - |

- **Returns:** `int`

#### `public bool AreAllPlayersLobbyReady()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool CanAcceptPlayer()` _(Method)_

Checks whether a new player can currently join this room based on capacity and state rules.

- **Returns:** `bool` — True if joining is permitted.

#### `public bool OpenLobby()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool SetPlayerLobbyReady(PlayerId playerId, bool isReady)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |
| `isReady` | `bool` | - | - |

- **Returns:** `bool`

#### `public bool BeginLoading()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool MarkPlayerLoaded(PlayerId playerId)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |

- **Returns:** `bool`

#### `public bool ForceCompleteLoading()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool EndGame()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool ReturnToLobby()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public void ResetToIdle()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Tick(float deltaTime)` _(Method)_

Advances this room's state timer and ticks all `IRoomTickable` objects inside this room.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed simulation time in seconds. |

#### `public void Dispose()` _(Method)_

Disposes all room-scoped objects and clears player and custom state.

**Events**

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<RoomState, RoomState>`

#### `public event Action<ISessionPlayer> OnPlayerJoined` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<ISessionPlayer>`

#### `public event Action<ISessionPlayer> OnPlayerLeft` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<ISessionPlayer>`

#### `public event Action<ISessionPlayer, bool> OnPlayerLobbyReadyChanged` _(Event)_

Raised when a player's lobby readiness changes as (player, isReady).

- **Type:** `Action<ISessionPlayer, bool>`

#### `public event Action<ISessionPlayer> OnPlayerLoaded` _(Event)_

Raised when a player reports completion of loading during `RoomState.Loading`.

- **Type:** `Action<ISessionPlayer>`

---

_Defined in `Runtime/Core/Rooms/RoomManager.cs`_

### `public sealed class RoomManager`

- **Inherits / Implements:** `IRoomService`, `IDisposable`

Instance-based multi-room manager supporting both single-room Host and N-room Dedicated Server topologies.

**Properties**

#### `public int RoomCount { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

**Constructors**

#### `public RoomManager(int initialRoomCapacity = 8)` _(Constructor)_

Initializes a new `RoomManager`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `initialRoomCapacity` | `int` | `8` | Initial dictionary capacity for active rooms. |

**Methods**

#### `public IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `RoomConfig` | - | - |
| `hostPlayerId` | `PlayerId` | `default` | - |

- **Returns:** `IRoomInstance`

#### `public bool DestroyRoom(RoomId roomId)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | - |

- **Returns:** `bool`

#### `public bool TryGetRoom(RoomId roomId, out IRoomInstance room)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | - |
| `room` | `out IRoomInstance` | - | - |

- **Returns:** `bool`

#### `public bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |
| `room` | `out IRoomInstance` | - | - |

- **Returns:** `bool`

#### `public bool TryJoinRoom(RoomId roomId, SessionPlayer player)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | - |
| `player` | `SessionPlayer` | - | - |

- **Returns:** `bool`

#### `public bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | - |
| `leftRoomId` | `out RoomId` | - | - |

- **Returns:** `bool`

#### `public int GetRoomIds(Span<RoomId> destination)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<RoomId>` | - | - |

- **Returns:** `int`

#### `public void TickAll(float deltaTime)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | - |

#### `public void Dispose()` _(Method)_

Destroys all active rooms and disposes manager resources.

**Events**

#### `public event Action<IRoomInstance> OnRoomCreated` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<IRoomInstance>`

#### `public event Action<IRoomInstance> OnRoomDestroyed` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<IRoomInstance>`

#### `public event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<IRoomInstance, ISessionPlayer>`

#### `public event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<IRoomInstance, ISessionPlayer>`

---

_Defined in `Runtime/Core/Rooms/RoomObjectContainer.cs`_

### `public sealed class RoomObjectContainer`

- **Inherits / Implements:** `IRoomObjectContainer`, `IDisposable`

Per-room object scope supporting tick-safe registration/removal and deterministic reverse-order disposal.

**Properties**

#### `public int Count { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

**Constructors**

#### `public RoomObjectContainer(IRoomInstance ownerRoom)` _(Constructor)_

Initializes a new `RoomObjectContainer` owned by `ownerRoom`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `ownerRoom` | `IRoomInstance` | - | Owning room instance. |

**Methods**

#### `public void Register<T>(T instance) where T : class` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `instance` | `T` | - | - |

#### `public bool TryGet<T>(out T instance) where T : class` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `instance` | `out T` | - | - |

- **Returns:** `bool`

#### `public T GetRequired<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `T`

#### `public bool Contains<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public bool Remove<T>() where T : class` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public void Tick(float deltaTime)` _(Method)_

Advances all `IRoomTickable` objects registered in this room.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed simulation time in seconds. |

#### `public void Clear()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Dispose()` _(Method)_

Clears, detaches, and disposes all objects owned by this room.

---

_Defined in `Runtime/Core/Rooms/RoomState.cs`_

### `public enum RoomState`

Lifecycle states of an isolated `IRoomInstance`.

- `Idle = 0` — Room has been created or reset and is not yet open for players.
- `Lobby = 1` — Room is open in lobby phase waiting for players to join and ready up.
- `Loading = 2` — Room is waiting at the readiness barrier until all connected players finish loading.
- `InGame = 3` — Match or simulation is actively running inside this room.
- `PostGame = 4` — Match has finished and results or rematch transition are pending.

---

_Defined in `Runtime/Core/Rooms/RoomStateMachine.cs`_

### `public sealed class RoomStateMachine`

Pure C# state machine governing room lifecycle transitions and the Loading-to-InGame client readiness barrier.

**Properties**

#### `public RoomState CurrentState { get; private set; }` _(Property)_

Gets the active state of the room.

- **Type:** `RoomState`

#### `public int PendingBarrierCount { get; }` _(Property)_

Gets the number of players still awaited at the loading barrier.

- **Type:** `int`

**Constructors**

#### `public RoomStateMachine()` _(Constructor)_

Initializes a new `RoomStateMachine` starting in `RoomState.Idle`.

**Methods**

#### `public bool TryOpenLobby()` _(Method)_

Transitions from `RoomState.Idle` to `RoomState.Lobby`.

- **Returns:** `bool` — True if the transition succeeded.

#### `public bool TryBeginLoading(ReadOnlySpan<PlayerId> requiredPlayers)` _(Method)_

Transitions from `RoomState.Lobby` to `RoomState.Loading`
and initializes the readiness barrier with all `requiredPlayers`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `requiredPlayers` | `ReadOnlySpan<PlayerId>` | - | Players expected to report loaded before entering `RoomState.InGame`. |

- **Returns:** `bool` — True if the transition succeeded (requires at least one player).

#### `public bool MarkPlayerLoaded(PlayerId playerId, int remainingPlayerCount)` _(Method)_

Marks `playerId` as loaded during `RoomState.Loading`.
Automatically transitions to `RoomState.InGame` once the last awaited player reports loaded.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player completing load. |
| `remainingPlayerCount` | `int` | - | Total active players currently in the room. |

- **Returns:** `bool` — True if this call satisfied a pending barrier entry.

#### `public void NotifyPlayerRemoved(PlayerId playerId, int remainingPlayerCount)` _(Method)_

Updates the loading barrier when a player leaves or disconnects during `RoomState.Loading`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `playerId` | `PlayerId` | - | Player removed from the room. |
| `remainingPlayerCount` | `int` | - | Total active players remaining in the room. |

#### `public bool TryForceCompleteLoading()` _(Method)_

Forces completion of the loading barrier and enters `RoomState.InGame`.

- **Returns:** `bool` — True if the room was in `RoomState.Loading` and transitioned.

#### `public bool TryEndGame()` _(Method)_

Transitions from `RoomState.InGame` to `RoomState.PostGame`.

- **Returns:** `bool` — True if the transition succeeded.

#### `public bool TryReturnToLobby()` _(Method)_

Transitions from `RoomState.PostGame` back to `RoomState.Lobby`.

- **Returns:** `bool` — True if the transition succeeded.

#### `public void Reset()` _(Method)_

Resets the state machine unconditionally back to `RoomState.Idle`.

**Events**

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised after any state transition as (previousState, newState).

- **Type:** `Action<RoomState, RoomState>`

#### `public event Action OnLoadingBarrierCompleted` _(Event)_

Raised when all awaited players complete loading and the barrier opens.

- **Type:** `Action`

---

_Defined in `Runtime/Core/Rooms/SessionPlayer.cs`_

### `public sealed class SessionPlayer`

- **Inherits / Implements:** `ISessionPlayer`

Mutable runtime model of a player inside a room, storing readiness flags and arbitrary custom data.

**Properties**

#### `public PlayerId Id { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `PlayerId`

#### `public string DisplayName { get; set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `string`

#### `public bool IsHost { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `bool`

#### `public bool IsLobbyReady { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `bool`

#### `public bool IsLoaded { get; internal set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `bool`

#### `public ICustomDataContainer CustomData { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `ICustomDataContainer`

**Constructors**

#### `public SessionPlayer(PlayerId id, string displayName, bool isHost = false)` _(Constructor)_

Initializes a new `SessionPlayer`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `PlayerId` | - | Valid player identifier. |
| `displayName` | `string` | - | Display name. |
| `isHost` | `bool` | `false` | True if this player acts as host. |

---

## Siphome.NetSession.Core.Session

_Defined in `Runtime/Core/Session/ILobbyProvider.cs`_

### `public interface ILobbyProvider`

Abstraction over matchmaking, room discovery, and transport establishment
(implemented by Direct IP initially, replaceable by Steam or Unity Relay/Lobby).

**Methods**

#### `Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default)` _(Method)_

Hosts or creates a new lobby/room and prepares the underlying session transport.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `RoomConfig` | - | Desired room configuration. |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<LobbyOperationResult>` — Asynchronous operation result containing the created `RoomId`.

#### `Task<LobbyOperationResult> JoinLobbyAsync(RoomSummary summary, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Joins an existing lobby/room described by `summary`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `summary` | `RoomSummary` | - | Target lobby descriptor. |
| `playerName` | `string` | - | Local player display name. |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<LobbyOperationResult>` — Asynchronous operation result.

#### `Task LeaveLobbyAsync(CancellationToken cancellationToken = default)` _(Method)_

Leaves the current lobby and shuts down the active session connection.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task` — Task completing when leave finishes.

#### `Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default)` _(Method)_

Queries available lobbies/rooms from the underlying backend.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<IReadOnlyList<RoomSummary>>` — Read-only list of discovered room summaries.

---

_Defined in `Runtime/Core/Session/INetworkSession.cs`_

### `public interface INetworkSession`

- **Inherits / Implements:** `IDisposable`

Top-level instance-based network session facade unifying transport role, room routing, and binary messaging.

**Properties**

#### `SessionRole Role { get; }` _(Property)_

Gets the active network role of this session.

- **Type:** `SessionRole`

#### `SessionConnectionState ConnectionState { get; }` _(Property)_

Gets the current connection state.

- **Type:** `SessionConnectionState`

#### `PlayerId LocalPlayerId { get; }` _(Property)_

Gets the local client's `PlayerId`, or `PlayerId.Invalid` on a headless server or when disconnected.

- **Type:** `PlayerId`

#### `IRoomService Rooms { get; }` _(Property)_

Gets the multi-room service managing rooms and player-to-room routing.

- **Type:** `IRoomService`

#### `INetworkMessageBus MessageBus { get; }` _(Property)_

Gets the typed zero-allocation binary message bus.

- **Type:** `INetworkMessageBus`

#### `int PingMs { get; }` _(Property)_

Gets the smoothed round-trip ping to the server in milliseconds for connected clients, or -1 if unavailable.

- **Type:** `int`

**Methods**

#### `bool TryGetPingMs(out int pingMs)` _(Method)_

Attempts to retrieve the current client-to-server ping in milliseconds.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `pingMs` | `out int` | - | Outputs the ping in milliseconds when available. |

- **Returns:** `bool` — True when running as a connected client with a measured RTT sample.

#### `bool StartHost(SessionHostConfig config)` _(Method)_

Starts a combined Host session (authoritative server + local client).

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionHostConfig` | - | Host configuration. |

- **Returns:** `bool` — True if startup succeeded.

#### `bool StartServer(SessionServerConfig config)` _(Method)_

Starts a headless Dedicated Server session capable of running N concurrent rooms.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionServerConfig` | - | Server configuration. |

- **Returns:** `bool` — True if startup succeeded.

#### `bool StartClient(SessionClientConfig config)` _(Method)_

Starts a Client session and initiates connection to a Host or Dedicated Server.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionClientConfig` | - | Client connection configuration. |

- **Returns:** `bool` — True if connection attempt started.

#### `void Shutdown()` _(Method)_

Shuts down the active transport session and destroys all local rooms.

#### `void Tick(float deltaTime)` _(Method)_

Advances all active rooms and session timers by `deltaTime` seconds.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | Elapsed step in seconds. |

**Events**

#### `event Action<int> OnPingUpdated` _(Event)_

Raised when the measured client `PingMs` changes.

- **Type:** `Action<int>`

#### `event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged` _(Event)_

Raised whenever `ConnectionState` changes as (previousState, newState).

- **Type:** `Action<SessionConnectionState, SessionConnectionState>`

#### `event Action<PlayerId> OnClientConnected` _(Event)_

Raised on Host/Server when a remote or local transport client connects.

- **Type:** `Action<PlayerId>`

#### `event Action<PlayerId> OnClientDisconnected` _(Event)_

Raised on Host/Server when a transport client disconnects.

- **Type:** `Action<PlayerId>`

---

_Defined in `Runtime/Core/Session/LobbyOperationResult.cs`_

### `public readonly struct LobbyOperationResult`

Result returned by asynchronous `ILobbyProvider` operations.

**Properties**

#### `public bool Success { get; }` _(Property)_

Gets a value indicating whether the operation succeeded.

- **Type:** `bool`

#### `public RoomId RoomId { get; }` _(Property)_

Gets the associated room identifier on success, or `RoomId.Invalid`.

- **Type:** `RoomId`

#### `public string ErrorMessage { get; }` _(Property)_

Gets a diagnostic error message on failure, or null on success.

- **Type:** `string`

**Methods**

#### `public static LobbyOperationResult Succeeded(RoomId roomId = default)` _(Method)_

Creates a successful `LobbyOperationResult`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | `default` | Associated room identifier. |

- **Returns:** `LobbyOperationResult` — Successful result.

#### `public static LobbyOperationResult Failed(string errorMessage)` _(Method)_

Creates a failed `LobbyOperationResult`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `errorMessage` | `string` | - | Human-readable failure reason. |

- **Returns:** `LobbyOperationResult` — Failed result.

---

_Defined in `Runtime/Core/Session/RoomSummary.cs`_

### `public readonly struct RoomSummary`

Lightweight lobby listing snapshot describing an available room.

**Properties**

#### `public RoomId RoomId { get; }` _(Property)_

Gets the room identifier.

- **Type:** `RoomId`

#### `public string Name { get; }` _(Property)_

Gets the room display name.

- **Type:** `string`

#### `public int CurrentPlayers { get; }` _(Property)_

Gets the number of currently joined players.

- **Type:** `int`

#### `public int MaxPlayers { get; }` _(Property)_

Gets the maximum capacity of the room.

- **Type:** `int`

#### `public RoomState State { get; }` _(Property)_

Gets the current room state.

- **Type:** `RoomState`

#### `public string Address { get; }` _(Property)_

Gets the server address associated with this lobby entry.

- **Type:** `string`

#### `public ushort Port { get; }` _(Property)_

Gets the server port associated with this lobby entry.

- **Type:** `ushort`

**Constructors**

#### `public RoomSummary(RoomId roomId, string name, int currentPlayers, int maxPlayers, RoomState state, string address = "", ushort port = 0)` _(Constructor)_

Initializes a new `RoomSummary`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Room identifier. |
| `name` | `string` | - | Room display name. |
| `currentPlayers` | `int` | - | Occupied player slots. |
| `maxPlayers` | `int` | - | Maximum player capacity. |
| `state` | `RoomState` | - | Current lifecycle state. |
| `address` | `string` | `""` | Optional direct connection address. |
| `port` | `ushort` | `0` | Optional direct connection port. |

---

_Defined in `Runtime/Core/Session/ServerLaunchConfig.cs`_

### `public sealed class ServerLaunchConfig`

Parsed startup parameters controlling Dedicated Server auto-launch and initial room provisioning.

**Properties**

#### `public bool ShouldAutoStart { get; private set; }` _(Property)_

Gets a value indicating whether the process should automatically start as a Dedicated Server.

- **Type:** `bool`

#### `public string BindAddress { get; private set; }` _(Property)_

Gets the IP address to bind the server socket to.

- **Type:** `string`

#### `public ushort Port { get; private set; }` _(Property)_

Gets the UDP listen port.

- **Type:** `ushort`

#### `public int TickRate { get; private set; }` _(Property)_

Gets the target server simulation tick rate in Hz.

- **Type:** `int`

#### `public int AutoCreateRooms { get; private set; }` _(Property)_

Gets the number of initial lobby rooms to pre-create on startup.

- **Type:** `int`

#### `public string DefaultRoomName { get; private set; }` _(Property)_

Gets the base display name used for auto-created rooms.

- **Type:** `string`

#### `public int DefaultMaxPlayers { get; private set; }` _(Property)_

Gets the maximum players per auto-created room.

- **Type:** `int`

#### `public bool AllowJoinInProgress { get; private set; }` _(Property)_

Gets a value indicating whether auto-created rooms allow joining mid-match.

- **Type:** `bool`

**Methods**

#### `public static ServerLaunchConfig Parse(string[] args, bool isDedicatedServerBuild, bool isBatchMode, bool isEditor)` _(Method)_

Parses runtime environment flags and command-line arguments into a `ServerLaunchConfig`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `args` | `string[]` | - | Command-line arguments (e.g. `Environment.GetCommandLineArgs`). |
| `isDedicatedServerBuild` | `bool` | - | True when compiled with Unity's Dedicated Server target (`UNITY_SERVER`). |
| `isBatchMode` | `bool` | - | True when running in headless batch mode. |
| `isEditor` | `bool` | - | True when running inside the Unity Editor. |

- **Returns:** `ServerLaunchConfig` — Populated `ServerLaunchConfig`.

---

_Defined in `Runtime/Core/Session/SessionConfigs.cs`_

### `public sealed class SessionHostConfig`

Connection settings for starting a combined Host session.

**Properties**

#### `public string BindAddress { get; set; }` _(Property)_

Gets or sets the local bind IP address.

- **Type:** `string`

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the UDP listen port.

- **Type:** `ushort`

#### `public string HostPlayerName { get; set; }` _(Property)_

Gets or sets the local host player display name.

- **Type:** `string`

---

_Defined in `Runtime/Core/Session/SessionConfigs.cs`_

### `public sealed class SessionServerConfig`

Connection settings for starting a headless Dedicated Server session.

**Properties**

#### `public string BindAddress { get; set; }` _(Property)_

Gets or sets the local bind IP address.

- **Type:** `string`

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the UDP listen port.

- **Type:** `ushort`

---

_Defined in `Runtime/Core/Session/SessionConfigs.cs`_

### `public sealed class SessionClientConfig`

Connection settings for joining a Host or Dedicated Server as a Client.

**Properties**

#### `public string Address { get; set; }` _(Property)_

Gets or sets the remote server IP address or hostname.

- **Type:** `string`

#### `public ushort Port { get; set; }` _(Property)_

Gets or sets the remote server UDP port.

- **Type:** `ushort`

#### `public string PlayerName { get; set; }` _(Property)_

Gets or sets the local client player display name.

- **Type:** `string`

---

_Defined in `Runtime/Core/Session/SessionConnectionState.cs`_

### `public enum SessionConnectionState`

High-level transport connection state of an `INetworkSession`.

- `Disconnected = 0` — Not connected and not listening.
- `Connecting = 1` — Transport handshake is currently in progress.
- `Connected = 2` — Actively connected (client) or listening (host/server).
- `Disconnecting = 3` — Graceful shutdown is in progress.

---

_Defined in `Runtime/Core/Session/SessionRole.cs`_

### `public enum SessionRole`

Active network role of a session instance.

- `None = 0` — Session is inactive or disconnected.
- `Client = 1` — Pure remote client connected to a host or dedicated server.
- `Host = 2` — Combined server and local player client.
- `DedicatedServer = 3` — Headless authoritative server hosting one or more independent rooms.

---

## Siphome.NetSession.NgoAdapter

_Defined in `Runtime/NgoAdapter/LocalDirectLobbyProvider.cs`_

### `public sealed class LocalDirectLobbyProvider`

- **Inherits / Implements:** `ILobbyProvider`

Local Direct-IP / Localhost implementation of `ILobbyProvider` over `NgoNetworkSession`
and `RoomProtocolController` for rapid debugging and Multiplayer Play Mode testing.

**Constructors**

#### `public LocalDirectLobbyProvider(INetworkSession session, RoomProtocolController protocol, SessionHostConfig defaultHostConfig = null)` _(Constructor)_

Initializes a new `LocalDirectLobbyProvider`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `session` | `INetworkSession` | - | Network session instance. |
| `protocol` | `RoomProtocolController` | - | Room synchronization controller attached to `session`. |
| `defaultHostConfig` | `SessionHostConfig` | `null` | Optional default host configuration when creating a local host. |

**Methods**

#### `public async Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `RoomConfig` | - | - |
| `cancellationToken` | `CancellationToken` | `default` | - |

- **Returns:** `Task<LobbyOperationResult>`

#### `public async Task<LobbyOperationResult> JoinLobbyAsync(RoomSummary summary, string playerName, CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `summary` | `RoomSummary` | - | - |
| `playerName` | `string` | - | - |
| `cancellationToken` | `CancellationToken` | `default` | - |

- **Returns:** `Task<LobbyOperationResult>`

#### `public Task LeaveLobbyAsync(CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | `default` | - |

- **Returns:** `Task`

#### `public async Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | `default` | - |

- **Returns:** `Task<IReadOnlyList<RoomSummary>>`

---

_Defined in `Runtime/NgoAdapter/NgoNetworkSession.cs`_

### `public sealed class NgoNetworkSession`

- **Inherits / Implements:** `INetworkSession`

NGO-backed implementation of `INetworkSession` using `NetworkManager` purely for
connections and binary messaging, keeping scene management disabled for multi-room isolation.

**Fields & Constants**

#### `public PlayerId LocalPlayerId` _(Field)_

_(Inherits interface/base documentation)_

- **Type:** `PlayerId`

**Properties**

#### `public int PingMs { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

#### `public SessionRole Role { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `SessionRole`

#### `public SessionConnectionState ConnectionState { get; private set; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `SessionConnectionState`

#### `public IRoomService Rooms { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `IRoomService`

#### `public INetworkMessageBus MessageBus { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `INetworkMessageBus`

**Constructors**

#### `public NgoNetworkSession(NetworkManager networkManager, MessageRegistry registry = null)` _(Constructor)_

Initializes a new `NgoNetworkSession` bound to a dedicated `NetworkManager` instance.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `networkManager` | `NetworkManager` | - | Scene or spawned NGO `NetworkManager`. |
| `registry` | `MessageRegistry` | `null` | Optional pre-configured `MessageRegistry`. |

**Methods**

#### `public bool TryGetPingMs(out int pingMs)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `pingMs` | `out int` | - | - |

- **Returns:** `bool`

#### `public bool StartHost(SessionHostConfig config)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionHostConfig` | - | - |

- **Returns:** `bool`

#### `public bool StartServer(SessionServerConfig config)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionServerConfig` | - | - |

- **Returns:** `bool`

#### `public bool StartClient(SessionClientConfig config)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `SessionClientConfig` | - | - |

- **Returns:** `bool`

#### `public void Shutdown()` _(Method)_

_(Inherits interface/base documentation)_

#### `public void Tick(float deltaTime)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `deltaTime` | `float` | - | - |

#### `public void Dispose()` _(Method)_

Shuts down the session, detaches NGO callbacks, and disposes owned resources.

**Events**

#### `public event Action<int> OnPingUpdated` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<int>`

#### `public event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<SessionConnectionState, SessionConnectionState>`

#### `public event Action<PlayerId> OnClientConnected` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<PlayerId>`

#### `public event Action<PlayerId> OnClientDisconnected` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<PlayerId>`

---

_Defined in `Runtime/NgoAdapter/NgoPacketReader.cs`_

### `public sealed class NgoPacketReader`

- **Inherits / Implements:** `IPacketReader`

Reusable `IPacketReader` adapter wrapping an incoming NGO `FastBufferReader`.

**Properties**

#### `public int RemainingBytes { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

**Methods**

#### `public byte ReadByte()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `byte`

#### `public bool ReadBool()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `bool`

#### `public short ReadInt16()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `short`

#### `public ushort ReadUInt16()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `ushort`

#### `public int ReadInt32()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `int`

#### `public uint ReadUInt32()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `uint`

#### `public long ReadInt64()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `long`

#### `public ulong ReadUInt64()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `ulong`

#### `public float ReadSingle()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `float`

#### `public double ReadDouble()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `double`

#### `public string ReadString()` _(Method)_

_(Inherits interface/base documentation)_

- **Returns:** `string`

#### `public int ReadBytes(Span<byte> destination)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `destination` | `Span<byte>` | - | - |

- **Returns:** `int`

---

_Defined in `Runtime/NgoAdapter/NgoPacketTransport.cs`_

### `public sealed class NgoPacketTransport`

- **Inherits / Implements:** `IPacketTransport`, `IDisposable`

Zero-GC `IPacketTransport` implementation over NGO `CustomMessagingManager` unnamed messages.

**Constructors**

#### `public NgoPacketTransport(NetworkManager networkManager, IRoomService roomService)` _(Constructor)_

Initializes a new `NgoPacketTransport` bound to a specific `NetworkManager` and `IRoomService`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `networkManager` | `NetworkManager` | - | Target NGO manager instance. |
| `roomService` | `IRoomService` | - | Room service used to resolve room member client IDs for room-scoped broadcasts. |

**Methods**

#### `public void Attach()` _(Method)_

Subscribes to `CustomMessagingManager.OnUnnamedMessage` once NGO has initialized messaging.

#### `public void Detach()` _(Method)_

Unsubscribes from `CustomMessagingManager.OnUnnamedMessage`.

#### `public IPacketWriter BeginWrite(uint messageId)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `messageId` | `uint` | - | - |

- **Returns:** `IPacketWriter`

#### `public void EndWriteToServer(PacketDelivery delivery)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `delivery` | `PacketDelivery` | - | - |

#### `public void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `targetPlayerId` | `PlayerId` | - | - |
| `delivery` | `PacketDelivery` | - | - |

#### `public void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | - |
| `delivery` | `PacketDelivery` | - | - |
| `excludePlayerId` | `PlayerId` | `default` | - |

#### `public void Dispose()` _(Method)_

Detaches from NGO messaging and frees the native write buffer.

**Events**

#### `public event Action<uint, IPacketReader> OnClientPacketReceived` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<uint, IPacketReader>`

#### `public event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived` _(Event)_

_(Inherits interface/base documentation)_

- **Type:** `Action<PlayerId, uint, IPacketReader>`

---

_Defined in `Runtime/NgoAdapter/NgoPacketWriter.cs`_

### `public sealed class NgoPacketWriter`

- **Inherits / Implements:** `IPacketWriter`, `IDisposable`

Reusable zero-GC `IPacketWriter` backed by an NGO `FastBufferWriter`.

**Properties**

#### `public int Length { get; }` _(Property)_

_(Inherits interface/base documentation)_

- **Type:** `int`

**Constructors**

#### `public NgoPacketWriter(int initialCapacity = 2048, int maxCapacity = 1048576)` _(Constructor)_

Initializes a new `NgoPacketWriter` with persistent native buffer backing.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `initialCapacity` | `int` | `2048` | Initial capacity in bytes. |
| `maxCapacity` | `int` | `1048576` | Maximum auto-growth capacity in bytes. |

**Methods**

#### `public void Reset()` _(Method)_

Resets write cursor and length to zero without releasing the underlying allocation.

#### `public void WriteByte(byte value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `byte` | - | - |

#### `public void WriteBool(bool value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `bool` | - | - |

#### `public void WriteInt16(short value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `short` | - | - |

#### `public void WriteUInt16(ushort value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `ushort` | - | - |

#### `public void WriteInt32(int value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `int` | - | - |

#### `public void WriteUInt32(uint value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `uint` | - | - |

#### `public void WriteInt64(long value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `long` | - | - |

#### `public void WriteUInt64(ulong value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `ulong` | - | - |

#### `public void WriteSingle(float value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `float` | - | - |

#### `public void WriteDouble(double value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `double` | - | - |

#### `public void WriteString(string value)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `value` | `string` | - | - |

#### `public void WriteBytes(ReadOnlySpan<byte> source)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `source` | `ReadOnlySpan<byte>` | - | - |

#### `public void Dispose()` _(Method)_

Disposes the underlying persistent `FastBufferWriter`.

---

## Siphome.NetSession.NgoAdapter.Protocol

_Defined in `Runtime/NgoAdapter/Protocol/ClientRoomView.cs`_

### `public sealed class ClientRoomPlayerInfo`

Client-side synchronized view of a player inside the locally joined room.

**Properties**

#### `public PlayerId Id { get; internal set; }` _(Property)_

Gets the player identifier.

- **Type:** `PlayerId`

#### `public string DisplayName { get; internal set; }` _(Property)_

Gets the player display name.

- **Type:** `string`

#### `public bool IsHost { get; internal set; }` _(Property)_

Gets a value indicating whether this player is the room host.

- **Type:** `bool`

#### `public bool IsLobbyReady { get; internal set; }` _(Property)_

Gets a value indicating whether this player is lobby-ready.

- **Type:** `bool`

#### `public bool IsLoaded { get; internal set; }` _(Property)_

Gets a value indicating whether this player completed loading at the barrier.

- **Type:** `bool`

---

_Defined in `Runtime/NgoAdapter/Protocol/ClientRoomView.cs`_

### `public sealed class ClientRoomView`

Client-side mirror of the room the local player currently occupies, driven by server protocol snapshots.

**Properties**

#### `public bool IsInRoom { get; }` _(Property)_

Gets a value indicating whether the local client is currently inside a room.

- **Type:** `bool`

#### `public RoomId RoomId { get; private set; }` _(Property)_

Gets the current room identifier.

- **Type:** `RoomId`

#### `public string RoomName { get; private set; }` _(Property)_

Gets the current room display name.

- **Type:** `string`

#### `public int MaxPlayers { get; private set; }` _(Property)_

Gets the maximum capacity of the current room.

- **Type:** `int`

#### `public RoomState State { get; private set; }` _(Property)_

Gets the current synchronized `RoomState`.

- **Type:** `RoomState`

#### `public PlayerId HostPlayerId { get; private set; }` _(Property)_

Gets the host player identifier, or `PlayerId.Invalid`.

- **Type:** `PlayerId`

#### `public IReadOnlyList<ClientRoomPlayerInfo> Players { get; }` _(Property)_

Gets a read-only list of players currently visible in the room.

- **Type:** `IReadOnlyList<ClientRoomPlayerInfo>`

**Events**

#### `public event Action<RoomId> OnJoinedRoom` _(Event)_

Raised when the local client joins a room.

- **Type:** `Action<RoomId>`

#### `public event Action<RoomId> OnLeftRoom` _(Event)_

Raised when the local client leaves or is removed from the room.

- **Type:** `Action<RoomId>`

#### `public event Action<RoomState, RoomState> OnStateChanged` _(Event)_

Raised when the synchronized room state changes as (previousState, newState).

- **Type:** `Action<RoomState, RoomState>`

#### `public event Action<ClientRoomPlayerInfo> OnPlayerUpdated` _(Event)_

Raised when a player joins or updates their readiness state.

- **Type:** `Action<ClientRoomPlayerInfo>`

#### `public event Action<PlayerId> OnPlayerRemoved` _(Event)_

Raised when a player is removed from the room.

- **Type:** `Action<PlayerId>`

---

_Defined in `Runtime/NgoAdapter/Protocol/RoomProtocolController.cs`_

### `public sealed class RoomProtocolController`

- **Inherits / Implements:** `IDisposable`

Synchronizes room creation, joining, lobby readiness, loading barriers, and state changes
between server `IRoomService` and client `ClientRoomView` over `INetworkMessageBus`.

**Properties**

#### `public ClientRoomView ClientRoom { get; }` _(Property)_

Gets the client-side synchronized mirror of the currently joined room.

- **Type:** `ClientRoomView`

**Constructors**

#### `public RoomProtocolController(INetworkSession session)` _(Constructor)_

Initializes a new `RoomProtocolController` attached to `session`.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `session` | `INetworkSession` | - | Active network session. |

**Methods**

#### `public Task<LobbyOperationResult> RequestCreateRoomAsync(RoomConfig config, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to create and join a new room on the server.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `config` | `RoomConfig` | - | Room configuration. |
| `playerName` | `string` | - | Creator display name. |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<LobbyOperationResult>` — Operation result with the created `RoomId`.

#### `public Task<LobbyOperationResult> RequestJoinRoomAsync(RoomId roomId, string playerName, CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to join an existing room (or `RoomId.Invalid` for quick-join).

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `roomId` | `RoomId` | - | Target room identifier, or invalid for first open lobby. |
| `playerName` | `string` | - | Joining player display name. |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<LobbyOperationResult>` — Operation result.

#### `public Task<IReadOnlyList<RoomSummary>> RequestQueryRoomsAsync(CancellationToken cancellationToken = default)` _(Method)_

Sends a client request to query all active rooms on the server.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `cancellationToken` | `CancellationToken` | `default` | Optional cancellation token. |

- **Returns:** `Task<IReadOnlyList<RoomSummary>>` — List of room summaries.

#### `public void RequestLeaveRoom()` _(Method)_

Sends a client request to leave the current room.

#### `public void RequestSetLobbyReady(bool isReady)` _(Method)_

Sends a client request updating the local player's lobby readiness flag.

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `isReady` | `bool` | - | New lobby-ready state. |

#### `public void RequestStartLoading()` _(Method)_

Sends a client request asking the room to transition from Lobby to Loading.

#### `public void NotifyClientLoaded()` _(Method)_

Notifies the server that this client finished loading so the Loading barrier can advance to InGame.

#### `public void Dispose()` _(Method)_

Detaches all protocol listeners and cancels pending async requests.

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct CreateRoomRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request to create a new room and join it immediately.

**Fields & Constants**

#### `public string RoomName` _(Field)_

Desired room display name.

- **Type:** `string`

#### `public int MaxPlayers` _(Field)_

Maximum allowed players.

- **Type:** `int`

#### `public bool AllowJoinInProgress` _(Field)_

Whether players may join after the match starts.

- **Type:** `bool`

#### `public string PlayerName` _(Field)_

Creator's display name.

- **Type:** `string`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct JoinRoomRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request to join an existing room (0 joins the first open lobby room).

**Fields & Constants**

#### `public uint RoomIdValue` _(Field)_

Target room identifier, or 0 for quick-join into the first open lobby.

- **Type:** `uint`

#### `public string PlayerName` _(Field)_

Joining player's display name.

- **Type:** `string`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct LeaveRoomRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request to leave the currently joined room.

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct RoomJoinedResponseMsg`

- **Inherits / Implements:** `INetworkMessage`

Server-to-client response confirming room entry or explaining rejection.

**Fields & Constants**

#### `public bool Success` _(Field)_

True if the player was admitted into the room.

- **Type:** `bool`

#### `public uint RoomIdValue` _(Field)_

Assigned room identifier.

- **Type:** `uint`

#### `public string RoomName` _(Field)_

Room display name.

- **Type:** `string`

#### `public int MaxPlayers` _(Field)_

Maximum player capacity.

- **Type:** `int`

#### `public byte RoomStateByte` _(Field)_

Current `RoomState` cast as a byte.

- **Type:** `byte`

#### `public bool HasHost` _(Field)_

True if the room has an assigned host player.

- **Type:** `bool`

#### `public ulong HostPlayerIdRaw` _(Field)_

Raw host `PlayerId` when `HasHost` is true.

- **Type:** `ulong`

#### `public string ErrorMessage` _(Field)_

Optional error message if `Success` is false.

- **Type:** `string`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct RoomStateChangedMsg`

- **Inherits / Implements:** `INetworkMessage`

Server-to-room notification emitted whenever a room transitions state.

**Fields & Constants**

#### `public uint RoomIdValue` _(Field)_

Room identifier.

- **Type:** `uint`

#### `public byte PreviousStateByte` _(Field)_

Previous `RoomState` byte.

- **Type:** `byte`

#### `public byte NewStateByte` _(Field)_

New `RoomState` byte.

- **Type:** `byte`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct RoomPlayerSnapshotMsg`

- **Inherits / Implements:** `INetworkMessage`

Server-to-room snapshot describing a player joining or updating readiness inside the room.

**Fields & Constants**

#### `public uint RoomIdValue` _(Field)_

Room identifier.

- **Type:** `uint`

#### `public ulong PlayerIdRaw` _(Field)_

Raw player identifier.

- **Type:** `ulong`

#### `public string DisplayName` _(Field)_

Player display name.

- **Type:** `string`

#### `public bool IsHost` _(Field)_

True if host of the room.

- **Type:** `bool`

#### `public bool IsLobbyReady` _(Field)_

True if lobby-ready.

- **Type:** `bool`

#### `public bool IsLoaded` _(Field)_

True if loaded at the barrier.

- **Type:** `bool`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct RoomPlayerRemovedMsg`

- **Inherits / Implements:** `INetworkMessage`

Server-to-room notice that a player left or disconnected from the room.

**Fields & Constants**

#### `public uint RoomIdValue` _(Field)_

Room identifier.

- **Type:** `uint`

#### `public ulong PlayerIdRaw` _(Field)_

Removed player's raw identifier.

- **Type:** `ulong`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct SetLobbyReadyRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request toggling the sender's lobby readiness flag.

**Fields & Constants**

#### `public bool IsReady` _(Field)_

Desired lobby-ready state.

- **Type:** `bool`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct StartRoomLoadingRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request asking the room to enter `RoomState.Loading`.

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct ClientLoadedNoticeMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server notice confirming local scene/world loading completed for the barrier.

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct QueryRoomsRequestMsg`

- **Inherits / Implements:** `INetworkMessage`

Client-to-server request querying active rooms on the server.

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---

_Defined in `Runtime/NgoAdapter/Protocol/SessionProtocolMessages.cs`_

### `public struct QueryRoomsResponseMsg`

- **Inherits / Implements:** `INetworkMessage`

Server-to-client response containing active room summaries.

**Fields & Constants**

#### `public List<RoomSummary> Rooms` _(Field)_

List of room summaries returned by the server.

- **Type:** `List<RoomSummary>`

**Methods**

#### `public void Serialize(IPacketWriter writer)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `writer` | `IPacketWriter` | - | - |

#### `public void Deserialize(IPacketReader reader)` _(Method)_

_(Inherits interface/base documentation)_

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `reader` | `IPacketReader` | - | - |

---
