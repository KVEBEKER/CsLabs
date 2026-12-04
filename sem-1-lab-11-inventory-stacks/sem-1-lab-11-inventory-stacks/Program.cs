using sem_1_lab_11_inventory_stacks.models;
using System.Numerics;
using System.Reflection;

namespace sem_1_lab_11_inventory_stacks
{
    internal class Program
    {
        private const string _stacksDir = "./stacks/stacks.txt";
        static void Main(string[] args)
        {
            if (File.Exists(_stacksDir))
            {
                Inventory inventory = new Inventory();
                try
                {
                    inventory = Inventory.Load(_stacksDir);
                }
                catch (FileNotFoundException ex)
                {
                    Console.WriteLine("Файл не найден");
                    return;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Файл не корректен");
                    return;
                }

                bool cycle = true;
                while (cycle)
                {
                    // Появление сообщения меню
                    Console.Clear();
                    Console.WriteLine("Сервер игроков");
                    Console.WriteLine("Введите цифру для выбора опции");
                    Console.WriteLine("");
                    Console.WriteLine("1 - Создать стопку");
                    Console.WriteLine("2 - Объединить стопки");
                    Console.WriteLine("3 - Разделить стопку");
                    Console.WriteLine("4 - Сравнить стопки");
                    Console.WriteLine("5 - Показать все стопки");
                    Console.WriteLine("0 - Выход");
                    Console.WriteLine("");
                    string buffer = Console.ReadLine();
                    switch (buffer)
                    {
                        case "1":
                            CreateStack(inventory);
                            break;
                        case "2":
                            UniteStacks(inventory);
                            break;
                        case "3":
                            DivideStack(inventory);
                            break;
                        case "4":
                            CompareStacks(inventory);
                            break;
                        case "5":
                            RevealAllStacks(inventory);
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

        private static void CreateStack(Inventory inventory)
        {
            try
            {
                ItemStack item = new ItemStack("",1);
                Console.Write("Введите название предмета: ");
                string bufferName = Console.ReadLine();
                if (bufferName.Contains('|'))
                {
                    throw new ArgumentException("Некорректное имя");
                }
                Console.WriteLine("Выберите тип предмета");
                Console.WriteLine("1. Обычный предмет");
                Console.WriteLine("2. Малосчетный предмет");
                Console.WriteLine("3. Одиночный предмет");
                switch (Console.ReadLine())
                {
                    case "1":
                        item = new ItemStack(bufferName,1);
                        break;
                    case "2":
                        item = new LesserItemStack(bufferName,1);
                        break;
                    case "3":
                        item = new SoloItemStack(bufferName);
                        break;
                    default:
                        throw new ArgumentException("");
                        break;
                }
                if (item.GetType() != typeof(SoloItemStack))
                {
                    Console.Write("Введите количество предметов в стаке: ");
                    string bufferCount = Console.ReadLine();
                    if (!int.TryParse(bufferCount, out int newCount) || newCount < 0 || newCount > item.maxStackSize)
                    {
                        throw new ArgumentException("Введенное значение некорректно");
                    }
                    item.setCount(newCount);
                }
                inventory.AddStack(item);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        private static void UniteStacks(Inventory inventory)
        {
            RevealAllStacksForChoose(inventory);
            try
            {
                (int firstIndex, int secondIndex) = GetTwoPosInts
                (
                "Введите номер первого предмета: ",
                "Введите номер второго предмета: "
                );

                inventory.UniteStacks(firstIndex - 1, secondIndex - 1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                Console.ReadKey();
            }
        }

        private static void DivideStack(Inventory inventory)
        {
            RevealAllStacksForChoose(inventory);
            try
            {
                (int index, int parts) = GetTwoPosInts
                (
                "Введите номер первого предмета: ",
                "На сколько частей вы хотите поделить предмет: "
                );

                inventory.DivideStack(index - 1, parts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                Console.ReadKey();
            }
        }

        private static void CompareStacks(Inventory inventory)
        {
            RevealAllStacksForChoose(inventory);
            try
            {
                (int firstIndex, int secondIndex) = GetTwoPosInts
                (
                "Введите номер первого предмета: ",
                "Введите номер второго предмета: "
                );
                int result = inventory.CompareStacks(firstIndex + 1, secondIndex + 1);
                if(result == 0)
                {
                    Console.WriteLine("Количество предметов в обоих стаках равны.");
                    Console.ReadKey();
                    return;
                }
                if (result == 1)
                {
                    Console.WriteLine("В первом стаке больше количество предметов, чем во втором.");
                    Console.ReadKey();
                    return;
                }
                if(result == -1)
                {
                    Console.WriteLine("Во втором стаке больше количество предметов, чем в первом.");
                    Console.ReadKey();
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                Console.ReadKey();
            }
        }

        private static void RevealAllStacks(Inventory inventory)
        {
            List<ItemStack> items = inventory.GetItems();
            foreach (ItemStack item in items)
            {
                Console.WriteLine($"{item.getName()}|{item.GetCount()}");
            }
            Console.ReadKey();
        }

        private static void RevealAllStacksForChoose(Inventory inventory)
        {
            Console.Clear();
            List<ItemStack> items = inventory.GetItems();
            for (int i = 0; i < items.Count; i++)
            {
                ItemStack item = items[i];
                Console.WriteLine($"{i + 1}. {item.getName()}|{item.GetCount()}");
            }
        }
        private static (int, int) GetTwoPosInts(string hint1, string hint2)
        {
            Console.Write(hint1);
            string buffer1 = Console.ReadLine();
            if (!int.TryParse(buffer1, out int num1) || num1 < 0)
            {
                throw new ArgumentException("Введенное значение некорректно");
            }
            Console.Write(hint2);
            string buffer2 = Console.ReadLine();
            if (!int.TryParse(buffer2, out int num2) || num2 < 0)
            {
                throw new ArgumentException("Введенное значение некорректно");
            }
            return (num1, num2);
        }
    }
}
