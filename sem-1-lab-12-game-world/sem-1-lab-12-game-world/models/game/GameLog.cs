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
            int playerHealth
            )
        {
            builder.Append($"Ход {steps}")
                .Append(" | ")
                .Append($"({X},{Y})")
                .Append(" | ")
                .Append(actionLog)
                .Append(Environment.NewLine);
        }
        public static string[] ExportLogLines(this StringBuilder builder)
        {
            string[] cookedLog = builder.ToString().Split('\n');
            return cookedLog;
        }
        public static void FinishAndExport(this StringBuilder builder, string logFilePath, int playerHealth)
        {
            builder.Append($"Итоговое здоровье {playerHealth}");
            File.WriteAllText(logFilePath, builder.ToString());
        }
    }
}
