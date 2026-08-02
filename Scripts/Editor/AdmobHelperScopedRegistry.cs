using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace AdmobHelper.EditorTools
{
    public static class AdmobHelperScopedRegistry
    {
        private const string OpenUpmUrl = "https://package.openupm.com";
        private const string OpenUpmName = "package.openupm.com";

        public static void EnsureScopes(string[] scopes)
        {
            if (scopes == null || scopes.Length == 0) return;

            var manifestPath = Path.Combine(Application.dataPath, "..", "Packages", "manifest.json");
            manifestPath = Path.GetFullPath(manifestPath);
            if (!File.Exists(manifestPath)) return;

            var text = File.ReadAllText(manifestPath);
            var registryMatch = Regex.Match(text, "\\{[^{}]*\"url\"\\s*:\\s*\"" + Regex.Escape(OpenUpmUrl) + "\"[^{}]*\\}", RegexOptions.Singleline);

            if (!registryMatch.Success)
            {
                var scopesJson = ScopesArrayJson(scopes);
                var newEntry = "{\n      \"name\": \"" + OpenUpmName + "\",\n      \"url\": \"" + OpenUpmUrl + "\",\n      \"scopes\": " + scopesJson + "\n    }";

                if (Regex.IsMatch(text, "\"scopedRegistries\"\\s*:\\s*\\["))
                    text = Regex.Replace(text, "(\"scopedRegistries\"\\s*:\\s*\\[)", "$1\n    " + newEntry + ",", RegexOptions.Singleline);
                else
                    text = Regex.Replace(text, "^\\s*\\{", "{\n  \"scopedRegistries\": [\n    " + newEntry + "\n  ],", RegexOptions.Singleline);
            }
            else
            {
                var entryText = registryMatch.Value;
                var existingScopes = new List<string>();
                var scopesMatch = Regex.Match(entryText, "\"scopes\"\\s*:\\s*\\[(.*?)\\]", RegexOptions.Singleline);
                if (scopesMatch.Success)
                    foreach (Match m in Regex.Matches(scopesMatch.Groups[1].Value, "\"(.*?)\""))
                        existingScopes.Add(m.Groups[1].Value);

                var missing = new List<string>();
                foreach (var s in scopes)
                    if (!existingScopes.Contains(s)) missing.Add(s);

                if (missing.Count > 0)
                {
                    existingScopes.AddRange(missing);
                    var newScopesJson = ScopesArrayJson(existingScopes.ToArray());
                    var newEntryText = scopesMatch.Success
                        ? entryText.Replace(scopesMatch.Value, "\"scopes\": " + newScopesJson)
                        : entryText.Substring(0, entryText.Length - 1) + ", \"scopes\": " + newScopesJson + "}";
                    text = text.Replace(entryText, newEntryText);
                }
            }

            File.WriteAllText(manifestPath, text);
            UnityEditor.AssetDatabase.Refresh();
        }

        private static string ScopesArrayJson(string[] scopes)
        {
            var parts = new List<string>();
            foreach (var s in scopes) parts.Add("\"" + s + "\"");
            return "[" + string.Join(", ", parts) + "]";
        }
    }
}
