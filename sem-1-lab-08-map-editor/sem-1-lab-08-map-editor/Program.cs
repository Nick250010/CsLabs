
using System;
using System.IO;
using System.Collections.Generic;

namespace MainProject;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public char Type;

    public void Show()
    {
        Console.Write(Type);
    }
}

public struct Player
{
    public Position Position;
}

public class MapSnapshot
{
    public Cell[,] Cells { get; private set; }
    public Position PlayerPosition { get; private set; }
    public bool HasPlayer { get; private set; }

    public MapSnapshot(Cell[,] cells, Position playerPosition, bool hasPlayer)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
        HasPlayer = hasPlayer;
    }
}

public class Map
{
    public int height;
    public int width;

    public Cell[,] cells;
    public Player Player;
    public bool hasPlayer;

    private List<MapSnapshot> snapshots = new List<MapSnapshot>();

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть больше нуля.");
        }

        this.width = width;
        this.height = height;
        cells = new Cell[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                cells[i, j].Type = '.';
            }
        }
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public void Display()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (hasPlayer && Player.Position.X == j && Player.Position.Y == i)
                {
                    Console.Write('P');
                }
                else
                {
                    cells[i, j].Show();
                }
            }

            Console.WriteLine();
        }
    }

    public void SetCell(int x, int y, char type)
    {
        if (!IsInside(x, y))
        {
            Console.WriteLine("Некорректные координаты.");
            return;
        }

        if (type == 'P')
        {
            Console.WriteLine("Для размещения игрока используйте отдельную команду.");
            return;
        }

        cells[y, x].Type = type;
    }

    public void PlacePlayer(int x, int y)
    {
        if (!IsInside(x, y))
        {
            Console.WriteLine("Некорректные координаты.");
            return;
        }

        Player.Position = new Position(x, y);
        hasPlayer = true;
    }

    public void MovePlayer(Position position)
    {
        MovePlayer(position.X, position.Y);
    }

    public void MovePlayer(int x, int y)
    {
        if (!hasPlayer)
        {
            Console.WriteLine("Игрок ещё не размещён.");
            return;
        }

        if (!IsInside(x, y))
        {
            Console.WriteLine("Некорректные координаты.");
            return;
        }

        Player.Position = new Position(x, y);
    }

    public MapSnapshot CreateSnapshot()
    {
        Cell[,] snapshotCells = new Cell[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                snapshotCells[i, j] = cells[i, j];
            }
        }

        MapSnapshot snapshot = new MapSnapshot(
            snapshotCells,
            Player.Position,
            hasPlayer
        );

        snapshots.Add(snapshot);

        Console.WriteLine($"Контрольная точка №{snapshots.Count - 1} создана.");

        return snapshot;
    }

    public void Restore(MapSnapshot snapshot)
    {
        if (snapshot == null ||
            snapshot.Cells.GetLength(0) != height ||
            snapshot.Cells.GetLength(1) != width)
        {
            Console.WriteLine("Некорректный снимок.");
            return;
        }

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                cells[i, j] = snapshot.Cells[i, j];
            }
        }

        Player.Position = snapshot.PlayerPosition;
        hasPlayer = snapshot.HasPlayer;
    }

    public void DisplaySnapshots()
    {
        if (snapshots.Count == 0)
        {
            Console.WriteLine("Контрольные точки отсутствуют.");
            return;
        }

        Console.WriteLine("Список контрольных точек:");

        for (int i = 0; i < snapshots.Count; i++)
        {
            Console.WriteLine($"{i} - Контрольная точка №{i}");
        }
    }

    public void RestoreSnapshot(int index)
    {
        if (index < 0 || index >= snapshots.Count)
        {
            Console.WriteLine("Такой контрольной точки не существует.");
            return;
        }

        Restore(snapshots[index]);
        Console.WriteLine("Карта восстановлена.");
    }

    public void SaveToFile(string fileName)
    {
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            writer.WriteLine($"{width}|{height}");

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    if (hasPlayer && Player.Position.X == j && Player.Position.Y == i)
                    {
                        writer.Write('P');
                    }
                    else
                    {
                        writer.Write(cells[i, j].Type);
                    }
                }

                writer.WriteLine();
            }
        }
    }

    public static Map Load(string fileName)
    {
        string[] lines = File.ReadAllLines(fileName);

        if (lines.Length == 0)
        {
            throw new FormatException("Файл карты пуст.");
        }

        string[] dimensions = lines[0].Split('|');

        if (dimensions.Length != 2 ||
            !int.TryParse(dimensions[0], out int width) ||
            !int.TryParse(dimensions[1], out int height) ||
            width <= 0 || height <= 0)
        {
            throw new FormatException("Некорректные размеры карты.");
        }

        if (lines.Length != height + 1)
        {
            throw new FormatException("Некорректная высота карты.");
        }

        Map map = new Map(width, height);

        for (int i = 0; i < height; i++)
        {
            if (lines[i + 1].Length != width)
            {
                throw new FormatException("Некорректная ширина карты.");
            }

            for (int j = 0; j < width; j++)
            {
                char type = lines[i + 1][j];

                if (type == 'P')
                {
                    if (map.hasPlayer)
                    {
                        throw new FormatException("На карте найдено несколько игроков.");
                    }

                    map.Player.Position = new Position(j, i);
                    map.hasPlayer = true;
                    map.cells[i, j].Type = '.';
                }
                else
                {
                    map.cells[i, j].Type = type;
                }
            }
        }

        return map;
    }
}

