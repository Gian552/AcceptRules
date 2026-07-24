using System;
using AcceptRules.Features;
using AcceptRules.Handlers;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using UnityEngine;
using PlayerEvents = LabApi.Events.Handlers.PlayerEvents;
using ServerEvents = LabApi.Events.Handlers.ServerEvents;
using Logger = LabApi.Features.Console.Logger;

namespace AcceptRules
{
    public class Plugin : Plugin<Config>
    {
        public static Plugin? Instance { get; private set; }

        // List of userid's and stuff sigma bip bop
        public VerifiedStore Store { get; private set; } = null!;

        // Event Logic (trust me not helpful)
        public EventHandlers Handlers { get; private set; } = null!;

        private TextToy? _towerText;

        // Required Stuff for Labapi (or something)
        public override string Name => "AcceptRules";

        public override string Description => "Non-verified players must accept the rules in the tower before they can play.";

        public override string Author => "Gian";

        public override Version Version { get; } = new Version(1, 0, 0);

        public override Version RequiredApiVersion { get; } = new Version(1, 1, 0);

        public override void Enable()
        {
            Instance = this;
            Store = new VerifiedStore();
            Handlers = new EventHandlers(this);

            PlayerEvents.Joined += Handlers.OnJoined;
            PlayerEvents.ChangingRole += Handlers.OnChangingRole;
            PlayerEvents.ChangedRole += Handlers.OnChangedRole;
            ServerEvents.RoundRestarted += OnRoundRestarted;

            Logger.Info($"{Name} v{Version} has been enabled.");
        }

        public override void Disable()
        {
            PlayerEvents.Joined -= Handlers.OnJoined;
            PlayerEvents.ChangingRole -= Handlers.OnChangingRole;
            PlayerEvents.ChangedRole -= Handlers.OnChangedRole;
            ServerEvents.RoundRestarted -= OnRoundRestarted;

            DestroyTowerText();

            Handlers = null!;
            Instance = null;

            Logger.Info($"{Name} has been disabled.");
        }

        // Creates the Text in the tower :)
        public void EnsureTowerText()
        {
            if (_towerText != null)
                return;

            Vector3 pos = Config.TowerTextPosition.ToVector3();
            Quaternion rot = Quaternion.Euler(Config.TowerTextRotation.ToVector3());
            Vector3 scale = Config.TowerTextScale.ToVector3();
            _towerText = TextToy.Create(pos, rot, scale);
            _towerText.TextFormat = Config.TowerText.Replace("{command}", Config.AcceptCommand);

            Vector3 size = Config.TowerTextSize.ToVector3();
            _towerText.DisplaySize = new Vector2(size.x, size.y);

            LogDebug("Tower text created.");
        }
      
        private void DestroyTowerText()
        {
            if (_towerText == null)
                return;

            _towerText.Destroy();
            _towerText = null;
        }

        private void OnRoundRestarted() => DestroyTowerText();

        public void LogDebug(string message)
        {
            if (Config.Debug)
                Logger.Debug($"[AcceptRules] {message}");
        }
    }
}
