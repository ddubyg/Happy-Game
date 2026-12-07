namespace HappyGame.Game;

public sealed class SecurityDial
{
    private readonly string secret = new(Random.Shared.GetItems("123456".ToCharArray(), 4));
    public record Reading(string Guess, int Exact, int Misplaced);
    public List<Reading> History { get; } = [];
    public bool Open => History.LastOrDefault()?.Exact == 4;
    public static Reading Score(string secret, string guess)
    {
        int exact = secret.Zip(guess).Count(pair => pair.First == pair.Second);
        int common = "123456".Sum(c => Math.Min(secret.Count(x => x == c), guess.Count(x => x == c)));
        return new(guess, exact, common - exact);
    }
    public string? TryGuess(string guess)
    {
        if (Open) return null;
        if (guess.Length != 4 || guess.Any(c => c < '1' || c > '6')) return "Enter four digits from 1 to 6 on the dial.";
        if (History.Any(r => r.Guess == guess)) return "You already tested that code. The reading is in your log.";
        History.Add(Score(secret, guess));
        return null;
    }
}