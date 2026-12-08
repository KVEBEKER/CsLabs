using sem_1_lab_12_game_world.models.game.objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game
{
    public static class GameLog
    {
        public static void AppendGameEvent(
            this StringBuilder builder, 
            int steps, 
            int X, 
            int Y, 
            string actionLog,
            int playerHealth,
            bool isFinal
            )
        {
            builder.Append($"Ход {steps}")
                .Append(" | ")
                .Append($"({X},{Y})")
                .Append(" | ")
                .Append(actionLog)
                .Append(Environment.NewLine);
            if (isFinal)
            {
                builder.Append($"Итоговое здоровье {playerHealth}");
            }
        }
        public static string[] ExportLogLines(this StringBuilder builder)
        {
            string[] cookedLog = builder.ToString().Split('\n');
            return cookedLog;
        }
    }
}
