using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_11_inventory_stacks.models
{
    public class Inventory
    {
        private List<ItemStack> itemList;
        private int MaxSize;

        public Inventory(List<ItemStack> items, int maxSize)
        {
            this.itemList = items;
            this.MaxSize = maxSize;
        }

        public Inventory()
        {
        }

        public static Inventory Load(string dir)
        {
            if (!File.Exists(dir))
            {
                throw new FileNotFoundException();
            }
            List<ItemStack> items = new List<ItemStack>();
            string[] lines = File.ReadAllLines(dir);
            if (lines.Length > 30)
            {
                throw new ArgumentOutOfRangeException("В файле больше стаков предметов, чем может быть в инвентаре");
            }
            for (int i = 0; i < lines.Length; i++)
            {
                string[] cookedLine = lines[i].Split('|');
                if (cookedLine.Length != 2)
                {
                    throw new FormatException($"Строка {i - 1} имеет неверный формат");
                }
                string strName = cookedLine[0];
                int countLim = strName switch
                {
                    "Меч" => 1,
                    "Факел" => 99,
                    _ => 999,
                };
                string strCountOfStack = cookedLine[1];
                if (!int.TryParse(strCountOfStack, out int CountOfStack))
                {
                    throw new FormatException($"Из строки {i - 1} нельзя получить число стаков");
                }
                if (CountOfStack <= 0)
                {
                    throw new FormatException($"В предмете {i - 1} нулевое или отрицательное количество предметов в стаке");
                }
                if (CountOfStack > countLim)
                {
                    throw new FormatException($"Предмет {i - 1} количество превышает лимит в стаке своего типа");
                }
                ItemStack item = countLim switch
                {
                    1 => new SoloItemStack(strName),
                    99 => new LesserItemStack(strName, CountOfStack),
                    _ => new ItemStack(strName, CountOfStack),
                };
                items.Add(item);
            }
            return new Inventory(items, 30);
        }

        public void AddStack(ItemStack stack)
        {
            if (itemList.Count + 1 > MaxSize)
            {
                throw new ArgumentOutOfRangeException("Инвентарь уже полон");
            }
            itemList.Add(stack);
        }
        public int UniteStacks(int firstIndex, int secondIndex)
        {
            if (firstIndex == secondIndex)
            {
                throw new InvalidCastException("Вы выбрали для объединения один и тот же стак");
            }
            ItemStack firstItem = itemList[firstIndex];
            ItemStack secondItem = itemList[secondIndex];
            if (firstItem.GetType() != secondItem.GetType())
            {
                throw new InvalidCastException("Эти предметы разные");
            }
            if (firstItem.GetName() != secondItem.GetName())
            {
                throw new InvalidCastException("Эти предметы разные");
            }
            if (firstItem.GetCount() + secondItem.GetCount() > firstItem.maxStackSize)
            {
                int sum = firstItem.GetCount() + secondItem.GetCount();
                firstItem.SetCount(firstItem.maxStackSize);
                secondItem.SetCount(sum - secondItem.maxStackSize);
                return -1;
            }
            firstItem.SetCount(firstItem.GetCount() + secondItem.GetCount());
            itemList.Remove(secondItem);
            return 0;
        }
        public int CompareStacks(int firstIndex, int secondIndex)
        {
            ItemStack firstItem = itemList[firstIndex];
            ItemStack secondItem = itemList[secondIndex];
            if (firstItem.GetCount() > secondItem.GetCount())
            {
                return 1;
            }
            if (firstItem.GetCount() < secondItem.GetCount())
            {
                return -1;
            }
            return 0;
        }

        public void DivideStack(int index, int parts)
        {
            if (parts <= 0)
            {
                throw new InvalidCastException("Нельзя делить стаки на ноль или отрицательные числа");
            }
            if (itemList.Count + parts - 1 > MaxSize)
            {
                throw new ArgumentOutOfRangeException("");
            }
            ItemStack item = itemList[index];
            Type type = item.GetType();
            int Count = item.GetCount();
            if (Count < parts)
            {
                throw new InvalidCastException("Количество частей на которых надо разделить больше чем предметов в стаке");
            }
            int DividedCount = Count / parts;
            int residue = Count % parts;
            for (int i = 1; i < parts; i++)
            {
                switch (item)
                {
                    case LesserItemStack l:
                        LesserItemStack newItemL = new LesserItemStack(item.GetName(), DividedCount);
                        itemList.Add(newItemL);
                        break;
                    default:
                        ItemStack newItem = new ItemStack(item.GetName(), DividedCount);
                        itemList.Add(newItem);
                        break;
                }
            }
            itemList[index].SetCount(DividedCount + residue);
            return;
        }

        public List<ItemStack> GetItems()
        {
            return itemList;
        }
    }
}
