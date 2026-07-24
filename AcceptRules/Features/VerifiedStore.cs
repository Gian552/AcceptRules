using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LabApi.Loader.Features.Paths;
using Logger = LabApi.Features.Console.Logger;

namespace AcceptRules.Features
{
    // Stores the file
    public class VerifiedStore
    {
        private readonly Dictionary<string, VerifiedRecord> _records =
            new Dictionary<string, VerifiedRecord>(StringComparer.OrdinalIgnoreCase);

        private readonly string _filePath;

        public VerifiedStore()
        {
            _filePath = Path.Combine(PathManager.Configs.FullName, "AcceptRules_verified_ids.json");
            Load();
        }

        // If user is verified for rule version
        public bool IsVerified(string userId, string rulesVersion)
        {
            if (string.IsNullOrEmpty(userId))
                return false;

            return _records.TryGetValue(userId, out VerifiedRecord record)
                   && record.Accepted
                   && string.Equals(record.RulesVersion, rulesVersion, StringComparison.OrdinalIgnoreCase);
        }

        // Stores users sou... , I mean it stores their "acceptance" in the File.
        public void Add(string userId, string rulesVersion)
        {
            if (string.IsNullOrEmpty(userId))
                return;

            _records[userId] = new VerifiedRecord
            {
                Id = userId,
                Accepted = true,
                AcceptedAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                RulesVersion = rulesVersion,
            };

            Save();
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return;

                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return;

                if (!(MiniJson.Parse(json) is List<object?> array))
                    return;

                foreach (object? entry in array)
                {
                    if (!(entry is Dictionary<string, object?> obj))
                        continue;

                    VerifiedRecord record = new VerifiedRecord
                    {
                        Id = GetString(obj, "id"),
                        Accepted = GetBool(obj, "accepted"),
                        AcceptedAt = GetString(obj, "acceptedAt"),
                        RulesVersion = GetString(obj, "rulesVersion"),
                    };

                    if (!string.IsNullOrEmpty(record.Id))
                        _records[record.Id] = record;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"[AcceptRules] Failed to load the verification file: {ex}");
            }
        }

        private void Save()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("[");

                int i = 0;
                foreach (VerifiedRecord record in _records.Values)
                {
                    sb.AppendLine("  {");
                    sb.Append("    "); MiniJson.WriteString(sb, "id"); sb.Append(": ");
                    MiniJson.WriteString(sb, record.Id); sb.AppendLine(",");
                    sb.Append("    "); MiniJson.WriteString(sb, "accepted"); sb.Append(": ");
                    sb.Append(record.Accepted ? "true" : "false").AppendLine(",");
                    sb.Append("    "); MiniJson.WriteString(sb, "acceptedAt"); sb.Append(": ");
                    MiniJson.WriteString(sb, record.AcceptedAt); sb.AppendLine(",");
                    sb.Append("    "); MiniJson.WriteString(sb, "rulesVersion"); sb.Append(": ");
                    MiniJson.WriteString(sb, record.RulesVersion); sb.AppendLine();
                    sb.Append("  }").AppendLine(++i < _records.Count ? "," : string.Empty);
                }

                sb.Append("]");
                File.WriteAllText(_filePath, sb.ToString());
            }
            catch (Exception ex)
            {
                Logger.Error($"[AcceptRules] Failed to save the verification file: {ex}");
            }
        }

        private static string GetString(Dictionary<string, object?> obj, string key) =>
            obj.TryGetValue(key, out object? value) && value is string s ? s : string.Empty;

        private static bool GetBool(Dictionary<string, object?> obj, string key) =>
            obj.TryGetValue(key, out object? value) && value is bool b && b;
    }
}
