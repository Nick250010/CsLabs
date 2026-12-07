using System;

namespace Game;

public class Chest : GameObject
{
    private bool isOpened = false;
    private char Symbol = 'C';
    public Chest(int x, int y) : base( x, y){}

    public override char MapSymbol
    {
        
        get {return Symbol;}
    }
    public override string Interact(Player player)
    {
        if (!isOpened)
        {
            Symbol = 'c';
            isOpened = true;
            return "Вы открыли сундук";
        }
        return "Этот сундук был открытым";
    }
}