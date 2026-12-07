namespace HappyGame.Game;

public sealed class BadgeCipher
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public int Shift { get; } = Random.Shared.Next(2, 8);
    public string Code { get; } = new(Random.Shared.GetItems(Alphabet.ToCharArray(), 4));
    public string Print => new(Code.Reverse().Select(c => Alphabet[(Alphabet.IndexOf(c) + Shift) % 26]).ToArray());
    public bool Accepts(string name) => name.Length >= 8 && name.EndsWith("-" + Code + "!", StringComparison.Ordinal);
}