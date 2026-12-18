using System.Security.Cryptography;
using System.Text;

namespace Rps.Domain;

public sealed record Commitment(int ComputerIndex, string Key, string Hash)
{
    private const int KeySize = 32;

    public static Commitment Create(MoveSet moves)
    {
        var index = RandomNumberGenerator.GetInt32(moves.Count);
        var key = RandomNumberGenerator.GetBytes(KeySize);
        return new Commitment(index, Convert.ToHexStringLower(key), Compute(key, moves.Moves[index].Name));
    }

    private static string Compute(byte[] key, string move) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(move)));

    public static bool Verify(string hash, string keyHex, string move)
    {
        byte[] key;
        byte[] expected;
        try
        {
            key = Convert.FromHexString(keyHex.Trim());
            expected = Convert.FromHexString(hash.Trim());
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(move));
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
