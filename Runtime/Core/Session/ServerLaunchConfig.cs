using System;

namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Parsed startup parameters controlling Dedicated Server auto-launch and initial room provisioning.
    /// </summary>
    public sealed class ServerLaunchConfig
    {
        /// <summary>Gets a value indicating whether the process should automatically start as a Dedicated Server.</summary>
        public bool ShouldAutoStart { get; private set; }

        /// <summary>Gets the IP address to bind the server socket to.</summary>
        public string BindAddress { get; private set; } = "0.0.0.0";

        /// <summary>Gets the UDP listen port.</summary>
        public ushort Port { get; private set; } = 7777;

        /// <summary>Gets the target server simulation tick rate in Hz.</summary>
        public int TickRate { get; private set; } = 60;

        /// <summary>Gets the number of initial lobby rooms to pre-create on startup.</summary>
        public int AutoCreateRooms { get; private set; } = 1;

        /// <summary>Gets the base display name used for auto-created rooms.</summary>
        public string DefaultRoomName { get; private set; } = "Room";

        /// <summary>Gets the maximum players per auto-created room.</summary>
        public int DefaultMaxPlayers { get; private set; } = 8;

        /// <summary>Gets a value indicating whether auto-created rooms allow joining mid-match.</summary>
        public bool AllowJoinInProgress { get; private set; }

        /// <summary>
        /// Parses runtime environment flags and command-line arguments into a <see cref="ServerLaunchConfig"/>.
        /// </summary>
        /// <param name="args">Command-line arguments (e.g. <see cref="Environment.GetCommandLineArgs"/>).</param>
        /// <param name="isDedicatedServerBuild">True when compiled with Unity's Dedicated Server target (<c>UNITY_SERVER</c>).</param>
        /// <param name="isBatchMode">True when running in headless batch mode.</param>
        /// <param name="isEditor">True when running inside the Unity Editor.</param>
        /// <returns>Populated <see cref="ServerLaunchConfig"/>.</returns>
        public static ServerLaunchConfig Parse(string[] args, bool isDedicatedServerBuild, bool isBatchMode, bool isEditor)
        {
            ServerLaunchConfig config = new ServerLaunchConfig();
            bool explicitServerFlag = false;
            bool suppressAutoStart = false;

            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    if (string.IsNullOrEmpty(arg))
                    {
                        continue;
                    }

                    if (EqualsOrdinalIgnoreCase(arg, "-dedicatedServer") || EqualsOrdinalIgnoreCase(arg, "--dedicated-server"))
                    {
                        explicitServerFlag = true;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-noAutoServer"))
                    {
                        suppressAutoStart = true;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-allowJoinInProgress"))
                    {
                        config.AllowJoinInProgress = true;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-bind") && i + 1 < args.Length)
                    {
                        config.BindAddress = args[++i];
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-port") && i + 1 < args.Length && ushort.TryParse(args[++i], out ushort port))
                    {
                        config.Port = port;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-tickRate") && i + 1 < args.Length && int.TryParse(args[++i], out int tickRate) && tickRate > 0)
                    {
                        config.TickRate = tickRate;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-autoRooms") && i + 1 < args.Length && int.TryParse(args[++i], out int rooms) && rooms >= 0)
                    {
                        config.AutoCreateRooms = rooms;
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-roomName") && i + 1 < args.Length)
                    {
                        config.DefaultRoomName = args[++i];
                    }
                    else if (EqualsOrdinalIgnoreCase(arg, "-maxPlayers") && i + 1 < args.Length && int.TryParse(args[++i], out int maxPlayers) && maxPlayers >= 1)
                    {
                        config.DefaultMaxPlayers = maxPlayers;
                    }
                }
            }

            // Inside the Editor (including CI -batchmode Test Runner), only auto-start when explicitly requested via CLI flag.
            config.ShouldAutoStart = !suppressAutoStart
                && (explicitServerFlag || (!isEditor && (isDedicatedServerBuild || isBatchMode)));

            return config;
        }

        private static bool EqualsOrdinalIgnoreCase(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}