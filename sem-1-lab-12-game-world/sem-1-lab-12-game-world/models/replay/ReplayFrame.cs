namespace sem_1_lab_12_game_world.models.replay
{
    public sealed record ReplayFrame(
        IReadOnlyList<string> MapRows,
        int Health,
        int CompletedSteps,
        int TotalSteps,
        ReplayCell? LastTarget,
        string LogText
        );
}