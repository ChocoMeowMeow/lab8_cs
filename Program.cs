using System;
using System.IO;
using System.Xml.Serialization;
using System.IO.Compression;
using System.Collections.Generic;

public enum eClassificationAnimal
{
    Herbivores,    // Травоядные
    Carnivores,    // Плотоядные
    Omnivores      // Всеядные
}
public enum eFavoriteFood
{
    Meat,          // Мясо
    Plants,        // Растения
    Everything     // Всё подряд
}

[Serializable]
[XmlInclude(typeof(Cow))]
[XmlInclude(typeof(Lion))]
[XmlInclude(typeof(Pig))]
[XmlRoot("Animal")]
public abstract class Animal
{
    public string Country { get; set; }
    public bool HideFromOtherAnimals { get; set; }
    public string Name { get; set; }
    public string WhatAnimal { get; set; }

    public Animal() { }
    public Animal(string country, bool hideFromOtherAnimals, string name, string whatAnimal)
    {
        Country = country;
        HideFromOtherAnimals = hideFromOtherAnimals;
        Name = name;
        WhatAnimal = whatAnimal;
    }
    ~Animal()
    {
        Console.WriteLine($"{Name} has been killed");
    }
    public abstract eClassificationAnimal GetClassificationAnimal();
    public abstract eFavoriteFood GetFavoriteFood();

    public virtual void SayHello()
    {
        Console.WriteLine($"I'm {Name} from {Country}");
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{Name} Information:");
        Console.WriteLine($"Country: {Country}");
        Console.WriteLine($"Type: {WhatAnimal}");
        Console.WriteLine($"Hide from other animals: {HideFromOtherAnimals}");
        Console.WriteLine($"Classification: {GetClassificationAnimal()}");
        Console.WriteLine($"Favorite Food: {GetFavoriteFood()}");
        Console.WriteLine();
    }
}

[Serializable]
public class Cow : Animal
{
    public Cow() : base("Farm", true, "Cow", "Pet") { }

    public override eClassificationAnimal GetClassificationAnimal() { return eClassificationAnimal.Herbivores; }
    public override eFavoriteFood GetFavoriteFood() { return eFavoriteFood.Plants; }

    public override void SayHello()
    {
        Console.WriteLine("Muuu, I'm Cow from Farm");
    }
}

[Serializable]
public class Lion : Animal
{
    public Lion() : base("Africa", false, "Lion", "Wild") { }

    public override eClassificationAnimal GetClassificationAnimal() { return eClassificationAnimal.Carnivores; }
    public override eFavoriteFood GetFavoriteFood() { return eFavoriteFood.Meat; }

    public override void SayHello()
    {
        Console.WriteLine("Rrrr, I'm Lion from Africa");
    }
}

[Serializable]
public class Pig : Animal
{
    public Pig() : base("Farm", true, "Pig", "Pet") { }

    public override eClassificationAnimal GetClassificationAnimal() { return eClassificationAnimal.Omnivores; }
    public override eFavoriteFood GetFavoriteFood() { return eFavoriteFood.Everything; }

    public override void SayHello()
    {
        Console.WriteLine("Oink, I'm Pig from Farm");
    }
}

public static class Program
{
    private static readonly string xmlFilePath = "animals.xml";
    private static readonly string compressedFilePath = "animals.xml.gz";

    public static void Main()
    {
        Console.WriteLine("Part 1 - Serialization and Deserialization:\n");
        DemonstrateSerialization();

        Console.WriteLine("Part 2 - File search and Compression:\n");
        DemonstrateFileSearchAndCompression();
    }

