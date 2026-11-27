using NUnit.Framework;
using GameServerApp;

public class GameServerTests
{
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        GameServer.LoadPlayers("players.csv");

        var player = GameServer.FindInList("PixelMage");

        Assert.That(player, Is.Not.Null);
        Assert.That(player.Level, Is.EqualTo(12));
    }
}