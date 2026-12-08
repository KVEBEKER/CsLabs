using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game.objects
{
    public class Monster : GameObject
    {
        private int Damage;
        public override char MapSymbol => 'M';
        public override string Interact(Player player)
        {
            player.Damage(Damage);
            return $"Монстр нанёс {Damage} урона. Здоровье: {player.GetHealth()}.";
        }
        public Monster(int damage, ReplayCell position) : base(position) 
        {
            Damage = damage;
        }
    }
}
