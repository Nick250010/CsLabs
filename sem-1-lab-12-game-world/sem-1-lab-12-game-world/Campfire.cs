using System;

namespace Game;

public class Campfire : GameObject
{
    public Campfire(int x, int y) : base( x, y){}

    public override char MapSymbol
    {
        get {return 'F';}
    }
    public override string Interact(Player player)
    {
        player.RestoreHealth(5);
        return "Игрок получил 5 регенерации";
    }
}