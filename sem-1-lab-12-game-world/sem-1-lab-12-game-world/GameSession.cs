
using GameReplay;
using System;
using System.IO;
using System.Text;

namespace Game;

public class GameSession : IReplaySession
{
    private World world;
    private Scenario scenario;
    private int nextStep;

    private StringBuilder journal = new StringBuilder();
    private ReplayCell? lastTarget;

    public GameSession(World world, Scenario scenario)
    {
        this.world = world;
        this.scenario = scenario;
        nextStep = 0;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            world.GetMapRows(),
            world.Player.Health,
            nextStep,
            scenario.TotalSteps,
            lastTarget,
            journal.ToString()
        );
    }

    public void Step()
    {
        if (nextStep >= scenario.TotalSteps)
        {
            return;
        }

        (int X, int Y) target = scenario.GetStep(nextStep);

        lastTarget = new ReplayCell(target.X, target.Y);

        GameObject gameObject = world.FindAt(target.X, target.Y);

        int previousHealth = world.Player.Health;
        string result;

        if (gameObject == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = gameObject.Interact(world.Player);
        }

        int currentHealth = world.Player.Health;

        if (currentHealth != previousHealth)
        {
            result += " Здоровье: " + currentHealth + ".";
        }

        nextStep++;

        journal.AppendGameEvent(
            nextStep,
            target.X,
            target.Y,
            result
        );

        if (nextStep == scenario.TotalSteps)
        {
            journal.Append("Итоговое здоровье: ");
            journal.Append(world.Player.Health);
            journal.AppendLine(".");

            File.WriteAllText("game.log", journal.ToString());
        }
    }
}
