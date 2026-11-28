using sem_1_lab_10_game_server.models;

namespace sem_1_lab_10_game_server
{
    internal class Program
    {
        private const string _playersDir = "./players/players.csv";
        static void Main(string[] args)
        {
            List<Player> players = new List<Player>();
            Dictionary<string, Player> dictPlayers = new Dictionary<string, Player>();
            if (File.Exists(_playersDir))
            {
                try
                {
                    players = Player.Load(_playersDir);
                    foreach (Player p in players)
                    {
                        dictPlayers.Add(p.GetLogin(), p);
                    }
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
                    Console.WriteLine("1 - Подключить игрока");
                    Console.WriteLine("2 - Отключить игрока");
                    Console.WriteLine("3 - Показать всех игроков");
                    Console.WriteLine("4 - Найти игрока");
                    Console.WriteLine("5 - Изменить характеристики");
                    Console.WriteLine("6 - Показать информацию");
                    Console.WriteLine("0 - Выход");
                    Console.WriteLine("");
                    string buffer = Console.ReadLine();
                    switch (buffer)
                    {
                        case "1":
                            ConnectPlayer(players);
                            break;
                        case "2":
                            DisconnectPlayer(players);
                            break;
                        case "3":
                            RevealAllPlayers(players);
                            break;
                        case "4":
                            FindPlayer(dictPlayers);
                            break;
                        case "5":
                            ChangePlayer(players);
                            break;
                        case "6":
                            RevealInformation(players);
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

        private static void ConnectPlayer(List<Player> players)
        {
            Console.Write("Введите ник игрока: ");
            string buffer = Console.ReadLine();
            if (buffer.Contains('|'))
            {
                Console.WriteLine("Имя игрока не корректен");
                Console.ReadKey();
                return;
            }
            if (players.Find(it => it.GetLogin() == buffer) != null)
            {
                Console.WriteLine("Этот игрок уже есть на сервере");
                Console.ReadKey();
                return;
            }
            Player newPlayer = new Player(buffer);
            players.Add(newPlayer);
            Console.WriteLine("Игрок успешно добавлен на сервер");
            Console.ReadKey();
        }

        private static void DisconnectPlayer(List<Player> players)
        {
            try
            {
                Player playerToDisconnect = ChoosePlayer(players);
                players.Remove(playerToDisconnect);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
            }

        }

        private static void RevealAllPlayers(List<Player> players)
        {
            PrintListPlayers(players);
            Console.ReadKey();
        }

        private static void FindPlayer(Dictionary<string, Player> dictPlayers)
        {
            Console.Write("Введите в поиск: ");
            string? buffer = Console.ReadLine();
            if (string.IsNullOrEmpty(buffer))
            {
                Console.WriteLine("Введите хоть какое-либо значение");
                Console.ReadKey();
                return;
            }
            List<Player> FilterPlayers = dictPlayers.Where(it => it.Key.Contains(buffer)).ToDictionary().Values.ToList();
            if (FilterPlayers.Count == 0)
            {
                Console.WriteLine("Игрок не найден");
            }
            else
            {
                foreach (Player player in FilterPlayers)
                {
                    PrintPlayerInformation(player);
                }
            }
            Console.ReadKey();
        }

        private static void ChangePlayer(List<Player> players)
        {
            Console.Clear();
            try
            {
                Player playerToChange = ChoosePlayer(players);

                while (true)
                {
                    Console.Clear();
                    PrintPlayerInformation(playerToChange);
                    Console.WriteLine("");
                    Console.WriteLine("Что хотите поменять?");
                    Console.WriteLine("1. Уровень");
                    Console.WriteLine("2. Здоровье");
                    Console.WriteLine("3. Статус подключения");
                    Console.WriteLine("0. Выйти");
                    string buffer = Console.ReadLine();
                    switch (buffer)
                    {
                        case "1":
                            ChangePlayerLevel(players, playerToChange);
                            break;
                        case "2":
                            ChangePlayerHealth(players, playerToChange);
                            break;
                        case "3":
                            ChangePlayerStatus(players, playerToChange);
                            break;
                        case "0":
                            return;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private static void ChangePlayerStatus(List<Player> players, Player playerToChange)
        {
            int index = players.IndexOf(playerToChange);
            Console.WriteLine("Какой новый статус: ");
            Console.WriteLine("1. Online");
            Console.WriteLine("2. Offline");
            Console.WriteLine("0. Не менять статус");
            string buffer = Console.ReadLine();
            switch (buffer)
            {
                case "1":
                    playerToChange.SetIsOnline(true);
                    break;
                case "2":
                    playerToChange.SetIsOnline(false);
                    break;
                case "0":
                    break;
                default:
                    Console.WriteLine("Ввод некорректен");
                    Console.ReadKey();
                    break;
            }
            players[index] = playerToChange;
        }

        private static void ChangePlayerHealth(List<Player> players, Player playerToChange)
        {
            int index = players.IndexOf(playerToChange);
            Console.Write("Введите новое здоровье: ");
            string buffer = Console.ReadLine();
            if (!int.TryParse(buffer, out int health) || health < 0)
            {
                Console.WriteLine("Введенное значение некорректно");
                Console.ReadKey();
                return;
            }
            playerToChange.SetHealth(health);
            players[index] = playerToChange;
        }

        private static void ChangePlayerLevel(List<Player> players, Player playerToChange)
        {
            int index = players.IndexOf(playerToChange);
            Console.Write("Введите новый уровень: ");
            string buffer = Console.ReadLine();
            if (!int.TryParse(buffer, out int level) || level < 0)
            {
                Console.WriteLine("Введенное значение некорректно");
                Console.ReadKey();
                return;
            }
            playerToChange.SetLevel(level);
            players[index] = playerToChange;
        }

        private static void RevealInformation(List<Player> players)
        {
            try
            {
                Player playerToReveal = ChoosePlayer(players);
                PrintPlayerInformation(playerToReveal);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }

        private static Player ChoosePlayer(List<Player> players)
        {
            PrintListPlayers(players);
            Console.WriteLine("Выберите игрока по номеру");
            string buffer = Console.ReadLine();
            if (!int.TryParse(buffer, out int index) || index - 1 > players.Count)
            {
                throw new ArgumentException("Неподходящий выбор");
            }
            return players[index - 1];
        }
        private static void PrintListPlayers(List<Player> players)
        {
            for (int i = 0; i < players.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {players[i].GetLogin()}");
            }
        }

        private static void PrintPlayerInformation(Player player)
        {
            Console.WriteLine($"Имя: {player.GetLogin()}");
            Console.WriteLine($"Уровень: {player.GetLevel()}");
            Console.WriteLine($"Здоровье: {player.GetHealth()}");
            Console.WriteLine($"Статус: {(player.GetIsOnline() ? "Онлайн" : "Офлайн")}");
        }
    }
}
