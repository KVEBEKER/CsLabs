using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game.objects
{
    public class Campfire : GameObject
    {
        private int CampHeal;

        public override char MapSymbol => 'F';

        public override string Interact(Player player)
        {
            player.Heal(CampHeal);
            return $"Костер излечил на {CampHeal}. Здоровье: {player.GetHealth()}.";
        }

        public Campfire(int campHeal, ReplayCell position) : base(position)
        {
            CampHeal = campHeal;
        }
    }
}
