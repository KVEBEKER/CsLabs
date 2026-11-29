using Microsoft.VisualBasic;
using sem_1_lab_09_rpg_character.models;

namespace sem_1_lab_09_rpg_character
{
    internal class Program
    {
        private static string _characterDir = "./characters/character.txt";
        private static Character _character = new Character("1", "1", 1);
        static void Main(string[] args)
        {
            if (File.Exists(_characterDir))
            {
                try
                {
                    _character = Character.LoadFromFileShort(_characterDir);
                }
                catch (FileNotFoundException ex)
                {
                    Console.WriteLine("Файл не найден");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Персонаж не корректен: {ex.Message}");
                    return;
                }

                bool cycle = true;
                while (cycle)
                {
                    // Появление сообщения меню
                    Console.Clear();
                    Console.WriteLine("РПГ-Персонаж");
                    Console.WriteLine("Введите цифру для выбора опции");
                    Console.WriteLine("");
                    Console.WriteLine("1 - Показать информацию о персонаже");
                    Console.WriteLine("2 - Получить урон");
                    Console.WriteLine("3 - Восстановить здоровье");
                    Console.WriteLine("4 - Получить опыт");
                    Console.WriteLine("5 - Получить золото");
                    Console.WriteLine("6 - Потратить золото");
                    Console.WriteLine("7 - Повысить уровень");
                    Console.WriteLine("8 - Использовать предмет");
                    Console.WriteLine("0 - Выход");
                    Console.WriteLine("");
                    string buffer = Console.ReadLine();
                    switch (buffer)
                    {
                        case "1":
                            RevealCharInfo();
                            break;
                        case "2":
                            CharDamage();
                            break;
                        case "3":
                            CharHeal();
                            break;
                        case "4":
                            CharGainExperience();
                            break;
                        case "5":
                            CharGainGold();
                            break;
                        case "6":
                            CharSpendGold();
                            break;
                        case "7":
                            CharLevelUp();
                            break;
                        case "8":
                            CharUseItem();
                            break;
                        case "0":
                            cycle = false;
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Файл не была найдена.");
            }
        }

        private static void RevealCharInfo()
        {
            Console.Clear();
            Console.WriteLine($"Имя: {_character.GetName()}");
            Console.WriteLine($"Класс: {_character.GetClassName()}");
            Console.WriteLine($"Здоровье: {_character.GetHealth().Health}|{_character.GetHealth().MaxHealth}");
            Console.WriteLine($"Мана: {_character.GetMana().Mana}|{_character.GetMana().MaxMana}");
            Console.WriteLine($"Уровень: {_character.GetLevel()}");
            Console.WriteLine($"Опыт: {_character.GetExperience()}");
            Console.WriteLine($"Сила: {_character.GetStrength()}");
            Console.WriteLine($"Защита: {_character.GetDefense()}");
            Console.WriteLine($"Золото: {_character.GetGold()}");
            Console.WriteLine($"Предметы:");
            foreach (string item in _character.GetInventory())
            {
                Console.WriteLine(item);
            }
            Console.ReadKey();
        }

        private static void CharDamage()
        {
            Console.Clear();
            if (_character.GetHealth().Health == 0)
            {
                Console.WriteLine("Персонаж уже мертв (");
                Console.ReadKey();
                return;
            }
            string buffer = "";
            Console.WriteLine("Введите количество полученного урона:");
            try
            {
                buffer = Console.ReadLine();
                int damage = int.Parse(buffer);
                if (_character.TakeDamage(damage) == -1)
                {
                    Console.WriteLine("Персонаж умер (");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }

        private static void CharHeal()
        {
            Console.Clear();
            if (_character.GetHealth().Health == _character.GetHealth().MaxHealth)
            {
                Console.WriteLine("У персонажа уже максимальное количество здоровье");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            try
            {
                int healing = InputInt("Введите количество восстановления здоровья:");
                if (_character.Heal(healing) == -1)
                {
                    Console.WriteLine("Здоровье достигло максимума");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }

        private static void CharGainExperience()
        {
            Console.Clear();
            string buffer = "";
            try
            {
                int experience = InputInt("Введите количество полученного опыта:");
                _character.AddExperience(experience);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static void CharGainGold()
        {
            Console.Clear();
            try
            {
                int gold = InputInt("Введите количество полученного золота:");
                _character.AddGold(gold);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static void CharSpendGold()
        {
            Console.Clear();
            string buffer = "";
            Console.WriteLine($"Выберите предмет, который хотите купить (У вас {_character.GetGold()} золота):");
            Console.WriteLine("1 - Зелье леченья (100 золота)");
            Console.WriteLine("2 - Зелье маны (75 золота)");
            Console.WriteLine("3 - Зелье опыта (250 золота)");
            try
            {
                buffer = Console.ReadLine();
                switch (buffer)
                {
                    case "1":
                        int healPotionCost = 100;
                        string healPotionName = "Зелье леченья";
                        _character.SpendGold(healPotionCost);
                        _character.AddItem(healPotionName);
                        break;
                    case "2":
                        int manaPotionCost = 75;
                        string manaPotionName = "Зелье маны";
                        _character.SpendGold(manaPotionCost);
                        _character.AddItem(manaPotionName);
                        break;
                    case "3":
                        int expPotionCost = 250;
                        string expPotionName = "Зелье опыта";
                        _character.SpendGold(expPotionCost);
                        _character.AddItem(expPotionName);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static void CharLevelUp()
        {
            try
            {
                _character.LevelUp();
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static void CharUseItem()
        {
            if(_character.GetInventory().Count == 0)
            {
                Console.WriteLine("Инвентарь пустой");
                Console.ReadKey();
                return;
            }
            try
            {
                Console.WriteLine("Какой предмет хотите использовать?");
                string buffer = "";
                List<string> items = _character.GetInventory();
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i+1} - {items[i]}");
                }
                buffer = Console.ReadLine();
                int number = int.Parse(buffer) - 1;
                _character.UseItem(number);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static int InputInt(string hint)
        {
            Console.WriteLine(hint);
            string buffer = Console.ReadLine();
            if(!int.TryParse(buffer, out int value))
            {
                throw new ArgumentException("Ввод не корректен");
            }
            return value;
        }
    }
}
