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
        private string _logDir;
        private bool _finished;
        private World _world;
        private List<(int x, int y)> XYofInteractions;

        private int _step;
        private StringBuilder _log;

        public GameSession(string worldDir, string interactionsDir, string logDir)
        {
            _log = new StringBuilder();
            _logDir = logDir;
            _step = -1;
            _finished = false;
            _world = World.Load(worldDir);

            string[] linesOfInteractions = File.ReadAllLines(interactionsDir);
            List<(int x, int y)> list = new List<(int x, int y)>();
            for (int i = 0; i < linesOfInteractions.Length; i++)
            {
                string line = linesOfInteractions[i];
                string[] cookedLine = line.Split('|');
                int x = int.Parse(cookedLine[0]);
                int y = int.Parse(cookedLine[1]);
                list.Add((x, y));
            }
            XYofInteractions = list;
        }

        public ReplayFrame GetFrame()
        {
            if (_finished)
            {
                return new ReplayFrame
                    (_world.Render(),
                     _world.player.GetHealth(),
                     _step + 1,
                     XYofInteractions.Count,
                     new ReplayCell(XYofInteractions[_step].x, XYofInteractions[_step].y),
                     _log.ToString());
            }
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
            int x = XYofInteractions[_step].x;
            int y = XYofInteractions[_step].y;
            string actionLog = _world.MakeTurn(x, y);
            GameLog.AppendGameEvent(_log, _step + 1, x, y, actionLog, _world.player.GetHealth(), _finished);
            if (_finished)
            {
                File.WriteAllLines(_logDir, GameLog.ExportLogLines(_log));
            }
            return new ReplayFrame
                (_world.Render(),
                _world.player.GetHealth(),
                _step + 1,
                XYofInteractions.Count,
                new ReplayCell(x, y),
                _log.ToString());
        }

        public void Step()
        {
            if (_step < XYofInteractions.Count - 1)
            {
                _step++;
                if (_step == XYofInteractions.Count - 1)
                {
                    _finished = true;
                }
            }
        }
    }
}
