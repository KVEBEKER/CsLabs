using sem_1_lab_12_game_world.models;
using sem_1_lab_12_game_world.models.game;
using sem_1_lab_12_game_world.models.game.objects;

namespace sem_1_lab_12_tests
{
    public class Tests
    {
        [Test]
        public void Interact_ChangesPlayerHealthDependingOnObject()
        {
            World world = LoadWorld();
            GameObject monster = world.FindAt(5, 1)!;
            GameObject campfire = world.FindAt(5, 4)!;

            monster.Interact(world.player);
            Assert.That(world.player.GetHealth(), Is.EqualTo(20));

            campfire.Interact(world.player);
            Assert.That(world.player.GetHealth(), Is.EqualTo(25));
        }

        [Test]
        public void Interact_TwiceWithSameChest_ReportsDifferentResults()
        {
            World world = LoadWorld();
            GameObject chest = world.FindAt(7, 3)!;

            string firstResult = chest.Interact(world.player);
            string secondResult = chest.Interact(world.player);

            Assert.That(secondResult, Is.Not.EqualTo(firstResult));
        }

        private static World LoadWorld()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
            return World.Load(path);
        }
    }
}
