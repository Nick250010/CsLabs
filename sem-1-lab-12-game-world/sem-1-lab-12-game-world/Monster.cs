using System;

namespace Game;

public class Monster : GameObject
{
    public Monster(int x, int y) : base(x,y){}


    public override char MapSymbol
    {
        get { return 'M'; }
    }


    public override string Interact(Player player)
    {

        player.TakeDamage(10);

        return "Игрок получил 10 урона";
    }
}