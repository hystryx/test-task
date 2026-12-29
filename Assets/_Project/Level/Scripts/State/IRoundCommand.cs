namespace TreasureHunt.Level
{
    public interface IRoundCommand
    {
        RoundState Apply(RoundState state);
    }
}
