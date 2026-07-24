namespace AcceptRules.Features
{
    public class VerifiedRecord
    {
        public string Id { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public string AcceptedAt { get; set; } = string.Empty;
        public string RulesVersion { get; set; } = string.Empty;
    }
}
