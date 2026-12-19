
using System;
using System.Linq;
using NUnit.Framework;
using Invent;

[TestFixture]
public class ItemStackTests
{
    [Test]
    public void Constructor_CreatesStack()
    {
        var stack = new ItemStack("Камень", 10);

        Assert.That(stack.name, Is.EqualTo("Камень"));
        Assert.That(stack.count, Is.EqualTo(10));
    }

    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10).Split(3);

        Assert.That(result.Select(x => x.count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Split_DividesEvenly()
    {
        var result = new ItemStack("Камень", 12).Split(3);

        Assert.That(result.Select(x => x.count),
            Is.EqualTo(new[] { 4, 4, 4 }));
    }

    [Test]
    public void Split_InvalidParts_ThrowsException()
    {
        var stack = new ItemStack("Камень", 10);

        Assert.Throws<Exception>(() => stack.Split(0));
        Assert.Throws<Exception>(() => stack.Split(11));
    }

    [Test]
    public void Add_TwoStacks_ReturnsCombinedStack()
    {
        var first = new ItemStack("Камень", 10);
        var second = new ItemStack("Камень", 15);

        var result = first + second;

        Assert.That(result.name, Is.EqualTo("Камень"));
        Assert.That(result.count, Is.EqualTo(25));
    }

    [Test]

    public void Add_DifferentItems_ThrowsException()
    {
        var first = new ItemStack("Камень", 10);
        var second = new ItemStack("Факел", 5);

        Assert.Throws<Exception>(() =>
        {
            var result = first + second;
        });
}

    [Test]
    public void Subtract_RemovesItems()
    {
        var stack = new ItemStack("Камень", 10);

        var result = stack - 3;

        Assert.That(result.count, Is.EqualTo(7));
        Assert.That(result.name, Is.EqualTo("Камень"));
    }

    [Test]
    public void Subtract_InvalidAmount_ThrowsException()
    {
        var stack = new ItemStack("Камень", 10);

        Assert.Throws<Exception>(() =>
        {
            var result = stack - 0;
        });

        Assert.Throws<Exception>(() =>
        {
            var result = stack - 11;
        });
    }

    [Test]
    public void Equality_IdenticalStacks_ReturnsTrue()
    {
        var first = new ItemStack("Камень", 10);
        var second = new ItemStack("Камень", 10);

        Assert.That(first == second, Is.True);
        Assert.That(first != second, Is.False);
    }

    [Test]
    public void Equality_DifferentStacks_ReturnsFalse()
    {
        var first = new ItemStack("Камень", 10);
        var second = new ItemStack("Факел", 10);

        Assert.That(first == second, Is.False);
        Assert.That(first != second, Is.True);
    }

    [Test]
    public void GetMaxCount_ReturnsCorrectLimit()
    {
        Assert.That(ItemStack.GetMaxCount("Камень"), Is.EqualTo(999));
        Assert.That(ItemStack.GetMaxCount("Факел"), Is.EqualTo(99));
        Assert.That(ItemStack.GetMaxCount("Железный слиток"), Is.EqualTo(999));
    }

    [Test]
    public void SplitWithOverflow_SplitsIntoLimitedStacks()
    {
        var stack = new ItemStack("Факел", 205);

        var result = ItemStack.SplitWithOverflow(stack);

        Assert.That(result.Select(x => x.count),
            Is.EqualTo(new[] { 99, 99, 7 }));
    }

    [Test]
    public void ToString_ReturnsCorrectText()
    {
        var stack = new ItemStack("Камень", 10);

        Assert.That(stack.ToString(), Is.EqualTo("Камень x10"));
    }
}
