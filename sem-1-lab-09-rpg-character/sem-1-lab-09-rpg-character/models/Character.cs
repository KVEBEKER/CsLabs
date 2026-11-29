using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace sem_1_lab_09_rpg_character.models
{
    public class Character
    {
        //
        private readonly string name;
        private string className;
        private int level;
        private int experience;
        //
        private readonly int maxHealth;
        private int health;
        private int maxMana;
        private int mana;
        private int strength;
        private int defense;
        //
        private int gold;
        private List<string> inventory;

        public Character(string name, string className, int maxHealth)
        {
            if (maxHealth < 1)
            {
                throw new ArgumentException("Максимальное здоровье не должно быть меньше или равно 0!");
            }
            this.name = name;
            this.className = className;
            this.level = 1;
            this.experience = 0;

            this.maxHealth = maxHealth;
            this.health = maxHealth;
            if (this.className == "Mage") this.maxMana = 200; else this.maxMana = 100;
            this.mana = this.maxMana;
            this.strength = 1;
            this.defense = 1;

            this.gold = 0;
            this.inventory = new List<string>();
        }

        private Character(
            string strName, string strClassName, int maxHealth,
            int level, int experience, int gold,
            int strength, int defense)
        {
            this.name = strName;
            this.className = strClassName;
            this.maxHealth = maxHealth;
            this.health = maxHealth;
            this.maxMana = className == "Mage" ? 200 : 100;
            this.mana = this.maxMana;
            this.level = level;
            this.experience = experience;
            this.gold = gold;
            this.strength = strength;
            this.defense = defense;
            this.inventory = new List<string>();
        }

        //Перевел метод в статический
        public static Character LoadFromFileShort(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException();
            }
            string line = File.ReadAllText(path);
            //
            string[] cookedLine = line.Split('|');
            if (cookedLine.Length < 8)
            {
                throw new FormatException("Недостаточно параметров в файле");
            }
            string strName = cookedLine[0];
            string strClassName = cookedLine[1];
            string strMaxHealth = cookedLine[2];
            string strLevel = cookedLine[3];
            string strExperience = cookedLine[4];
            string strGold = cookedLine[5];
            string strStrength = cookedLine[6];
            string strDefense = cookedLine[7];
            //
            if (string.IsNullOrWhiteSpace(strName))
            {
                throw new ArgumentNullException("Название персонажа пустое");
            }
            if (string.IsNullOrWhiteSpace(strClassName))
            {
                throw new ArgumentNullException("Название класса пустое");
            }
            if (!int.TryParse(strMaxHealth, out int maxHealth) || maxHealth <= 0)
            {
                throw new FormatException("Некорректное здоровье");
            }
            if (!int.TryParse(strLevel, out int level) || level <= 0)
            {
                throw new FormatException("Некорректный уровень");
            }
            if (!int.TryParse(strExperience, out int experience) && experience < 0)
            {
                throw new FormatException("Некорректное количество опыта");
            }
            if (!int.TryParse(strGold, out int gold) || gold < 0)
            {
                throw new FormatException("Некорректное количество золота");
            }
            if (!int.TryParse(strStrength, out int strength) || strength <= 0)
            {
                throw new FormatException("Некорректная сила");
            }
            if (!int.TryParse(strDefense, out int defense) || defense <= 0)
            {
                throw new FormatException("Некорректная защита");
            }
            //Создал персонажа через приватный конструктор
            Character character = new Character(
                strName, strClassName, maxHealth,
                level, experience, gold,
                strength, defense
                );
            return character;
        }

        public string GetName()
        {
            return name;
        }
        public string GetClassName()
        {
            return className;
        }
        public (int MaxHealth, int Health) GetHealth()
        {
            return (maxHealth, health);
        }
        public (int MaxMana, int Mana) GetMana()
        {
            return (maxMana, mana);
        }
        public int GetLevel()
        {
            return level;
        }
        public int GetExperience()
        {
            return experience;
        }

        public int GetGold()
        {
            return gold;
        }
        public int GetStrength()
        {
            return strength;
        }
        public int GetDefense()
        {
            return defense;
        }
        public List<string> GetInventory()
        {
            return inventory;
        }

        public int TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }
            if (health <= damage)
            {
                health = 0;
                return -1;
            }
            health -= damage;
            return 0;
        }
        public int Heal(int healing)
        {
            if (healing < 0)
            {
                throw new ArgumentException("Восстановление не может быть отрицательным");
            }
            try
            {
                int sum = checked(health + healing);
            }
            catch
            {
                health = maxHealth;
                return -1;
            }
            if (health + healing > maxHealth || health + healing > int.MaxValue)
            {
                health = maxHealth;
                return -1;
            }
            health += healing;
            return 0;
        }

        public void AddExperience(int exp)
        {
            if (exp < 0)
            {
                throw new ArgumentException("Количество опыта не может быть отрицательным");
            }
            try
            {
                int sum = checked(experience + exp);
            }
            catch
            {
                throw new OverflowException("Сумма переполнила стек.");
            }
            experience += exp;
        }
        public int AddMana(int mana)
        {
            if (mana < 0)
            {
                throw new ArgumentException("Количество маны не может быть отрицательным");
            }
            try
            {
                int sum = checked(this.mana + mana);
            }
            catch
            {
                throw new OverflowException("Сумма переполнила стек.");
            }
            if (this.mana + mana > maxMana)
            {
                mana = maxMana;
                return -1;
            }
            this.mana += mana;
            return 0;
        }
        public void AddGold(int gold)
        {
            if (gold < 0)
            {
                throw new ArgumentException("Ты не можешь получить отрицательное количество золота");
            }
            try
            {
                int sum = checked(this.gold + gold);
            }
            catch
            {
                throw new OverflowException("Сумма переполнила стек. Произошла инфляция ).");
            }
            this.gold += gold;
        }
        public void SpendGold(int spentGold)
        {
            if (spentGold < 0)
            {
                throw new ArgumentException("Ты не можешь потратить отрицательное количество золота");
            }
            if (gold - spentGold < 0)
            {
                throw new ArgumentException("Ты не можешь потратить больше чем у тебя есть золота. Никаких долгов =(");
            }
            gold -= spentGold;
        }
        public void AddItem(string item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("Нельзя добавить пустой предмет");
            }
            if (item.Contains("|"))
            {
                throw new FormatException("Некорректное название предмета");
            }
            inventory.Add(item);
        }
        public void UseItem(int index)
        {
            string itemFromInventory = inventory[index];
            if (itemFromInventory == null)
            {
                throw new ArgumentNullException("Этого предмета нет");
            }
            switch (itemFromInventory)
            {
                case "Зелье леченья":
                    Heal(30);
                    break;
                case "Зелье маны":
                    AddMana(50);
                    break;
                case "Зелье опыта":
                    AddExperience(1000);
                    break;
                default:
                    throw new InvalidCastException("Этот предмет нельзя использовать");
                    break;
            }
            inventory.Remove(itemFromInventory);
        }

        public void LevelUp()
        {
            int levelUpRequireExp = level * level * 1000;
            if (experience >= levelUpRequireExp)
            {
                level++;
                experience -= levelUpRequireExp;
            }
            else
            {
                throw new InvalidCastException($"Слишком мало опыта, требуется ещё {levelUpRequireExp - experience} опыта");
            }
        }
    }
}
