using System.Text;

namespace SnapLink.Api.Services;

public static class Base62Encoder
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static string Encode(long id)
    {
        if (id < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "The ID must be non-negative.");
        }

        if (id == 0)
        {
            return Alphabet[0].ToString();
        }

        var value = (ulong)id;
        var characters = new Stack<char>();

        while (value > 0)
        {
            characters.Push(Alphabet[(int)(value % 62)]);
            value /= 62;
        }

        return new string(characters.ToArray());
    }

    public static long Decode(string encoded)
    {
        ArgumentException.ThrowIfNullOrEmpty(encoded);

        ulong value = 0;

        foreach (var character in encoded)
        {
            var index = Alphabet.IndexOf(character);
            if (index < 0)
            {
                throw new ArgumentException("The value contains a character outside the Base62 alphabet.", nameof(encoded));
            }

            if (value > (ulong.MaxValue - (ulong)index) / 62)
            {
                throw new OverflowException("The encoded value is too large.");
            }

            value = (value * 62) + (ulong)index;
        }

        if (value > long.MaxValue)
        {
            throw new OverflowException("The encoded value is larger than a long.");
        }

        return (long)value;
    }
}
