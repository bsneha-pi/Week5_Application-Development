namespace Week5workshop;

class Motorcycle : Vehicle
{
    public string Type { get; set; }

    public Motorcycle(string brand, int speed, string type)
        : base(brand, speed)
    {
        Type = type;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Type: " + Type);
    }
}