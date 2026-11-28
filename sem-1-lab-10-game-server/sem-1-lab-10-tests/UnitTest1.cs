using sem_1_lab_10_game_server.models;

namespace sem_1_lab_10_tests
{
    public class Tests
    {
        [Test]
        public void FindByLogin_ReturnsExpectedPlayer()
        {
            var players = Player.Load("players.csv");
            Assert.That(players.Find(it => it.GetLogin() == "PixelMage").GetLevel(), Is.EqualTo(12));
        }
    }
}