public class Program
{
    public static bool TryReadInt(string prompt, out int value)
    {
        Console.Write(prompt);

        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out value))
        {
            Console.WriteLine("Введите целое число.");
            return false;
        }

        return true;
    }

    public static void ChangeCell(Map map)
    {
        if (!TryReadInt("Координата X: ", out int x))
        {
            return;
        }

        if (!TryReadInt("Координата Y: ", out int y))
        {
            return;
        }

        Console.Write("Новый тип клетки: ");
        string input = Console.ReadLine() ?? "";

        if (input.Length != 1)
        {
            Console.WriteLine("Введите один символ.");
            return;
        }

        map.SetCell(x, y, input[0]);
    }

    public static void PlacePlayer(Map map)
    {
        if (!TryReadInt("Координата X игрока: ", out int x))
        {
            return;
        }

        if (!TryReadInt("Координата Y игрока: ", out int y))
        {
            return;
        }

        map.PlacePlayer(x, y);
    }

    public static void MovePlayer(Map map)
    {
        if (!TryReadInt("Новая координата X: ", out int x))
        {
            return;
        }

        if (!TryReadInt("Новая координата Y: ", out int y))
        {
            return;
        }

        map.MovePlayer(x, y);
    }

    public static void RestoreSnapshot(Map map)
    {
        map.DisplaySnapshots();

        if (!TryReadInt("Введите номер контрольной точки: ", out int index))
        {
            return;
        }

        map.RestoreSnapshot(index);
    }

    public static Map CreateMap(Map currentMap)
    {
        if (!TryReadInt("Ширина: ", out int width))
        {
            return currentMap;
        }

        if (!TryReadInt("Высота: ", out int height))
        {
            return currentMap;
        }

        if (width <= 0 || height <= 0)
        {
            Console.WriteLine("Размеры карты должны быть больше нуля.");
            return currentMap;
        }

        Map newMap = new Map(width, height);
        Console.WriteLine("Новая карта создана.");

        return newMap;
    }

    public static void Main()
    {
        Map map = Map.Load("map.txt");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Разместить игрока");
            Console.WriteLine("4 - Переместить игрока");
            Console.WriteLine("5 - Создать контрольную точку");
            Console.WriteLine("6 - Показать контрольные точки");
            Console.WriteLine("7 - Восстановить контрольную точку");
            Console.WriteLine("8 - Сохранить карту");
            Console.WriteLine("9 - Создать новую карту");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите команду: ");

            string command = Console.ReadLine() ?? "";

            switch (command)
            {
                case "1":
                    map.Display();
                    break;

                case "2":
                    ChangeCell(map);
                    break;

                case "3":
                    PlacePlayer(map);
                    break;

                case "4":
                    MovePlayer(map);
                    break;

                case "5":
                    map.CreateSnapshot();
                    break;

                case "6":
                    map.DisplaySnapshots();
                    break;

                case "7":
                    RestoreSnapshot(map);
                    break;

                case "8":
                    map.SaveToFile("map.txt");
                    Console.WriteLine("Карта сохранена.");
                    break;

                case "9":
                    map = CreateMap(map);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }
}
