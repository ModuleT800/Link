
using System;
using System.Linq;
using System.Collections.Generic;

class Device
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public double Price { get; set; }

    public Device(string name, string manufacturer, double price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Name} | {Manufacturer} | Price: {Price}";
    }
}

class Phone
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public double Price { get; set; }
    public DateTime ReleaseDate { get; set; }

    public Phone(string name, string manufacturer,
        double price, DateTime releaseDate)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        ReleaseDate = releaseDate;
    }

    public override string ToString()
    {
        return $"{Name} | {Manufacturer} | Price: {Price} | " +
               $"Release date: {ReleaseDate:dd.MM.yyyy}";
    }
}

class Program
{
    static void Main()
    {
        // Task 1
        Console.WriteLine("========== TASK 1 ==========");

        string[] countries1 =
        {
            "Ukraine", "Germany", "France",
            "Poland", "Italy", "Spain"
        };

        string[] countries2 =
        {
            "Ukraine", "Germany", "Japan",
            "USA", "Canada", "Italy"
        };

        var difference = countries1.Except(countries2);

        Console.WriteLine("\nDifference:");

        foreach (var country in difference)
            Console.WriteLine(country);

        var intersection = countries1.Intersect(countries2);

        Console.WriteLine("\nIntersection:");

        foreach (var country in intersection)
            Console.WriteLine(country);

        var union = countries1.Union(countries2);

        Console.WriteLine("\nUnion:");

        foreach (var country in union)
            Console.WriteLine(country);

        string[] countries3 =
        {
            "Ukraine", "Germany", "France",
            "Ukraine", "Italy", "France"
        };

        var distinct = countries3.Distinct();

        Console.WriteLine("\nFirst array without duplicates:");

        foreach (var country in distinct)
            Console.WriteLine(country);


        // Task 2
        Device[] devices1 =
        {
            new Device("Laptop", "ASUS", 1200),
            new Device("Phone", "Samsung", 800),
            new Device("Monitor", "LG", 400),
            new Device("Keyboard", "Logitech", 100)
        };

        Device[] devices2 =
        {
            new Device("Tablet", "Samsung", 500),
            new Device("TV", "Sony", 900),
            new Device("Mouse", "Logitech", 50),
            new Device("Headphones", "Apple", 300)
        };

        // Разница по производителю
        var deviceDifference = devices1
            .GroupJoin(
                devices2,
                d1 => d1.Manufacturer,
                d2 => d2.Manufacturer,
                (d1, group) => new { d1, group })
            .Where(x => !x.group.Any())
            .Select(x => x.d1);

        Console.WriteLine("\nDevice difference:");

        foreach (var device in deviceDifference)
            Console.WriteLine(device);

        var deviceIntersection = devices1
            .Join(
                devices2,
                d1 => d1.Manufacturer,
                d2 => d2.Manufacturer,
                (d1, d2) => d1)
            .GroupBy(d => d.Manufacturer)
            .Select(g => g.First());

        Console.WriteLine("\nDevice intersection:");

        foreach (var device in deviceIntersection)
            Console.WriteLine(device);

        var deviceUnion = devices1
            .Concat(devices2)
            .GroupBy(d => d.Manufacturer)
            .Select(g => g.First());

        Console.WriteLine("\nDevice union:");

        foreach (var device in deviceUnion)
            Console.WriteLine(device);


        // Task 3
        Phone[] phones =
        {
            new Phone("iPhone 13", "Apple", 600,
                new DateTime(2021, 9, 24)),

            new Phone("iPhone 14", "Apple", 800,
                new DateTime(2022, 9, 16)),

            new Phone("Galaxy S22", "Samsung", 550,
                new DateTime(2022, 2, 25)),

            new Phone("Galaxy S23", "Samsung", 750,
                new DateTime(2023, 2, 17)),

            new Phone("Xperia 5", "Sony", 450,
                new DateTime(2021, 9, 30)),

            new Phone("Redmi Note 12", "Xiaomi", 250,
                new DateTime(2023, 1, 11)),

            new Phone("iPhone 15", "Apple", 1000,
                new DateTime(2023, 9, 22)),

            new Phone("Galaxy S21", "Samsung", 400,
                new DateTime(2021, 1, 29)),

            new Phone("Redmi Note 13", "Xiaomi", 350,
                new DateTime(2024, 1, 15)),

            new Phone("Xperia 10", "Sony", 300,
                new DateTime(2020, 2, 1))
        };

        Console.WriteLine("\nTotal phones: " + phones.Count());

        Console.WriteLine("Phones with price more than 100: " +
            phones.Count(p => p.Price > 100));

        Console.WriteLine("Phones with price from 400 to 700: " +
            phones.Count(p => p.Price >= 400 && p.Price <= 700));

        Console.WriteLine("Apple phones: " +
            phones.Count(p => p.Manufacturer == "Apple"));

        var cheapestPhone = phones.MinBy(p => p.Price);

        Console.WriteLine("\nCheapest phone:");
        Console.WriteLine(cheapestPhone);

        var expensivePhone = phones.MaxBy(p => p.Price);

        Console.WriteLine("\nMost expensive phone:");
        Console.WriteLine(expensivePhone);

        var oldestPhone = phones.MinBy(p => p.ReleaseDate);

        Console.WriteLine("\nOldest phone:");
        Console.WriteLine(oldestPhone);

        var newestPhone = phones.MaxBy(p => p.ReleaseDate);

        Console.WriteLine("\nNewest phone:");
        Console.WriteLine(newestPhone);

        Console.WriteLine("\nAverage phone price: " +
            phones.Average(p => p.Price));


        // Task 4
        var top5Expensive = phones
            .OrderByDescending(p => p.Price)
            .Take(5);

        Console.WriteLine("\nTop 5 mostexpensive phones:");

        foreach (var phone in top5Expensive)
            Console.WriteLine(phone);

        var top5Cheap = phones
            .OrderBy(p => p.Price)
            .Take(5);

        Console.WriteLine("\nTop 5 most cheap phones:");

        foreach (var phone in top5Cheap)
            Console.WriteLine(phone);

        var top3Oldest = phones
            .OrderBy(p => p.ReleaseDate)
            .Take(3);

        Console.WriteLine("\nTop 3 oldest phones:");

        foreach (var phone in top3Oldest)
            Console.WriteLine(phone);

        var last3Phones = phones
            .OrderByDescending(p => p.ReleaseDate)
            .Take(3);

        Console.WriteLine("\nLast 3 released phones:");

        foreach (var phone in last3Phones)
            Console.WriteLine(phone);

        
        // Task 5
        var manufacturerStatistics = phones
            .GroupBy(p => p.Manufacturer);

        Console.WriteLine("\nPhones by manufacturer:");

        foreach (var group in manufacturerStatistics)
        {
            Console.WriteLine($"{group.Key} - {group.Count()}");
        }

        var modelStatistics = phones
            .GroupBy(p => p.Name);

        Console.WriteLine("\nPhones by model:");

        foreach (var group in modelStatistics)
        {
            Console.WriteLine($"{group.Key} - {group.Count()}");
        }

        var yearStatistics = phones
            .GroupBy(p => p.ReleaseDate.Year)
            .OrderBy(g => g.Key);

        Console.WriteLine("\nPhones by year:");

        foreach (var group in yearStatistics)
        {
            Console.WriteLine($"{group.Key} - {group.Count()}");
        }
    }
}