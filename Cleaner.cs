using System;
using System.Collections.Generic;

namespace LinkCleaner
{
    static class Cleaner
    {
        static readonly HashSet<string> Trackers = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "fbclid", "gclid", "dclid", "msclkid", "yclid", "ttclid", "igshid",
            "mc_cid", "mc_eid", "_hsenc", "_hsmi"
        };

        static readonly HashSet<string> SignatureKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "signature", "sig", "x-amz-signature", "x-goog-signature", "oauth_signature",
            "x-amz-credential", "x-goog-credential"
        };

        static string Name(string parameter)
        {
            int equals = parameter.IndexOf('=');
            return Uri.UnescapeDataString(equals < 0 ? parameter : parameter.Substring(0, equals));
        }

        public static string Clean(string input, out List<string> removed)
        {
            removed = new List<string>();
            string url = input.Trim();
            Uri parsed;
            if (!Uri.TryCreate(url, UriKind.Absolute, out parsed) || !parsed.IsWellFormedOriginalString() || parsed.Host.Length == 0 ||
                (parsed.Scheme != "https" && parsed.Scheme != "http"))
                throw new FormatException("Вставьте полную ссылку, начинающуюся с http:// или https://.");

            int hash = url.IndexOf('#');
            string fragment = hash < 0 ? "" : url.Substring(hash);
            string beforeFragment = hash < 0 ? url : url.Substring(0, hash);
            int question = beforeFragment.IndexOf('?');
            if (question < 0) return url;

            string[] parameters = beforeFragment.Substring(question + 1).Split('&');
            var kept = new List<string>();
            foreach (string parameter in parameters)
                if (SignatureKeys.Contains(Name(parameter))) return url;
            foreach (string parameter in parameters)
            {
                string name = Name(parameter);
                if (name.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) || Trackers.Contains(name))
                    removed.Add(name);
                else kept.Add(parameter);
            }

            if (removed.Count == 0) return url;
            return beforeFragment.Substring(0, question) +
                (kept.Count == 0 ? "" : "?" + string.Join("&", kept)) + fragment;
        }
    }
}
