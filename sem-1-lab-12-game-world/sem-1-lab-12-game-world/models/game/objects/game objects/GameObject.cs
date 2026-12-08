using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game.objects
{
    public abstract class GameObject
    {
        public ReplayCell Position;
        public abstract char MapSymbol { get; }

        public GameObject(ReplayCell position)
        {
            Position = position;
        }

        public abstract string Interact(Player player);
    }
}
