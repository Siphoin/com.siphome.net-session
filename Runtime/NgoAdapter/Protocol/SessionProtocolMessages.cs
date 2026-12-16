using System.Collections.Generic;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;

namespace Siphome.NetSession.NgoAdapter.Protocol
{
    /// <summary>
    /// Client-to-server request to create a new room and join it immediately.
    /// </summary>
    public struct CreateRoomRequestMsg : INetworkMessage
    {
        /// <summary>Desired room display name.</summary>
        public string RoomName;

        /// <summary>Maximum allowed players.</summary>
        public int MaxPlayers;

        /// <summary>Whether players may join after the match starts.</summary>
        public bool AllowJoinInProgress;

        /// <summary>Creator's display name.</summary>
        public string PlayerName;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteString(RoomName);
            writer.WriteInt32(MaxPlayers);
            writer.WriteBool(AllowJoinInProgress);
            writer.WriteString(PlayerName);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            RoomName = reader.ReadString();
            MaxPlayers = reader.ReadInt32();
            AllowJoinInProgress = reader.ReadBool();
            PlayerName = reader.ReadString();
        }
    }

    /// <summary>
    /// Client-to-server request to join an existing room (0 joins the first open lobby room).
    /// </summary>
    public struct JoinRoomRequestMsg : INetworkMessage
    {
        /// <summary>Target room identifier, or 0 for quick-join into the first open lobby.</summary>
        public uint RoomIdValue;

        /// <summary>Joining player's display name.</summary>
        public string PlayerName;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteUInt32(RoomIdValue);
            writer.WriteString(PlayerName);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            RoomIdValue = reader.ReadUInt32();
            PlayerName = reader.ReadString();
        }
    }

    /// <summary>
    /// Client-to-server request to leave the currently joined room.
    /// </summary>
    public struct LeaveRoomRequestMsg : INetworkMessage
    {
        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
        }
    }

    /// <summary>
    /// Server-to-client response confirming room entry or explaining rejection.
    /// </summary>
    public struct RoomJoinedResponseMsg : INetworkMessage
    {
        /// <summary>True if the player was admitted into the room.</summary>
        public bool Success;

        /// <summary>Assigned room identifier.</summary>
        public uint RoomIdValue;

        /// <summary>Room display name.</summary>
        public string RoomName;

        /// <summary>Maximum player capacity.</summary>
        public int MaxPlayers;

        /// <summary>Current <see cref="RoomState"/> cast as a byte.</summary>
        public byte RoomStateByte;

        /// <summary>True if the room has an assigned host player.</summary>
        public bool HasHost;

        /// <summary>Raw host <see cref="PlayerId"/> when <see cref="HasHost"/> is true.</summary>
        public ulong HostPlayerIdRaw;

        /// <summary>Optional error message if <see cref="Success"/> is false.</summary>
        public string ErrorMessage;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteBool(Success);
            writer.WriteUInt32(RoomIdValue);
            writer.WriteString(RoomName);
            writer.WriteInt32(MaxPlayers);
            writer.WriteByte(RoomStateByte);
            writer.WriteBool(HasHost);
            writer.WriteUInt64(HostPlayerIdRaw);
            writer.WriteString(ErrorMessage);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            Success = reader.ReadBool();
            RoomIdValue = reader.ReadUInt32();
            RoomName = reader.ReadString();
            MaxPlayers = reader.ReadInt32();
            RoomStateByte = reader.ReadByte();
            HasHost = reader.ReadBool();
            HostPlayerIdRaw = reader.ReadUInt64();
            ErrorMessage = reader.ReadString();
        }
    }

    /// <summary>
    /// Server-to-room notification emitted whenever a room transitions state.
    /// </summary>
    public struct RoomStateChangedMsg : INetworkMessage
    {
        /// <summary>Room identifier.</summary>
        public uint RoomIdValue;

        /// <summary>Previous <see cref="RoomState"/> byte.</summary>
        public byte PreviousStateByte;

        /// <summary>New <see cref="RoomState"/> byte.</summary>
        public byte NewStateByte;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteUInt32(RoomIdValue);
            writer.WriteByte(PreviousStateByte);
            writer.WriteByte(NewStateByte);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            RoomIdValue = reader.ReadUInt32();
            PreviousStateByte = reader.ReadByte();
            NewStateByte = reader.ReadByte();
        }
    }

    /// <summary>
    /// Server-to-room snapshot describing a player joining or updating readiness inside the room.
    /// </summary>
    public struct RoomPlayerSnapshotMsg : INetworkMessage
    {
        /// <summary>Room identifier.</summary>
        public uint RoomIdValue;

        /// <summary>Raw player identifier.</summary>
        public ulong PlayerIdRaw;

        /// <summary>Player display name.</summary>
        public string DisplayName;

        /// <summary>True if host of the room.</summary>
        public bool IsHost;

        /// <summary>True if lobby-ready.</summary>
        public bool IsLobbyReady;

        /// <summary>True if loaded at the barrier.</summary>
        public bool IsLoaded;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteUInt32(RoomIdValue);
            writer.WriteUInt64(PlayerIdRaw);
            writer.WriteString(DisplayName);
            writer.WriteBool(IsHost);
            writer.WriteBool(IsLobbyReady);
            writer.WriteBool(IsLoaded);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            RoomIdValue = reader.ReadUInt32();
            PlayerIdRaw = reader.ReadUInt64();
            DisplayName = reader.ReadString();
            IsHost = reader.ReadBool();
            IsLobbyReady = reader.ReadBool();
            IsLoaded = reader.ReadBool();
        }
    }

    /// <summary>
    /// Server-to-room notice that a player left or disconnected from the room.
    /// </summary>
    public struct RoomPlayerRemovedMsg : INetworkMessage
    {
        /// <summary>Room identifier.</summary>
        public uint RoomIdValue;

        /// <summary>Removed player's raw identifier.</summary>
        public ulong PlayerIdRaw;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteUInt32(RoomIdValue);
            writer.WriteUInt64(PlayerIdRaw);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            RoomIdValue = reader.ReadUInt32();
            PlayerIdRaw = reader.ReadUInt64();
        }
    }

    /// <summary>
    /// Client-to-server request toggling the sender's lobby readiness flag.
    /// </summary>
    public struct SetLobbyReadyRequestMsg : INetworkMessage
    {
        /// <summary>Desired lobby-ready state.</summary>
        public bool IsReady;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            writer.WriteBool(IsReady);
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            IsReady = reader.ReadBool();
        }
    }

    /// <summary>
    /// Client-to-server request asking the room to enter <see cref="RoomState.Loading"/>.
    /// </summary>
    public struct StartRoomLoadingRequestMsg : INetworkMessage
    {
        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
        }
    }

    /// <summary>
    /// Client-to-server notice confirming local scene/world loading completed for the barrier.
    /// </summary>
    public struct ClientLoadedNoticeMsg : INetworkMessage
    {
        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
        }
    }

    /// <summary>
    /// Client-to-server request querying active rooms on the server.
    /// </summary>
    public struct QueryRoomsRequestMsg : INetworkMessage
    {
        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
        }
    }

    /// <summary>
    /// Server-to-client response containing active room summaries.
    /// </summary>
    public struct QueryRoomsResponseMsg : INetworkMessage
    {
        /// <summary>List of room summaries returned by the server.</summary>
        public List<RoomSummary> Rooms;

        /// <inheritdoc />
        public void Serialize(IPacketWriter writer)
        {
            int count = Rooms != null ? Rooms.Count : 0;
            writer.WriteInt32(count);
            for (int i = 0; i < count; i++)
            {
                RoomSummary s = Rooms[i];
                writer.WriteUInt32(s.RoomId.Value);
                writer.WriteString(s.Name);
                writer.WriteInt32(s.CurrentPlayers);
                writer.WriteInt32(s.MaxPlayers);
                writer.WriteByte((byte)s.State);
            }
        }

        /// <inheritdoc />
        public void Deserialize(IPacketReader reader)
        {
            int count = reader.ReadInt32();
            Rooms = new List<RoomSummary>(count);
            for (int i = 0; i < count; i++)
            {
                RoomId id = new RoomId(reader.ReadUInt32());
                string name = reader.ReadString();
                int current = reader.ReadInt32();
                int max = reader.ReadInt32();
                RoomState state = (RoomState)reader.ReadByte();
                Rooms.Add(new RoomSummary(id, name, current, max, state));
            }
        }
    }
}