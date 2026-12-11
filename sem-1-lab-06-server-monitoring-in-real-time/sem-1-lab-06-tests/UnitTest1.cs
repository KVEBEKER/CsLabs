using sem_1_lab_06_server_monitoring_in_real_time;

namespace lab_1_sem_06_tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void AddNewValue_ReplaceFirstOnOverflow()
        {
            double[] cpuArray = new double[20];
            cpuArray = Program.AddNewValue(cpuArray, 1);
            bool foundValue = cpuArray.Any(it => it == 1);
            for(int i = 0; i < 20; i++)
            {
                cpuArray = Program.AddNewValue(cpuArray, 2);
            }
            bool foundValue2 = cpuArray.Any(it => it == 1);
            Assert.That(foundValue2, Is.EqualTo(!foundValue));
        }
    }
}
