using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.replay
{
    public interface IReplaySession
    {
        ReplayFrame GetFrame();

        void Step();
    }
}
