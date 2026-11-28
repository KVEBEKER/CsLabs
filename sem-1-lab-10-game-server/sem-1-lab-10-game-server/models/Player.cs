using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_1_lab_10_game_server.models
{
    public class Player
    {
        private string login;
        private int level;
        private int health;
        private bool isOnline;

        private Player(string login, int level, int health, bool isOnline)
        {
            this.login = login;
            this.level = level;
            this.health = health;
            this.isOnline = isOnline;
        }

        public Player(string login)
        {
            this.login = login;
            this.level = 0;
            this.health = 100;
            this.isOnline = true;
        }

        public static List<Player> Load(string filePath) 
        {
            const int ParametersOnLine = 4;
            List<Player> list = new List<Player>();
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    string[] cookedLine = line.Split('|');
                    if(cookedLine.Length == ParametersOnLine)
                    {
                        string strLogin = cookedLine[0];
                        string strLevel = cookedLine[1];
                        string strHealth = cookedLine[2];
                        string strIsOnline = cookedLine[3];
                        if(!int.TryParse(strLevel, out int level) || level < 0)
                        {
                            throw new FormatException();
                        }
                        if(!int.TryParse(strHealth, out int health) || health < 0)
                        {
                            throw new FormatException();
                        }
                        if(!bool.TryParse(strIsOnline, out bool isOnline))
                        {
                            throw new FormatException();
                        }
                        list.Add(new Player(strLogin, level, health, isOnline));
                    }
                    else
                    {
                        throw new FormatException();
                    }
                }
                return list;
            }
            else
            {
                throw new FileNotFoundException();
            }
        }

        public string GetLogin()
        {
            return this.login;
        }
        public int GetLevel()
        {
            return this.level;
        }

        public int GetHealth()
        {
            return this.health;
        }
        public bool GetIsOnline()
        {
            return this.isOnline;
        }

        public void SetLevel(int level)
        {
            this.level = level;
        }
        public void SetHealth(int health)
        {
            this.health = health;
        }

        public void SetIsOnline(bool isOnline)
        {
            this.isOnline = isOnline;
        }
    }
}
