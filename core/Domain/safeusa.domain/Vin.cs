using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain
{
    public sealed record Vin
    {
        public const int Length = 17;

        public string Value { get; }

        public Vin(string value)
        {
            var v = value?.Trim().ToUpperInvariant() ?? "";
            if (!IsValid(v))
                throw new DomainException("VIN must be 17 characters and cannot contain I, O or Q.");
            Value = v;
        }

        /// <summary>Null or blank input gives null, so optional VINs read cleanly.</summary>
        public static Vin? FromOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : new Vin(value);

        /// <summary>The single VIN rule, reused by FluentValidation in the Application layer.</summary>
        public static bool IsValid(string? value)
        {
            if (value is null) return false;
            var v = value.Trim().ToUpperInvariant();
            return v.Length == Length &&
                   v.All(c => char.IsAsciiLetterOrDigit(c) && c is not ('I' or 'O' or 'Q'));
        }

        public override string ToString() => Value;
    }
}
