namespace HappyGame.Game;

public sealed class SealAudit
{
    public static IReadOnlyList<string> Names { get; } = new[]{"Sun", "Leaf", "Bell", "Moon"};
    public int Round { get; private set; }
    public int Entered { get; private set; }
    public bool Done => Round == 3;
    public int[] Strip { get; private set; } = [];
    public SealAudit() => Deal();
    private void Deal()
    {
        Strip = Random.Shared.GetItems(new[]{0,1,2,3}, 4 + Round);
        Entered = 0;
    }
    public bool Stamp(int value)
    {
        if (Done) return false;
        int expected = Strip[Strip.Length - 1 - Entered];
        if (Round == 2) expected = (expected + 1) % Names.Count;
        if (value != expected){Entered=0;return false;}
        if (++Entered == Strip.Length){
            Round++;
            if(!Done) Deal();
        }
        return true;
    }
}