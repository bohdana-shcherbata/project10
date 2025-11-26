using System;


public interface IVehicle
{
    void Start();
    void Stop();
    void Drive();
}

public class Car : IVehicle
{
    public string Model { get; set; }
    public int HorsePower { get; set; }

    public Car(string model, int hp)
    {
        Model = model;
        HorsePower = hp;
    }

    public void Start() => Console.WriteLine($"{Model} запускається.");
    public void Stop() => Console.WriteLine($"{Model} зупиняється.");
    public void Drive() => Console.WriteLine($"{Model} їде по дорозі.");
}

public class Motorcycle : IVehicle
{
    public string Brand { get; set; }
    public bool HasABS { get; set; }

    public Motorcycle(string brand, bool abs)
    {
        Brand = brand;
        HasABS = abs;
    }

    public void Start() => Console.WriteLine($"{Brand} мотоцикл заводиться.");
    public void Stop() => Console.WriteLine($"{Brand} мотоцикл зупиняється.");
    public void Drive() => Console.WriteLine($"{Brand} мотоцикл їде швидко.");
}

public class Truck : IVehicle
{
    public string Name { get; set; }
    public double LoadCapacity { get; set; }

    public Truck(string name, double capacity)
    {
        Name = name;
        LoadCapacity = capacity;
    }

    public void Start() => Console.WriteLine($"{Name} стартує.");
    public void Stop() => Console.WriteLine($"{Name} зупиняється.");
    public void Drive() => Console.WriteLine($"{Name} перевозить вантаж.");
}

public interface IPlayable
{
    void Play();
    void Pause();
    void Stop();
}

public interface IRecordable
{
    void Record();
}

public class MusicTrack : IPlayable, IRecordable
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public double Duration { get; set; }

    public MusicTrack(string title, string artist, double duration)
    {
        Title = title;
        Artist = artist;
        Duration = duration;
    }

    public void Play() => Console.WriteLine($"▶ Відтворення: {Title} - {Artist}");
    public void Pause() => Console.WriteLine($"⏸ Пауза: {Title}");
    public void Stop() => Console.WriteLine($"⏹ Зупинка треку.");
    public void Record() => Console.WriteLine($"⏺ Запис треку {Title}...");
}


// ===================== 3. Електронний пристрій =====================

public interface IProduct
{
    void DisplayInfo();
}

public interface IShoppable
{
    void AddToCart();
}

public class ElectronicDevice : IProduct
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public double Price { get; set; }

    public ElectronicDevice(string name, string manufacturer, double price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Пристрій: {Name}, Виробник: {Manufacturer}, Ціна: {Price} грн");
    }
}

public class Smartphone : ElectronicDevice, IShoppable
{
    public int CameraMP { get; set; }

    public Smartphone(string name, string manufacturer, double price, int cameraMP)
        : base(name, manufacturer, price)
    {
        CameraMP = cameraMP;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Камера: {CameraMP} MP");
    }

    public void AddToCart() => Console.WriteLine($"{Name} додано до кошика!");
}

public class Laptop : ElectronicDevice, IShoppable
{
    public int Ram { get; set; }

    public Laptop(string name, string manufacturer, double price, int ram)
        : base(name, manufacturer, price)
    {
        Ram = ram;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Оперативна пам'ять: {Ram} GB");
    }

    public void AddToCart() => Console.WriteLine($"{Name} додано до кошика!");
}


class Program
{
    static void Main()
    {
        Console.WriteLine("===== Завдання 1.1: Автопарк =====");
        IVehicle car = new Car("BMW X5", 300);
        IVehicle moto = new Motorcycle("Yamaha R1", true);
        IVehicle truck = new Truck("Volvo FH", 18000);

        car.Start(); car.Drive(); car.Stop();
        moto.Start(); moto.Drive(); moto.Stop();
        truck.Start(); truck.Drive(); truck.Stop();

        Console.WriteLine("\n===== Завдання 2.2: Музичний програвач =====");
        MusicTrack track = new MusicTrack("Believer", "Imagine Dragons", 3.2);
        track.Play();
        track.Pause();
        track.Record();
        track.Stop();

        Console.WriteLine("\n===== Завдання 3: Електронний магазин =====");
        Smartphone phone = new Smartphone("iPhone 15", "Apple", 45000, 48);
        Laptop laptop = new Laptop("Acer Nitro 5", "Acer", 38000, 16);

        phone.DisplayInfo();
        phone.AddToCart();

        Console.WriteLine();

        laptop.DisplayInfo();
        laptop.AddToCart();

        Console.WriteLine("\n=== Готово! ===");
    }
}
