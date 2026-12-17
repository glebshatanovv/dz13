using System;

// Атрибут можно применять к классам
[AttributeUsage(AttributeTargets.Class)]
class BuildingDeveloperInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string Organization { get; }

    public BuildingDeveloperInfoAttribute(
        string developerName,
        string organization)
    {
        DeveloperName = developerName;
        Organization = organization;
    }
}

[BuildingDeveloperInfo("Имя разработчика", "Название организации")]
class Building
{
    private static int lastNumber = 0;

    private int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    public Building()
    {
        lastNumber++;
        number = lastNumber;
    }

    public int Number
    {
        get { return number; }
    }

    public double Height
    {
        get { return height; }
        set
        {
            if (value > 0)
                height = value;
        }
    }

    public int Floors
    {
        get { return floors; }
        set
        {
            if (value > 0)
                floors = value;
        }
    }

    public int Apartments
    {
        get { return apartments; }
        set
        {
            if (value > 0)
                apartments = value;
        }
    }

    public int Entrances
    {
        get { return entrances; }
        set
        {
            if (value > 0)
                entrances = value;
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Номер здания: {Number}");
        Console.WriteLine($"Высота: {Height} м");
        Console.WriteLine($"Этажей: {Floors}");
        Console.WriteLine($"Квартир: {Apartments}");
        Console.WriteLine($"Подъездов: {Entrances}");
    }
}

class Program
{
    static void Main()
    {
        Building building = new Building
        {
            Height = 30,
            Floors = 10,
            Apartments = 100,
            Entrances = 4
        };

        building.PrintInfo();

        // Получаем атрибут класса Building из метаданных
        object[] attributes =
            typeof(Building).GetCustomAttributes(
                typeof(BuildingDeveloperInfoAttribute),
                false);

        foreach (BuildingDeveloperInfoAttribute attribute in attributes)
        {
            Console.WriteLine("\nИнформация об атрибуте:");
            Console.WriteLine("Разработчик: " + attribute.DeveloperName);
            Console.WriteLine("Организация: " + attribute.Organization);
        }
    }
}