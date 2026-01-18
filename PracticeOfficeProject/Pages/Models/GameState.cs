public class GameState
{
    public int UserScore { get; set; } = 0;
    public int ComputerScore { get; set; } = 0;

    public int UserPokemonId { get; set; }
    public int ComputerPokemonId { get; set; }

    public bool StatsRevealed { get; set; } = false;
    public string SelectedStat { get; set; }

    public bool UserTurnToChooseStat { get; set; } = true;
}
