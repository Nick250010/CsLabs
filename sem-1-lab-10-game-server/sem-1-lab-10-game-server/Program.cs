
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Text;

namespace GameServerApp;

public class Player
{
    public string login;
    public short lvl;
    public int health;
    public bool isOnline;

    public short Level => lvl;

    public Player(string log, short level, int heal, bool online)
    {
        login = log;
        lvl = level;
        health = heal;
        isOnline = online;
    }
}

public class GameRoom
{
    public string name;
    public List<Player> Players = new List<Player>();

    public GameRoom(string roomName)
    {
        name = roomName;
    }
}

public class GameServer
{
    public static List<Player> Online = new List<Player>(), AllPlayers = new List<Player>(), OffLine = new List<Player>();
    public static Dictionary<string, Player> PlayersByLogin = new();
    public static List<GameRoom> Rooms = new List<GameRoom>();

    public static void AddNewPlayer()
    {
        Console.WriteLine("Введите логин нового игрока:");
        string login = Console.ReadLine();

        if (PlayersByLogin.ContainsKey(login))
        {
            Console.WriteLine("Такой игрок уже существует");
            return;
        }

        Console.WriteLine("Введите уровень нового игрока:");
        short lvl = short.Parse(Console.ReadLine());

        Console.WriteLine("Введите здоровье нового игрока:");
        int heal = int.Parse(Console.ReadLine());

        bool isOnline = true;

        Player player = new Player(login, lvl, heal, isOnline);

        Online.Add(player);
        AllPlayers.Add(player);
        PlayersByLogin[login] = player;
    }

    public static void AddOldPlayer()
    {
        Console.WriteLine("Введите логин старого игрока:");
        string log = Console.ReadLine();

        if (PlayersByLogin.TryGetValue(log, out Player player))
        {
            if (!player.isOnline)
            {
                player.isOnline = true;
                Online.Add(player);
                Console.WriteLine("Игрок подключён");
            }
            else
            {
                Console.WriteLine("Игрок уже в сети");
            }
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }
    }

    public static void Disconect()
    {
        Console.WriteLine("Введите логин игрока который отключился:");
        string log = Console.ReadLine();

        if (PlayersByLogin.TryGetValue(log, out Player player))
        {
            if (player.isOnline)
            {
                player.isOnline = false;
                Online.Remove(player);
                Console.WriteLine("Игрок отключён");
            }
            else
            {
                Console.WriteLine("Игрок уже отключён");
            }
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }
    }

    public static void WriteAllPlayers()
    {
        if (AllPlayers.Count == 0)
        {
            Console.WriteLine("Список игроков пуст");
            return;
        }

        foreach (Player t in AllPlayers)
        {
            Console.WriteLine($"Логин: {t.login}, Левел: {t.lvl}, Здоровье: {t.health}, Online: {t.isOnline}");
        }
    }

    public static void FindPlayer()
    {
        Console.WriteLine("Введите логин игрока которого надо найти:");
        string log = Console.ReadLine();

        if (PlayersByLogin.TryGetValue(log, out Player t))
        {
            Console.WriteLine($"Логин: {t.login}, Левел: {t.lvl}, Здоровье: {t.health}, Online: {t.isOnline}");
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }
    }

    public static void ChangeCharacteristics()
    {
        Console.WriteLine("Введите логин игрока:");
        string log = Console.ReadLine();

        if (PlayersByLogin.TryGetValue(log, out Player player))
        {
            Console.WriteLine("Введите новый уровень:");
            player.lvl = short.Parse(Console.ReadLine());

            Console.WriteLine("Введите новое здоровье:");
            player.health = int.Parse(Console.ReadLine());

            Console.WriteLine("Характеристики изменены!");
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }
    }

    public static void ShowInfo()
    {
        Console.WriteLine("Введите логин игрока:");
        string log = Console.ReadLine();

        if (PlayersByLogin.TryGetValue(log, out Player player))
        {
            Console.WriteLine("===== Информация об игроке =====");
            Console.WriteLine($"Логин: {player.login}");
            Console.WriteLine($"Уровень: {player.lvl}");
            Console.WriteLine($"Здоровье: {player.health}");
            Console.WriteLine($"Статус: {(player.isOnline ? "В сети" : "Не в сети")}");
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }
    }

    // создание игровой комнаты
    public static void CreateRoom()
    {
        Console.WriteLine("Введите название новой комнаты:");
        string roomName = Console.ReadLine();

        foreach (GameRoom room in Rooms)
        {
            if (room.name == roomName)
            {
                Console.WriteLine("Такая комната уже существует");
                return;
            }
        }

        GameRoom newRoom = new GameRoom(roomName);
        Rooms.Add(newRoom);

        Console.WriteLine("Комната создана!");
    }