    // Демонстрация сериализации и десериализации (задание 1)
    private static void DemonstrateSerialization()
    {
        List<Animal> animals = new List<Animal> { // Создаем коллекцию животных
            new Cow { Name = "Burenka", Country = "Russia" },
            new Lion { Name = "Simba", Country = "Kenya", HideFromOtherAnimals = false },
            new Pig { Name = "Porky", Country = "USA", WhatAnimal = "Farm Animal" }
        };
        Console.WriteLine("Animals:");
        foreach (var animal in animals)
        {
            animal.PrintInfo();
            animal.SayHello();
            Console.WriteLine();
        }

        try
        { // Сериализация
            SerializeAnimals(animals, xmlFilePath);
            Console.WriteLine($"Animals serialized to: {Path.GetFullPath(xmlFilePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Serialization failed: {ex.Message}");
            return;
        }

        try
        { // Десериализация
            List<Animal> deserializedAnimals = DeserializeAnimals(xmlFilePath);
            Console.WriteLine("Animals deserialized successfully!\n");
            Console.WriteLine("Deserialized animals:");
            foreach (var animal in deserializedAnimals)
            {
                animal.PrintInfo();
                animal.SayHello();
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Deserialization failed: {ex.Message}");
        }
    }

    // Сериализация списка животных в XML
    private static void SerializeAnimals(List<Animal> animals, string filePath)
    {
        // Создание сериализатора c основным типом и дополнительными
        XmlSerializer serializer = new XmlSerializer(typeof(List<Animal>), new Type[] { typeof(Cow), typeof(Lion), typeof(Pig) });
        // Создание файлового потока
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            serializer.Serialize(fs, animals); //Преобразует список animals в XML
        }
    }

    // Десериализация списка животных из XML
    private static List<Animal> DeserializeAnimals(string filePath)
    {
        // Создание сериализатора
        XmlSerializer serializer = new XmlSerializer(typeof(List<Animal>), new Type[] { typeof(Cow), typeof(Lion), typeof(Pig) });
        // Открытие файла для чтения
        using (FileStream fs = new FileStream(filePath, FileMode.Open))
        {
            return (List<Animal>)serializer.Deserialize(fs);
        }

    }

    // Демонстрация поиска файлов и сжатия (задание 2)
    private static void DemonstrateFileSearchAndCompression()
    {
        Console.Write(@"Enter directory to search: (c:\Users\KK\Desktop\PROGRAMS\CSharpProjects\lab8\)");; // Получаем данные от пользователя
        string directory = Path.Combine("c:", "Users", "KK", "Desktop", "PROGRAMS", "CSharpProjects", "lab8");
        Console.Write("\nEnter file name: (animals.xml)");
        string fileName = "animals.xml";

        if (!Directory.Exists(directory))
        { // Проверяем существование директории
            Console.WriteLine("Directory doesn't exist!");
            return;
        }

        try // Поиск файла
        {
            string[] foundFiles = Directory.GetFiles(directory, fileName, SearchOption.AllDirectories);
            if (foundFiles.Length == 0)
            {
                Console.WriteLine("No files found.");
                return;
            }
            string fileToProcess = foundFiles[0]; // Берем первый найденный файл
            Console.WriteLine($"\nFound: {fileToProcess}");

            // Вывод содержимого файла через FileStream
            Console.WriteLine("\n---File Content---");
            using FileStream fs = new FileStream(fileToProcess, FileMode.Open, FileAccess.Read);
            using StreamReader reader = new StreamReader(fs);
            string content = reader.ReadToEnd();
            Console.WriteLine(content);

            // Сжатие файла
            Console.Write("\nDo you want to compress this file? (y/n): (y)");
            string answer = "y";
            if (answer.ToLower() == "y")
            {
                string compressedFile = fileToProcess + ".gz";
                using FileStream sourceStream = File.OpenRead(fileToProcess);
                using FileStream targetStream = File.Create(compressedFile);
                using GZipStream compressionStream = new GZipStream(targetStream, CompressionMode.Compress);
                sourceStream.CopyTo(compressionStream); // Копируем данные из исходного файла в сжатый поток
                Console.WriteLine($"\nFile compressed to: {compressedFile}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}