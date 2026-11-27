using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public static partial class TextNormalizer
    {
        /// <summary>"  toyota  " -> "TOYOTA", "Grand  Cherokee" -> "GRAND CHEROKEE".</summary>
        public static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return Spaces().Replace(value.Trim(), " ").ToUpperInvariant();
        }

        [GeneratedRegex(@"\s+")]
        private static partial Regex Spaces();
    }
}
