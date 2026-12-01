namespace Week5workshop;

    using System;
using System.Collections.Generic;

abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value > 0)
            {
                price = value;
            }
            else
            {
                throw new ArgumentException("Price must be positive.");
            }
        }
    }

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }

    public abstract void ShowInfo();
}

class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price)
        : base(brand, price)
    {
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Device: Laptop");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }
}

class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price)
        : base(brand, price)
    {
    }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Device: Smartphone");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }
}

class ElectronicsStore
{
    private List<ElectronicDevice> devices =
        new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
        {
            Console.WriteLine("Device removed from store.");
        }
        else
        {
            Console.WriteLine("Device not found.");
        }
    }

    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            Console.WriteLine();

            device.ShowInfo();

            // Downcasting to access child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
        }
    }
}
