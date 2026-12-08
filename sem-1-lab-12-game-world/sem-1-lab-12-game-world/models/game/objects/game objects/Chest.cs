using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game.objects
{
    public class Chest : GameObject
    {
        public bool IsOpened;

        public override char MapSymbol => IsOpened ? 'c' : 'C';

        public override string Interact(Player player)
        {
            if (!IsOpened)
            {
                IsOpened = true;
                return "Сундук открыт.";
            }
            return "Сундук уже открыт.";
        }

        public Chest(bool isOpened, ReplayCell position) : base(position) 
        {
            IsOpened = isOpened;
        }
    }
}
