using AcceptRules.Features;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using PlayerRoles;
using UnityEngine;

namespace AcceptRules.Handlers
{
    /// non verified players are hold hostage in tut tower muhahaha
    public class EventHandlers
    {
        private readonly Plugin _plugin;

        public EventHandlers(Plugin plugin) => _plugin = plugin;

        private Config Config => _plugin.Config;

        // Events and stuff

        // Player joined and authed (steam/discord/northwood)
        public void OnJoined(PlayerJoinedEventArgs ev)
        {
            Player player = ev.Player;
            if (!IsLocked(player))
                return;

            ShowRules(player);
            LockIntoTower(player);
        }
        // Player cant escape on rolechange muhahaha
        public void OnChangingRole(PlayerChangingRoleEventArgs ev)
        {
            Player player = ev.Player;
            if (!IsLocked(player))
                return;

            // Everything except tutorial is being held hostage
            if (ev.NewRole != RoleTypeId.Tutorial && ev.NewRole != RoleTypeId.None)
            {
                ev.NewRole = RoleTypeId.Tutorial;
                _plugin.LogDebug($"Redirected role change of {player.Nickname} to Tutorial (not verified).");
            }
        }

        // Tutorial goes to tower
        public void OnChangedRole(PlayerChangedRoleEventArgs ev)
        {
            Player player = ev.Player;
            if (!IsLocked(player))
                return;

            if (player.Role == RoleTypeId.Tutorial)
                TeleportToTower(player);
        }

        // Actions

        // Player is being set to tutorial
        public void LockIntoTower(Player player)
        {
            if (player.Role != RoleTypeId.Tutorial)
                player.SetRole(RoleTypeId.Tutorial, RoleChangeReason.RemoteAdmin);
            else
                TeleportToTower(player);

            _plugin.EnsureTowerText();
        }

        // Read the fucking Method Name
        public void TeleportToTower(Player player)
        {
            player.Position = Config.TowerSpawnPosition.ToVector3();
            _plugin.LogDebug($"Teleported {player.Nickname} into the tower.");
        }

        // Verifies the player.
        public void Accept(Player player)
        {
            _plugin.Store.Add(player.UserId, Config.RulesVersion);
            player.SetRole(RoleTypeId.Spectator, RoleChangeReason.RemoteAdmin);
            player.SendBroadcast(Config.AcceptedMessage, 8, global::Broadcast.BroadcastFlags.Normal, true);
        }

        // shows braodcast to read the rules
        public void ShowRules(Player player)
        {
            if (!string.IsNullOrEmpty(Config.JoinBroadcast))
            {
                player.SendBroadcast(
                    Format(Config.JoinBroadcast),
                    Config.JoinBroadcastDuration,
                    global::Broadcast.BroadcastFlags.Normal,
                    shouldClearPrevious: true);
            }
        }

        // Checks

        /// if they need to accept the rules (like because of @northwood and stuff)
        public bool RequiresVerification(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return false;

            foreach (string domain in Config.VerificationDomains)
            {
                if (userId.EndsWith(domain, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        /// If the player is held hostage in the tower
        public bool IsLocked(Player player)
        {
            if (player is null || player.IsHost || string.IsNullOrEmpty(player.UserId))
                return false;

            return RequiresVerification(player.UserId) && !_plugin.Store.IsVerified(player.UserId, Config.RulesVersion);
        }

        private string Format(string text) => text.Replace("{command}", Config.AcceptCommand);
    }
}
