namespace Week5workshop;

/*class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public void Start()
    {
        Console.WriteLine(Brand + " is starting.");
    }

    public void Stop()
    {
        Console.WriteLine(Brand + " is stopping.");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Speed: " + Speed + " km/h");
    }
    */
    
    abstract class Vehicle
    {
        public abstract void StartEngine();

        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    



