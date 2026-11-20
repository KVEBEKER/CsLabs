using sem_1_lab_09_rpg_character.models;

namespace sem_1_lab_09_tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TakeDamage_DoesNotMakeHealthNegative()
        {
            var character = new Character("Ivan","Mage", 100);
            character.TakeDamage(150);
            Assert.That(character.GetHealth().Health, Is.EqualTo(0));
        }
    }
}
