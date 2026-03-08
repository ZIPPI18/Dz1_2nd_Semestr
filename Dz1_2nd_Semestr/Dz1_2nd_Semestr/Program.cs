using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz1_2nd_Semestr
{
    internal class Program
    {
        static List<PlayerProfile> players = new List<PlayerProfile>();
        static List<PlayerProfile> leaderboard = new List<PlayerProfile>();

        private static string FileName = "players.txt";
        static Random random = new Random();

        static void LoadLeaderBoard()
        {
                string[] lines = File.ReadAllLines(FileName);

                string currentName = null;
                int currentLevel = 1;
                int currentScore = 0;

                foreach (string line in lines)
                {
                    if (line.Trim() == "---")
                    {
                        if (currentName != null)
                        {
                            PlayerProfile player = new PlayerProfile(currentName, currentLevel, currentScore);
                            leaderboard.Add(player);
                            currentName = null;
                            currentLevel = 1;
                            currentScore = 0;
                        }
                    }
                    string[] parts = line.Split(':');

                    if (parts.Length == 2)
                    {
                        string key = parts[0].Trim();
                        string value = parts[1].Trim();

                        switch (key)
                        {
                            case "PlayerName":
                                currentName = value;
                                break;
                            case "MaxLevel":
                                currentLevel = int.Parse(value);
                                break;
                            case "Score":
                                currentScore = int.Parse(value);
                                break;
                        }
                    }
                }
        }

        static void SaveLeaderBoard()
        {
            using (StreamWriter writer = File.CreateText("leaderboard.txt"))
            {
                foreach (PlayerProfile player in leaderboard)
                {
                    writer.WriteLine($"PlayerName: {player.PlayerName}");
                    writer.WriteLine($"Level: {player.MaxLevel}");
                    writer.WriteLine($"Score: {player.Score}");
                    writer.WriteLine("---");
                }
            }
        }

        static void AddToLeaderBoard(PlayerProfile player)
        {
            PlayerProfile existing = leaderboard.FirstOrDefault(p => p.PlayerName == player.PlayerName);

            if (existing != null)
            {
                existing.Score = player.Score;
                existing.MaxLevel = player.MaxLevel;
            }
            else
            {
                leaderboard.Add(new PlayerProfile(player.PlayerName, player.MaxLevel, player.Score));
            }

            leaderboard = leaderboard.OrderByDescending(p => p.Score).ToList();

            SaveLeaderBoard();
        }

        static void ShowLeaderBoard()
        {
            List <PlayerProfile> sortedLeaderboard = leaderboard.OrderByDescending(p => p.Score).ToList();

            Console.WriteLine("Уровень сложности задания: 3");

            Console.WriteLine($"{"Игрок",-15} | {"Уровень",-7} | {"Счёт",-10}");
            Console.WriteLine(new string('-', 50));

            foreach (PlayerProfile player in sortedLeaderboard)
            {
                Console.WriteLine($"{player.PlayerName,-15} | {player.MaxLevel,-7} | {player.Score,-10}");
            }

        }
        static void LoadPlayers()
        {
            if (!File.Exists(FileName))
            {
                Console.WriteLine("Игроки отсутствуют");
                return;
            }
            else
            {
                string[] lines = File.ReadAllLines(FileName);

                string currentName = null;
                int currentLevel = 1;
                int currentScore = 0;

                foreach (string line in lines)
                {
                    if(line.Trim() == "---")
                    {
                        if (currentName != null)
                        {
                            PlayerProfile player = new PlayerProfile(currentName, currentLevel, currentScore);
                            players.Add(player);
                            currentName = null;
                            currentLevel = 1;
                            currentScore = 0;
                        }
                    }
                    string[] parts = line.Split(':');

                    if (parts.Length == 2)
                    {
                        string key = parts[0].Trim();
                        string value = parts[1].Trim();

                        switch (key)
                        {
                            case "PlayerName":
                                currentName = value;
                                break;
                            case "MaxLevel":
                                currentLevel = int.Parse(value);
                                break;
                            case "Score":
                                currentScore = int.Parse(value);
                                break;
                        }
                    }
                }
            }
        }

        static void SavePlayers()
        {
            using (StreamWriter writer = File.CreateText(FileName))
            {
                for (int i = 0; i < players.Count; i++)
                {
                    writer.WriteLine("PlayerName: " + players[i].PlayerName);
                    writer.WriteLine("MaxLevel: " + players[i].MaxLevel);
                    writer.WriteLine("Score: " + players[i].Score);
                    writer.WriteLine("---");
                }
            }
        }

        static void Main(string[] args)
        {
            LoadPlayers();
            LoadLeaderBoard();

            Console.Write("Введите имя игрока: ");
            string name = Console.ReadLine();

            PlayerProfile CurrentPlayer = players.FirstOrDefault(p => p.PlayerName == name);

            if (CurrentPlayer == null)
            {
                CurrentPlayer = new PlayerProfile(name, 1, 0);
                players.Add(CurrentPlayer);
                Console.WriteLine($"Создан новый игрок: {CurrentPlayer.PlayerName}");
                SavePlayers();
            }
            else
            {
                Console.WriteLine($"Загружен игрок: {CurrentPlayer.PlayerName}");
            }

            bool stop = false;

            while (stop != true)
            {
                int randomInt = 0;

                Console.WriteLine("// Для окончания игры напишите 'stop'.");
                Console.WriteLine($"Уровень игрока: {CurrentPlayer.MaxLevel}");
                Console.WriteLine($"Очки игрока: {CurrentPlayer.Score}");
                Console.Write("Доступные уровни: ");

                for (int i = 1; i <= CurrentPlayer.MaxLevel; i++)
                {
                    Console.Write(i);
                    if (i < CurrentPlayer.MaxLevel)
                        Console.Write(", ");
                }

                Console.WriteLine();
                Console.Write("Введите уровень: ");
                string inputLevel = Console.ReadLine();

                switch (inputLevel)
                {
                    case "1":
                        Console.WriteLine("Уровень 1: отгадайте число от 1 до 10");
                        randomInt = random.Next(1, 10);
                        bool guess = false;

                        while (guess != true)
                        {
                            Console.Write("Введите число: ");
                            bool correctInput = int.TryParse(Console.ReadLine(), out int inputInt);
                            if (correctInput)
                            {
                                if (inputInt == randomInt)
                                {
                                    Console.WriteLine("Число угадано");
                                    CurrentPlayer.Score += CurrentPlayer.MaxLevel * CurrentPlayer.MaxLevel * 10;
                                    if(CurrentPlayer.MaxLevel == int.Parse(inputLevel))
                                    {
                                        CurrentPlayer.MaxLevel++;
                                    }
                                    SavePlayers();
                                    guess = true;
                                }
                                if (inputInt > randomInt)
                                {
                                    Console.WriteLine("Число меньше");
                                }
                                if (inputInt < randomInt)
                                {
                                    Console.WriteLine("Число больше");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите число!");
                            }
                        }
                        break;
                    case "2":
                        if (CurrentPlayer.MaxLevel < 2)
                        {
                            Console.WriteLine("Вы не открыли данный уровень.");
                            break;
                        }

                        Console.WriteLine("Уровень 2: отгадайте число от 1 до 50");
                        randomInt = random.Next(1, 50);
                        bool guess1 = false;

                        while (guess1 != true)
                        {
                            Console.Write("Введите число: ");
                            bool correctInput = int.TryParse(Console.ReadLine(), out int inputInt);
                            if (correctInput)
                            {
                                if (inputInt == randomInt)
                                {
                                    Console.WriteLine("Число угадано");
                                    CurrentPlayer.Score += CurrentPlayer.MaxLevel * CurrentPlayer.MaxLevel * 10;
                                    if (CurrentPlayer.MaxLevel == int.Parse(inputLevel))
                                    {
                                        CurrentPlayer.MaxLevel++;
                                    }
                                    SavePlayers();
                                    guess1 = true;
                                }
                                if (inputInt > randomInt)
                                {
                                    Console.WriteLine("Число меньше");
                                }
                                if (inputInt < randomInt)
                                {
                                    Console.WriteLine("Число больше");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите число!");
                            }
                        }
                        break;
                    case "3":
                        if (CurrentPlayer.MaxLevel < 3)
                        {
                            Console.WriteLine("Вы не открыли данный уровень.");
                            break;
                        }

                        Console.WriteLine("Уровень 3: отгадайте число от 1 до 100");
                        randomInt = random.Next(1, 100);
                        bool guess2 = false;

                        while (guess2 != true)
                        {
                            Console.Write("Введите число: ");
                            bool correctInput = int.TryParse(Console.ReadLine(), out int inputInt);
                            if (correctInput)
                            {
                                if (inputInt == randomInt)
                                {
                                    Console.WriteLine("Число угадано");
                                    CurrentPlayer.Score += CurrentPlayer.MaxLevel * CurrentPlayer.MaxLevel * 10;
                                    if (CurrentPlayer.MaxLevel == int.Parse(inputLevel))
                                    {
                                        CurrentPlayer.MaxLevel++;
                                    }
                                    SavePlayers();
                                    guess2 = true;
                                }
                                if (inputInt > randomInt)
                                {
                                    Console.WriteLine("Число меньше");
                                }
                                if (inputInt < randomInt)
                                {
                                    Console.WriteLine("Число больше");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите число!");
                            }
                        }
                        break;
                    case "4":
                        if (CurrentPlayer.MaxLevel < 4)
                        {
                            Console.WriteLine("Вы не открыли данный уровень.");
                            break;
                        }

                        Console.WriteLine("Уровень 4: отгадайте число от 1 до 250");
                        randomInt = random.Next(1, 250);
                        bool guess3 = false;

                        while (guess3 != true)
                        {
                            Console.Write("Введите число: ");
                            bool correctInput = int.TryParse(Console.ReadLine(), out int inputInt);
                            if (correctInput)
                            {
                                if (inputInt == randomInt)
                                {
                                    Console.WriteLine("Число угадано");
                                    CurrentPlayer.Score += CurrentPlayer.MaxLevel * CurrentPlayer.MaxLevel * 10;
                                    if (CurrentPlayer.MaxLevel == int.Parse(inputLevel))
                                    {
                                        CurrentPlayer.MaxLevel++;
                                    }
                                    SavePlayers();
                                    guess3 = true;
                                }
                                if (inputInt > randomInt)
                                {
                                    Console.WriteLine("Число меньше");
                                }
                                if (inputInt < randomInt)
                                {
                                    Console.WriteLine("Число больше");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите число!");
                            }
                        }
                        break;
                    case "5":
                        if (CurrentPlayer.MaxLevel < 5)
                        {
                            Console.WriteLine("Вы не открыли данный уровень.");
                            break;
                        }

                        Console.WriteLine("Уровень 5: отгадайте число от 1 до 1000");
                        randomInt = random.Next(1, 1000);
                        bool guess4 = false;

                        while (guess4 != true)
                        {
                            Console.Write("Введите число: ");
                            bool correctInput = int.TryParse(Console.ReadLine(), out int inputInt);
                            if (correctInput)
                            {
                                if (inputInt == randomInt)
                                {
                                    Console.WriteLine("Число угадано");
                                    CurrentPlayer.Score += CurrentPlayer.MaxLevel * CurrentPlayer.MaxLevel * 10;
                                    SavePlayers();
                                    guess4 = true;
                                }
                                if (inputInt > randomInt)
                                {
                                    Console.WriteLine("Число меньше");
                                }
                                if (inputInt < randomInt)
                                {
                                    Console.WriteLine("Число больше");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите число!");
                            }
                        }
                        break;
                    case "stop":
                        AddToLeaderBoard(CurrentPlayer);
                        ShowLeaderBoard();
                        stop = true;
                        break;
                    default:
                        Console.WriteLine("Некорректный ввод, повторите попытку");
                        break;
                }
            }
        }
    }
}
