using System.Collections.Generic;
using System.ComponentModel;
using AcceptRules.Features;

namespace AcceptRules
{
    // The Config of hell or something (look at it)
    public class Config
    {
        [Description("Whether the plugin is active. If 'false', nothing happens.")]
        public bool IsEnabled { get; set; } = true;

        [Description("Write debug messages to the server console.")]
        public bool Debug { get; set; } = false;

        [Description("Only UserIds ending with one of these suffixes must accept the rules. " +
                     "'@northwood' (staff) is intentionally NOT included and does not have to accept anything.")]
        public List<string> VerificationDomains { get; set; } = new List<string>
        {
            "@steam",
            "@discord",
        };

        [Description("The command (client console, with '.' in front) players use to accept the rules.")]
        public string AcceptCommand { get; set; } = "acceptrules";

        [Description("Rules version. If this is changed, all players must accept the rules again.")]
        public string RulesVersion { get; set; } = "1.0";

        // Tower (thinking I do ---------- Tower ---------- so it looks fancier, I wont)

        [Description("Position inside the tower where not-yet-verified players are placed as Tutorial.")]
        public PositionConfig TowerSpawnPosition { get; set; } = new PositionConfig(-15.7775f, 314.462f, -31.6935f);

        [Description("Position of the info text inside the tower.")]
        public PositionConfig TowerTextPosition { get; set; } = new PositionConfig(-15.7775f, 314.875f, -27.777f);

        [Description("Rotation of the info text (Euler angles x/y/z in degrees). Use this to turn the text towards the player.")]
        public PositionConfig TowerTextRotation { get; set; } = new PositionConfig(0f, 0f, 0f);

        [Description("Text shown inside the tower. {command} is replaced with the accept command.")]
        public string TowerText { get; set; } =
            "<b>Welcome!</b>\n" +
            "Please read the server rules:\n" +
            "Press <color=yellow>ESC</color> and open <color=yellow>Server Info</color>.\n\n" +
            "Once you accept the rules, type\n" +
            "<color=green>.{command}</color> in the console (~ / ö).\n\n" +
            "Only then can you play.";

        [Description("Size of the text area in TMP units (width/height) - controls word wrapping, NOT in meters! " +
                     "If the width is too small, every character wraps individually. Keep it wide to avoid wrapping.")]
        public PositionConfig TowerTextSize { get; set; } = new PositionConfig(900f, 500f, 0f);

        [Description("Physical size (scale) of the text in the world. At scale 1 the text is huge! " +
                     "Make it smaller until it fits into the room (e.g. 0.15 - 0.25).")]
        public PositionConfig TowerTextScale { get; set; } = new PositionConfig(0.25f, 0.25f, 0.25f);

        // Messages (I still won't)

        [Description("Broadcast shown on join for non-verified players. {command} is replaced.")]
        public string JoinBroadcast { get; set; } =
            "<b>Please read the rules (ESC -> Server Info)</b>\nand type <color=green>.{command}</color> to accept them.";

        [Description("Duration of the join broadcast in seconds.")]
        public ushort JoinBroadcastDuration { get; set; } = 20;

        [Description("Message shown when a player has successfully accepted the rules.")]
        public string AcceptedMessage { get; set; } =
            "Thank you! You have accepted the rules and can now play.";

        [Description("Message shown when a player uses the command although they do not (no longer) need to verify.")]
        public string AlreadyAcceptedMessage { get; set; } =
            "You do not (no longer) need to accept the rules.";
    }
}
