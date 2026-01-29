

using System;
using System.Collections.Generic;
using System.IO;

static class Program
{
    static void Main()
    {
        Dictionary<int, string> vendingItems = CreateVendingItems();

        DisplayMenu(vendingItems);
        int choice = GetUserSelection();

        VendItem(vendingItems, choice);
    }

    static Dictionary<int, string> CreateVendingItems()
    {
        return new Dictionary<int, string>
        {
            { 1, "Doritos" },
            { 2, "Pepsi" },
            { 3, "Mini Donuts" },
            { 4, "Gatorade" }
        };
    }

    static void DisplayMenu(Dictionary<int, string> items)
    {
        Console.WriteLine("Free Vending Machine");
        Console.WriteLine("--------------------");

        foreach (var item in items)
        {
            Console.WriteLine($"{item.Key}. {item.Value}");
        }
    }

    static int GetUserSelection()
    {
        Console.Write("\nEnter the number of your selection: ");
        int selection;

        while (!int.TryParse(Console.ReadLine(), out selection))
        {
            Console.Write("Invalid input. Please enter a number: ");
        }

        return selection;
    }

    static void VendItem(Dictionary<int, string> items, int selection)
    {
        string logEntry;

        if (items.TryGetValue(selection, out var itemName))
        {
            Console.WriteLine($"\nVending {itemName}... Enjoy!");
            logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Successfully vended: {items[selection]}";

        }
        else
        {
            Console.WriteLine("\nInvalid selection. Nothing vended.");
            logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Successfully vended: {selection}";

        }
        LogActivity(logEntry);
    }

    static void LogActivity(string logEntry)
    {
        string logFilePath = "vending_log.txt";

        try
        {
            using var writer = new StreamWriter(logFilePath, true);
            writer.WriteLine(logEntry);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error logging activity: {ex.Message}");
        }
    }
}
