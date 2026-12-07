using sem_1_lab_12_game_world.models.game.objects;
using sem_1_lab_12_game_world.models.replay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_12_game_world.models.game
{
    public class World
    {
        public Player player;

        char[,] field;

        List<GameObject> objects;

        public World(Player player, char[,] field, List<GameObject> objectList)
        {
            this.player = player;
            this.field = field;
            this.objects = objectList;
        }

        public GameObject? FindAt(int x, int y)
        {
            foreach(GameObject obj in objects)
            {
                if(obj.Position.X == x && obj.Position.Y == y)
                {
                    return obj;
                }
            }
            return null;
        }

        public static World Load(string dir)
        {
            //Проверяем есть ли файл
            if (!File.Exists(dir))
            {
                throw new FileNotFoundException();
            }
            string[] lines = File.ReadAllLines(dir);
            string sizeLine = lines[0];
            string[] linesOfMap = lines[1..];
            //Проверяем есть ли в первой строке нужные числа
            if (!sizeLine.Contains('|'))
            {
                throw new FormatException();
            }
            int indexSeparator = sizeLine.IndexOf("|");
            int width = int.Parse(sizeLine.Substring(0, indexSeparator));
            int height = int.Parse(sizeLine.Substring(indexSeparator + 1, sizeLine.Length - (indexSeparator + 1)));
            //Заполняем карту в соотвествие с картой из файла
            char[,] newField = new char[height, width];
            Player? player = null;
            List<GameObject> objectList = new List<GameObject>();
            for (int y = 0; y < linesOfMap.Length; y++)
            {
                char[] line = linesOfMap[y].ToCharArray();
                for (int x = 0; x < line.Length; x++)
                {
                    switch (line[x])
                    {
                        case '#':
                            newField[y, x] = '#';
                            break;
                        case '.':
                            newField[y, x] = '.';
                            break;
                        case 'C':
                            newField[y, x] = '.';
                            objectList.Add(new Chest(false, new ReplayCell(x, y)));
                            break;
                        case 'c':
                            newField[y, x] = '.';
                            objectList.Add(new Chest(true, new ReplayCell(x, y)));
                            break;
                        case 'F':
                            newField[y, x] = '.';
                            objectList.Add(new Campfire(5, new ReplayCell(x, y)));
                            break;
                        case 'M':
                            newField[y, x] = '.';
                            objectList.Add(new Monster(10, new ReplayCell(x, y)));
                            break;
                        case 'P':
                            newField[y, x] = '.';
                            player = new Player(30, new ReplayCell(x, y));
                            break;
                        default:
                            newField[y, x] = '.';
                            break;
                    }
                }
            }
            //Проверяем не пропустили ли мы игрока
            if (player == null)
            {
                throw new ArgumentNullException("Игрок на карте не был найден");
            }
            //Возвращаем карту
            return new World(player!, newField, objectList);
        }

        public string[] Render()
        {
            string[] result = new string[field.GetLength(0)];
            //
            char[,] buffer = (char[,])field.Clone();
            //
            foreach(GameObject obj in objects)
            {
                int x = obj.Position.X;
                int y = obj.Position.Y;
                char objChar = '1';
                switch(obj)
                {
                    case Monster m:
                        objChar = 'M';
                        break;
                    case Campfire f:
                        objChar = 'F';
                        break;
                    case Chest c:
                        if (c.IsOpened)
                        {
                            objChar = 'c';
                        } 
                        else
                        {
                            objChar = 'C';
                        }
                        break;
                    default:
                        objChar = '.';
                        break;
                }
                buffer[y, x] = objChar;
            }
            int XOfPlayer = player.Position.X;
            int YOfPlayer = player.Position.Y;
            buffer[YOfPlayer, XOfPlayer] = 'P';
            //
            int rows = buffer.GetLength(0);
            int cols = buffer.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                char[] rowOfChars = new char[cols];
                for (int j = 0; j < cols; j++)
                    rowOfChars[j] = buffer[i, j];

                result[i] = new string(rowOfChars);
            }
            return result;
        }

        public string MakeTurn(int x, int y)
        {
            if (field.GetLength(0) <= y || y < 0)
            {
                return $"Объект для взаимодействия отсутствует.";
            }
            if (field.GetLength(1) <= x || x < 0)
            {
                return $"Объект для взаимодействия отсутствует.";
            }
            if (field[y,x] == '#')
            {
                return $"Клетка - стена. Хода нет (";
            }
            GameObject? obj = FindAt(x, y);
            if(obj != null)
            {
                return obj.Interact(player);
            }
            player.Position = new ReplayCell(x, y);
            return $"Клетка пустая. Игрок перемещается на ({x},{y}).";
        }
    }
}
