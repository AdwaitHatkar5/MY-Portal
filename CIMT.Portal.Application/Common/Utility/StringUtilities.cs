using CIMT.Portal.Application.Common.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIMT.Portal.Application.Common.Utility;
public static class StringUtilities
{
    private static readonly char[] illegalCharacters = { '!', '@', '#' };
    private static readonly char[] toTrimCharacter = { ' ', '\n', '\t' };
    public static bool IsNullOrEmptyOrWhiteSpace(this string? input)
    {
        return string.IsNullOrWhiteSpace(input);
    }
    public static bool NotNullOrEmptyOrWhiteSpace(this string? input)
    {
        return string.IsNullOrWhiteSpace(input) is false;
    }

    public static bool ContainsIllegalCharacters(this string? input)
    {
        return input.Any(x=>illegalCharacters.Contains(x));
    }
    public static bool ContainsToTrimCharacters(this string? input)
    {
        return input.Any(x => toTrimCharacter.Contains(x));
    }

    public static bool ContainsDigit(this string? input)
    {
        foreach (char character in input)
        {
            if(char.IsDigit(character)) return true;
        }
        return false;
    }

    public static bool IsLengthInRange(this string? input, int lowerBound, int upperBound)
    {
        return input.Length >= lowerBound && input.Length <= upperBound;
    }

    public static bool LengthNotInRange(this string? input, int lowerBound, int upperBound)
    {
        return input.IsLengthInRange(lowerBound, upperBound) is false;
    }

    public static bool CaseInsensitiveEquals(this string? input, string? compareTo)
    {
        return string.Equals(input, compareTo, StringComparison.OrdinalIgnoreCase);
    }

    public static bool NotContains(this string? input, string? search) 
    {
        return input.Contains(search) is false;
    }

    public  static bool Contains(this string? input, params string[]? search)
    {
        foreach (string item in search)
        {
            if(input.Contains(item) is false) return false;
        }
        return true;
    }
}
