using System;


namespace Game;
public class Player
    {
        private int x,y;
        public int Health{get; private set;}

        public Player(int x,int y)
        {
            this.x = x;
            this.y = y;
            this.Health = 30;
        }


        public void TakeDamage(int amount)
        {
            if(amount <= 0){ throw new ArgumentException("Урон не может быть <= 0");}
            Health = Math.Max(0,Health-amount);
        }

        public void RestoreHealth(int amount)
        {
            if(amount <= 0){ throw new ArgumentException("Регенерация не может быть <= 0");}
            Health = Math.Min(30,Health+amount);
        }
    }