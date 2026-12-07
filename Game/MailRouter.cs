namespace HappyGame.Game;

public sealed class MailRouter
{
    public const int Side = 4;
    private static readonly int[] Switches = Enumerable.Range(0, 16).Select(Mask).ToArray();
    // The graph starts at all lamps off. Each stored switch leads one move closer.
    private static readonly Dictionary<int, (int Distance, int Switch)> Paths = Explore();
    private readonly int initial;
    public int Lamps { get; private set; }
    public int Moves { get; private set; }
    public int NextSwitch => Paths[Lamps].Switch;
    public MailRouter()
    {
        var starts = Paths.Where(x => x.Value.Distance >= 6).Select(x => x.Key).ToArray();
        Lamps = initial = starts[Random.Shared.Next(starts.Length)];
    }
    public void Press(int index)
    {
        if (Lamps == 0 || index < 0 || index >= 16) return;
        Lamps ^= Switches[index];
        Moves++;
    }
    public void Reset(){ Lamps = initial; Moves = 0; }
    private static int Mask(int index)
    {
        int row = index / Side, col = index % Side, mask = 0;
        for (int i = 0; i < Side * Side; i++)
            if (Math.Abs(i / Side - row) + Math.Abs(i % Side - col) <= 1) mask |= 1 << i;
        return mask;
    }
    private static Dictionary<int, (int Distance, int Switch)> Explore()
    {
        var paths = new Dictionary<int, (int Distance, int Switch)> { [0] = (0, -1) };
        var queue = new Queue<int>();
        queue.Enqueue(0);
        while (queue.TryDequeue(out int state))
            for (int i = 0; i < Switches.Length; i++)
            {
                int neighbor = state ^ Switches[i];
                if (paths.TryAdd(neighbor, (paths[state].Distance + 1, i))) queue.Enqueue(neighbor);
            }
        return paths;
    }
}