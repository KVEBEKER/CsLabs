using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_11_inventory_stacks.models
{
    public class SoloItemStack : ItemStack
    {
        public override int maxStackSize { get => 1; }
        public SoloItemStack(string name) : base(name, 1)
        {
        }
    }
}
