using System;

namespace Game;
public abstract class GameObject
{
    public int X {get; private set;}
    public int Y {get; private set;}

    public GameObject(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);


}