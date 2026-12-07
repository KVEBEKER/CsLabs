using sem_1_lab_12_game_world.models;
using sem_1_lab_12_game_world.models.game;
using sem_1_lab_12_game_world.models.replay;

namespace sem_1_lab_12_game_world
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameSession gameSession = new GameSession("./txt/world.txt", "./txt/interactions.txt", "./txt/game.log");
            ReplayScreen.Run(gameSession);
            //ReplayScreen.Run(new DemoSession());
        }
    }
}
