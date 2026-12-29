namespace TreasureHunt.Level
{
    public interface ICommand
    {
        RoundState Apply(RoundState state);
    }
}
