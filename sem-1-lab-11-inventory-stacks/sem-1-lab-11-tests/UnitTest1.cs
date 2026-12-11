using sem_1_lab_11_inventory_stacks.models;

namespace sem_1_lab_11_tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Unite_UnitedRemainderToSecondStack()
        {
            Inventory inventory = new Inventory(new List<ItemStack>(), 30);
            inventory.AddStack(new ItemStack("Камень", 700));
            inventory.AddStack(new ItemStack("Камень", 400));
            inventory.UniteStacks(0, 1);
            var result = inventory.GetItems();
            Assert.That(result.Select(x => x.GetCount()), Is.EqualTo(new[] { 999, 101 }));
        }

        [Test]
        public void Split_DistributesRemainderToFirstStack()
        {
            Inventory inventory = new Inventory(new List<ItemStack>(), 30);
            inventory.AddStack(new ItemStack("Камень", 11));
            inventory.DivideStack(0, 3);
            var result = inventory.GetItems();
            Assert.That(result.Select(x => x.GetCount()), Is.EqualTo(new[] { 5, 3, 3 }));
        }
    }
}
