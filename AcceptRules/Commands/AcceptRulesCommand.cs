using System;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace AcceptRules.Commands
{
    
    // this is important for the command :O
    [CommandHandler(typeof(ClientCommandHandler))]
    public class AcceptRulesCommand : ICommand
    {
        public string Command => Plugin.Instance?.Config.AcceptCommand ?? "acceptrules";

        public string[] Aliases => new[] { "rules", "acceptrule" };

        public string Description => "Accepts the server rules so you can play.";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            Plugin? plugin = Plugin.Instance;
            if (plugin is null)
            {
                response = "The plugin is currently not active.";
                return false;
            }

            Player? player = Player.Get(sender);
            if (player is null || string.IsNullOrEmpty(player.UserId))
            {
                response = "This command can only be used by players in-game.";
                return false;
            }

            // Already verified or not required to verify at all (like thoose cool Northwood guys :) ).
            if (!plugin.Handlers.RequiresVerification(player.UserId) || plugin.Store.IsVerified(player.UserId, plugin.Config.RulesVersion))
            {
                response = plugin.Config.AlreadyAcceptedMessage;
                return true;
            }

            plugin.Handlers.Accept(player);
            plugin.LogDebug($"{player.Nickname} ({player.UserId}) accepted the rules.");

            response = plugin.Config.AcceptedMessage;
            return true;
        }
    }
}
