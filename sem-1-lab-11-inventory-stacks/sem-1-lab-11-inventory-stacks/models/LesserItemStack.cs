using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_11_inventory_stacks.models
{
    public class LesserItemStack : ItemStack
    {
        public override int maxStackSize { get => 99; }
        public LesserItemStack(string name, int stack) : base(name, stack)
        {

        }
    }
}
