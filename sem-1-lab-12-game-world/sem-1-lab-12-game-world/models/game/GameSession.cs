using sem_1_lab_12_game_world.models.game.objects;
using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game
{
    public class GameSession : IReplaySession
    {
        private string _logFilePath;
        private World _world;
        private List<(int x, int y)> XYofInteractions;
        private List<ReplayFrame> Frames;

        private int _step;
        private StringBuilder _log;

        public GameSession(string worldDir, string interactionsFilePath, string logFilePath)
        {
            _log = new StringBuilder();
            _logFilePath = logFilePath;
            _step = -1;
            _world = World.Load(worldDir);
            Frames = new List<ReplayFrame>();

            string[] linesOfInteractions = File.ReadAllLines(interactionsFilePath);
            List<(int x, int y)> list = new List<(int x, int y)>();
            for (int i = 0; i < linesOfInteractions.Length; i++)
            {
                string line = linesOfInteractions[i];
                string[] coordinateParts = line.Split('|');
                int x = int.Parse(coordinateParts[0]);
                int y = int.Parse(coordinateParts[1]);
                list.Add((x, y));
            }
            XYofInteractions = list;
        }

        public ReplayFrame GetFrame()
        {
            if (_step == -1)
            {
                return new ReplayFrame
                    (_world.Render(),
                    _world.player.GetHealth(),
                    0,
                    XYofInteractions.Count,
                    null,
                    _log.ToString()
                    );
            }
            return Frames[_step];
        }

        public void Step()
        {
            if (_step < XYofInteractions.Count - 1)
            {
                _step++;
                (int x, int y) = XYofInteractions[_step];
                string actionLog = _world.MakeTurn(x, y);
                GameLog.AppendGameEvent(_log, _step + 1, x, y, actionLog, _world.player.GetHealth());
                Frames.Add(new ReplayFrame
                    (_world.Render(),
                    _world.player.GetHealth(),
                    _step + 1,
                    XYofInteractions.Count,
                    new ReplayCell(x, y),
                    _log.ToString()));
                if (_step == XYofInteractions.Count - 1)
                {
                    GameLog.FinishAndExport(_log, _logFilePath, _world.player.GetHealth());
                }
            }
        }
    }
}
