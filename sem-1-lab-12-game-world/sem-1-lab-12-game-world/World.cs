
using System;
using System.IO;
using System.Collections.Generic;

namespace Game;

public class World
{
    private GameObject[,] objects;
    private string[] mapRows;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public Player Player { get; private set; }

    public World(int w, int h)
    {
        Width = w;
        Height = h;
        objects = new GameObject[h, w];
        mapRows = new string[h];
    }

    public void AddObject(GameObject gameObject)
    {
        objects[gameObject.Y, gameObject.X] = gameObject;
    }

    public GameObject FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        return objects[y, x];
    }

    public IReadOnlyList<string> GetMapRows()
    {
        List<string> rows = new List<string>();

        for (int y = 0; y < Height; y++)
        {
            char[] row = mapRows[y].ToCharArray();

            for (int x = 0; x < Width; x++)
            {
                GameObject gameObject = objects[y, x];

                if (gameObject != null)
                {
                    row[x] = gameObject.MapSymbol;
                }
            }

            rows.Add(new string(row));
        }

        return rows;
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] dimensions = lines[0].Split('|');

        int width = int.Parse(dimensions[0]);
        int height = int.Parse(dimensions[1]);

        World world = new World(width, height);

        for (int y = 0; y < height; y++)
        {
            world.mapRows[y] = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];

                switch (symbol)
                {
                    case 'M':
                        world.AddObject(new Monster(x, y));
                        break;

                    case 'F':
                        world.AddObject(new Campfire(x, y));
                        break;

                    case 'C':
                        world.AddObject(new Chest(x, y));
                        break;

                    case 'P':
                        world.Player = new Player(x, y);
                        break;
                }
            }
        }

        if (world.Player == null)
        {
            throw new Exception("Игрок не найден на карте!");
        }

        return world;
    }
}
