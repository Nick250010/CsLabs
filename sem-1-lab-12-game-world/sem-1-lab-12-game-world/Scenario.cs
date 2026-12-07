using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;


namespace Game;
public class Scenario
{
    private List<(int X,int Y)> interactions;

    public Scenario(string path)
    {
        string[] lines = File.ReadAllLines(path);
        interactions = new List<(int X, int Y)>();
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            interactions.Add((x, y));
        }
    }

    public int TotalSteps
    {
        get { return interactions.Count; }
    }

    public (int X, int Y) GetStep(int index)
    {
        if (index < 0 || index >= interactions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        return (interactions[index].X,interactions[index].Y);
    }
}