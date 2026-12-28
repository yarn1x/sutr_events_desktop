using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public sealed class PasswordGenerator
{
    private const string LowerChars = "abcdefghijklmnopqrstuvwxyz";
    private const string UpperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";
    private const string Symbols = "!&*-_";

    private readonly int _randomPartLength;

    public PasswordGenerator(int randomPartLength = 6)
    {
        if (randomPartLength < 4)
            throw new ArgumentOutOfRangeException(nameof(randomPartLength), "Длина случайной части должна быть не меньше 4.");

        _randomPartLength = randomPartLength;
    }

    public string GeneratePassword(string raw)
    {
        string basePart = string.IsNullOrWhiteSpace(raw) ? string.Empty : NormalizeSurname(raw);

        if (basePart.Length == 0)
        {
            return GenerateRandomOnlyPassword(_randomPartLength + 4);
        }

        string styledSurname = basePart.ToUpper(); //ApplyCasePattern(basePart); // Заменить на закомментированный код, если хочется разного регистра в фамилии

        string randomPart = GenerateRandomString(_randomPartLength, LowerChars + UpperChars + Digits);
        string symbol = Symbols[GetSecureInt32(Symbols.Length)].ToString();

        var parts = new List<string> { styledSurname, randomPart, symbol };
        Shuffle(parts);

        var result = new StringBuilder();
        for (int i = 0; i < parts.Count; i++)
        {
            result.Append(parts[i]);
        }

        return result.ToString();
    }

    private static string GenerateRandomOnlyPassword(int length)
    {
        if (length < 4)
            length = 4;

        string allChars = LowerChars + UpperChars + Digits + Symbols;
        var chars = new List<char>(length)
        {
            LowerChars[GetSecureInt32(LowerChars.Length)],
            UpperChars[GetSecureInt32(UpperChars.Length)],
            Digits[GetSecureInt32(Digits.Length)],
            Symbols[GetSecureInt32(Symbols.Length)]
        };

        for (int i = chars.Count; i < length; i++)
        {
            chars.Add(allChars[GetSecureInt32(allChars.Length)]);
        }

        Shuffle(chars);

        char[] result = new char[chars.Count];
        chars.CopyTo(result, 0);
        return new string(result);
    }

    private static string NormalizeSurname(string input)
    {
        var sb = new StringBuilder(input.Length);

        foreach (char ch in input.Trim())
        {
            if (char.IsLetterOrDigit(ch))
            {
                string mapped = TransliterateChar(char.ToLowerInvariant(ch));
                sb.Append(mapped);
            }
        }

        return sb.ToString();
    }

    private static string ApplyCasePattern(string value)
    {
        char[] chars = value.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = (i % 2 == 0)
                ? char.ToUpperInvariant(chars[i])
                : char.ToLowerInvariant(chars[i]);
        }
        return new string(chars);
    }

    private static string GenerateRandomString(int length, string alphabet)
    {
        char[] result = new char[length];
        for (int i = 0; i < length; i++)
        {
            int index = GetSecureInt32(alphabet.Length);
            result[i] = alphabet[index];
        }
        return new string(result);
    }

    private static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = GetSecureInt32(i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    private static int GetSecureInt32(int maxExclusive)
    {
        if (maxExclusive <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));

        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] buffer = new byte[4];
            int maxValid = int.MaxValue - (int.MaxValue % maxExclusive);

            while (true)
            {
                rng.GetBytes(buffer);
                int value = BitConverter.ToInt32(buffer, 0) & int.MaxValue;
                if (value < maxValid)
                    return value % maxExclusive;
            }
        }
    }

    private static string TransliterateChar(char ch)
    {
        switch (ch)
        {
            case 'а': return "a";
            case 'б': return "b";
            case 'в': return "v";
            case 'г': return "g";
            case 'д': return "d";
            case 'е': return "e";
            case 'ё': return "yo";
            case 'ж': return "zh";
            case 'з': return "z";
            case 'и': return "i";
            case 'й': return "y";
            case 'к': return "k";
            case 'л': return "l";
            case 'м': return "m";
            case 'н': return "n";
            case 'о': return "o";
            case 'п': return "p";
            case 'р': return "r";
            case 'с': return "s";
            case 'т': return "t";
            case 'у': return "u";
            case 'ф': return "f";
            case 'х': return "kh";
            case 'ц': return "ts";
            case 'ч': return "ch";
            case 'ш': return "sh";
            case 'щ': return "shch";
            case 'ъ': return "";
            case 'ы': return "y";
            case 'ь': return "";
            case 'э': return "e";
            case 'ю': return "yu";
            case 'я': return "ya";
            default: return ch.ToString();
        }
    }
}