    // перемещение игрока в другую комнату
    public static void MovePlayerToRoom()
    {
        Console.WriteLine("Введите логин игрока:");
        string log = Console.ReadLine();

        if (!PlayersByLogin.TryGetValue(log, out Player player))
        {
            Console.WriteLine("Игрок не найден");
            return;
        }

        Console.WriteLine("Введите название комнаты:");
        string roomName = Console.ReadLine();

        GameRoom targetRoom = null;

        foreach (GameRoom room in Rooms)
        {
            if (room.name == roomName)
            {
                targetRoom = room;
                break;
            }
        }

        if (targetRoom == null)
        {
            Console.WriteLine("Комната не найдена");
            return;
        }

        foreach (GameRoom room in Rooms)
        {
            room.Players.Remove(player);
        }

        targetRoom.Players.Add(player);

        Console.WriteLine("Игрок перемещён в комнату!");
    }

    // вывод всех комнат и игроков в них
    public static void ShowRooms()
    {
        if (Rooms.Count == 0)
        {
            Console.WriteLine("Игровых комнат пока нет");
            return;
        }

        foreach (GameRoom room in Rooms)
        {
            Console.WriteLine($"\n===== Комната: {room.name} =====");

            if (room.Players.Count == 0)
            {
                Console.WriteLine("В комнате пока нет игроков");
                continue;
            }

            foreach (Player player in room.Players)
            {
                Console.WriteLine($"Логин: {player.login}, Уровень: {player.lvl}, Здоровье: {player.health}");
            }
        }
    }

    // загрузка игроков из CSV
    public static void LoadPlayers(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл players.csv не найден");
            return;
        }

        int loaded = 0;

        foreach (string line in File.ReadLines(path, Encoding.UTF8))
        {
            string[] data = line.Split('|');

            if (data.Length != 4)
                continue;

            string login = data[0].Trim();

            if (PlayersByLogin.ContainsKey(login))
                continue;

            if (!short.TryParse(data[1], out short lvl))
                continue;

            if (!int.TryParse(data[2], out int health))
                continue;

            if (!bool.TryParse(data[3], out bool isOnline))
                continue;

            Player player = new Player(login, lvl, health, isOnline);

            AllPlayers.Add(player);
            PlayersByLogin.Add(login, player);

            if (isOnline)
                Online.Add(player);

            loaded++;
        }

        Console.WriteLine($"Загружено игроков: {loaded}");
    }

    // поиск через List
    public static Player FindInList(string log)
    {
        foreach (Player player in AllPlayers)
        {
            if (player.login == log)
                return player;
        }

        return null;
    }

    // сравнение скорости поиска
    public static void CompareSearch(string log)
    {
        const int repetitions = 10000;

        if (!PlayersByLogin.ContainsKey(log))
        {
            Console.WriteLine("Игрок не найден");
            return;
        }

        Stopwatch listWatch = Stopwatch.StartNew();

        for (int i = 0; i < repetitions; i++)
        {
            Player result = FindInList(log);
        }

        listWatch.Stop();

        Stopwatch dictionaryWatch = Stopwatch.StartNew();

        for (int i = 0; i < repetitions; i++)
        {
            PlayersByLogin.TryGetValue(log, out Player result);
        }

        dictionaryWatch.Stop();

        Console.WriteLine("===== Сравнение скорости поиска =====");
        Console.WriteLine($"Количество игроков: {AllPlayers.Count}");
        Console.WriteLine($"Количество повторений: {repetitions}");
        Console.WriteLine($"List: {listWatch.Elapsed.TotalMilliseconds:F4} мс");
        Console.WriteLine($"Dictionary: {dictionaryWatch.Elapsed.TotalMilliseconds:F4} мс");
    }

    // меню
    public static void ShowBar()
    {
        while (true)
        {
            Console.WriteLine("\n===== ИГРОВОЙ СЕРВЕР =====");
            Console.WriteLine("1 - Подключить нового игрока");
            Console.WriteLine("2 - Подключить старого игрока");
            Console.WriteLine("3 - Отключить игрока");
            Console.WriteLine("4 - Показать всех игроков");
            Console.WriteLine("5 - Найти игрока");
            Console.WriteLine("6 - Изменить характеристики");
            Console.WriteLine("7 - Показать информацию");
            Console.WriteLine("8 - Сравнить скорость поиска");
            Console.WriteLine("9 - Создать игровую комнату");
            Console.WriteLine("10 - Переместить игрока в комнату");
            Console.WriteLine("11 - Показать игровые комнаты");
            Console.WriteLine("0 - Выход");

            try
            {
                int a = int.Parse(Console.ReadLine());

                switch (a)
                {
                    case 1:
                        AddNewPlayer();
                        break;

                    case 2:
                        AddOldPlayer();
                        break;

                    case 3:
                        Disconect();
                        break;

                    case 4:
                        WriteAllPlayers();
                        break;

                    case 5:
                        FindPlayer();
                        break;

                    case 6:
                        ChangeCharacteristics();
                        break;

                    case 7:
                        ShowInfo();
                        break;

                    case 8:
                        Console.WriteLine("Введите логин игрока для проверки:");
                        string log = Console.ReadLine();
                        CompareSearch(log);
                        break;

                    case 9:
                        CreateRoom();
                        break;

                    case 10:
                        MovePlayerToRoom();
                        break;

                    case 11:
                        ShowRooms();
                        break;

                    case 0:
                        Console.WriteLine("Выход из программы");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
            }
        }
    }

    public static void Main()
    {
        LoadPlayers("players.csv");
        ShowBar();
    }
}
