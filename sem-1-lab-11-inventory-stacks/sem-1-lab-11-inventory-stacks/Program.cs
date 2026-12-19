
using System;
using System.Collections.Generic;
using System.IO;

namespace Invent;

public class ItemStack
{
    public string name;
    public int count;

    public ItemStack(string itemName, int itemCount)
    {
        this.name = itemName;
        this.count = itemCount;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first is null || second is null)
        {
            throw new ArgumentNullException("Стопка не может быть null!");
        }

        if (first.name != second.name)
        {
            throw new Exception("Нельзя объединить разные предметы!");
        }

        int totalCount = checked(first.count + second.count);

        return new ItemStack(first.name, totalCount);
    }

    public static ItemStack operator -(ItemStack first, int amount)
    {
        if (first is null)
        {
            throw new ArgumentNullException(nameof(first));
        }

        if (amount <= 0 || amount > first.count)
        {
            throw new Exception("Нельзя вычесть такое количество!");
        }

        return new ItemStack(first.name, first.count - amount);
    }

    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.name == second.name && first.count == second.count;
    }

    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override bool Equals(object obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(name, count);
    }

    public override string ToString()
    {
        return $"{name} x{count}";
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > count)
        {
            throw new Exception("Нельзя разделить стопку на такое количество частей!");
        }

        List<ItemStack> result = new List<ItemStack>();

        int partCount = count / parts;
        int remainder = count % parts;

        for (int i = 0; i < parts; i++)
        {
            int amount = partCount;

            if (i == 0)
            {
                amount += remainder;
            }

            result.Add(new ItemStack(name, amount));
        }

        return result;
    }

    public static int GetMaxCount(string itemName)
    {
        if (itemName == "Камень")
        {
            return 999;
        }

        if (itemName == "Факел")
        {
            return 99;
        }

        if (itemName == "Железный слиток")
        {
            return 999;
        }

        return 999;
    }

    public static List<ItemStack> SplitWithOverflow(ItemStack stack)
    {
        List<ItemStack> result = new List<ItemStack>();

        int maxCount = GetMaxCount(stack.name);
        int remaining = stack.count;

        while (remaining > 0)
        {
            int amount = Math.Min(remaining, maxCount);

            result.Add(new ItemStack(stack.name, amount));

            remaining -= amount;
        }

        return result;
    }
}

class Program
{
    public static List<ItemStack> inventory = new List<ItemStack>();

    public static bool TryReadPositiveInt(string prompt, out int value)
    {
        Console.Write(prompt);

        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out value) || value <= 0)
        {
            Console.WriteLine("Введите положительное целое число!");
            return false;
        }

        return true;
    }

    public static bool TryReadStackIndex(string prompt, out int index)
    {
        index = -1;

        if (!TryReadPositiveInt(prompt, out int number))
        {
            return false;
        }

        if (number > inventory.Count)
        {
            Console.WriteLine("Неверный номер стопки!");
            return false;
        }

        index = number - 1;
        return true;
    }

    public static void CreatStopk()
    {
        Console.Write("Введите имя предмета который хотите добавить: ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Имя предмета не может быть пустым!");
            return;
        }

        if (!TryReadPositiveInt("\nВведите его количество: ", out int count))
        {
            return;
        }

        ItemStack item = new ItemStack(name, count);
        inventory.Add(item);
    }

    public static void MergeStacks()
    {
        ShowInventory();

        if (!TryReadStackIndex("Введите номер первой стопки: ", out int firstIndex))
        {
            return;
        }

        if (!TryReadStackIndex("Введите номер второй стопки: ", out int secondIndex))
        {
            return;
        }

        if (firstIndex == secondIndex)
        {
            Console.WriteLine("Нужно выбрать две разные стопки!");
            return;
        }

        try
        {
            ItemStack merged = inventory[firstIndex] + inventory[secondIndex];

            List<ItemStack> result = ItemStack.SplitWithOverflow(merged);

            int insertIndex = Math.Min(firstIndex, secondIndex);

            inventory.RemoveAt(Math.Max(firstIndex, secondIndex));
            inventory.RemoveAt(insertIndex);

            inventory.InsertRange(insertIndex, result);

            Console.WriteLine("Стопки объединены!");
        }
        catch (Exception error)
        {
            Console.WriteLine(error.Message);
        }
    }

    public static void SplitStack()
    {
        ShowInventory();

        if (!TryReadStackIndex("Введите номер стопки: ", out int index))
        {
            return;
        }

        if (!TryReadPositiveInt("На сколько частей разделить стопку: ", out int parts))
        {
            return;
        }

        try
        {
            List<ItemStack> result = inventory[index].Split(parts);

            inventory.RemoveAt(index);
            inventory.InsertRange(index, result);

            Console.WriteLine("Стопка разделена!");
        }
        catch (Exception error)
        {
            Console.WriteLine(error.Message);
        }
    }

    public static void CompareStacks()
    {
        ShowInventory();

        if (!TryReadStackIndex("Введите номер первой стопки: ", out int firstIndex))
        {
            return;
        }

        if (!TryReadStackIndex("Введите номер второй стопки: ", out int secondIndex))
        {
            return;
        }

        if (inventory[firstIndex] == inventory[secondIndex])
        {
            Console.WriteLine("Стопки одинаковые!");
        }
        else
        {
            Console.WriteLine("Стопки разные!");
        }
    }

    public static void ShowInventory()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст!");
            return;
        }

        Console.WriteLine("\nВаш инвентарь:");

        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {inventory[i]}");
        }
    }

    public static void ReadFromFile()
    {
        string path = "stacks.txt";

        if (!File.Exists(path))
        {
            path = "lab-1-sem-11/stacks.txt";
        }

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл stacks.txt не найден!");
            return;
        }

        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts.Length != 2)
            {
                continue;
            }

            string name = parts[0];
            int count;

            if (int.TryParse(parts[1], out count) && count > 0)
            {
                inventory.Add(new ItemStack(name, count));
            }
        }

        Console.WriteLine("Предметы загружены!");
    }

    public static void ShowBar()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("6 - Прочитать предметы из сохранения");
            Console.WriteLine("0 - Выход");

            Console.Write("Выберите действие: ");

            string inputText = Console.ReadLine() ?? "";
            int input;

            if (!int.TryParse(inputText, out input))
            {
                Console.WriteLine("Введите номер пункта меню!");
                continue;
            }

            switch (input)
            {
                case 1:
                    CreatStopk();
                    break;

                case 2:
                    MergeStacks();
                    break;

                case 3:
                    SplitStack();
                    break;

                case 4:
                    CompareStacks();
                    break;

                case 5:
                    ShowInventory();
                    break;

                case 6:
                    ReadFromFile();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Такого действия нет!");
                    break;
            }
        }
    }

    public static void Main()
    {
        ShowBar();
    }
}
