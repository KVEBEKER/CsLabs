using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_11_inventory_stacks.models
{
    public class ItemStack
    {
        private int id;
        private string name;
        private int count;
        public virtual int maxStackSize { get => 999; }

        public ItemStack(string name, int count)
        {
            if (count <= 0)
            {
                throw new ArgumentException("Количество предметов в стаке должно быть больше нуля");
            }
            if (count > maxStackSize)
            {
                throw new ArgumentException("Количество предметов в стаке должно не превышать лимит на стак");
            }
            this.id = 1;
            this.name = name;
            this.count = count;
        }
        public int GetId()
        {
            return id;
        }
        public string GetName()
        {
            return name;
        }
        public int GetCount()
        {
            return count;
        }
        public void SetCount(int newCount)
        {
            if(newCount <= 0)
            {
                throw new ArgumentException("Количество предметов в стаке должно быть больше нуля");
            }
            if(newCount > maxStackSize)
            {
                throw new ArgumentException("Количество предметов в стаке должно не превышать лимит на стак");
            }
            count = newCount;
        }
    }
}
