
using GameReplay;

namespace Game;

class Program
{
    public static void Main()
    {
        World world = World.Load("world.txt");
        Scenario scenario = new Scenario("interactions.txt");

        GameSession session = new GameSession(world, scenario);

        ReplayScreen.Run(session);
    }
}
