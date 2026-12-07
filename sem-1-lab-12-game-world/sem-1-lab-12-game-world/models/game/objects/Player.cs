using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game.objects
{
    public class Player
    {
        private int MaxHealth;
        private int Health;
        public ReplayCell Position;

        public Player(int health, ReplayCell position)
        {
            MaxHealth = health;
            Health = health;
            Position = position;
        }
        public int GetHealth()
        {
            return Health;
        }
        public void Damage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }
            if (Health <= damage)
            {
                Health = 0;
                return;
            }
            Health -= damage;
            return;
        }
        public void Heal(int heal)
        {
            if (heal < 0)
            {
                throw new ArgumentException("Восстановление не может быть отрицательным");
            }
            if (Health + heal > MaxHealth || int.MaxValue - heal < Health)
            {
                Health = MaxHealth;
                return;
            }
            Health += heal;
            return;
        }
    }
}
