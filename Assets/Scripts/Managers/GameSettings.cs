public enum GameMode
{
    TargetChallenge,
    GoalkeeperChallenge
}

public static class GameSettings
{
    public static GameMode SelectedMode =
        GameMode.TargetChallenge;
}