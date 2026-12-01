namespace Week5workshop;

class Program
{
    /*static void Main()
    {
        BankAccount account = new BankAccount("ACC101", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(2000);
        account.Withdraw(1000);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }*/
    /* static void Main()
     {
         Car car = new Car("Toyota", 180, 5);
         Motorcycle motorcycle = new Motorcycle("Yamaha", 120, "Sports");

         Console.WriteLine("Car Information:");
         car.Start();
         car.DisplayInfo();
         car.Stop();

         Console.WriteLine();

         Console.WriteLine("Motorcycle Information:");
         motorcycle.Start();
         motorcycle.DisplayInfo();
         motorcycle.Stop();
     }
 }*/

    /*  static void Main()
      {
          Printer printer = new Printer();

          printer.Print("Hello World");
          printer.Print(100);
          printer.Print("Welcome", 3);
      }*/


    /* static void Main()
     {
         NepaliTeacher nepaliTeacher = new NepaliTeacher("sneha");
         EnglishTeacher englishTeacher = new EnglishTeacher("John");

         Console.WriteLine("Nepali Teacher: " + nepaliTeacher.Name);
         nepaliTeacher.Teaching();
         nepaliTeacher.SalaryInfo();

         Console.WriteLine();

         Console.WriteLine("English Teacher: " + englishTeacher.Name);
         englishTeacher.Teaching();
         englishTeacher.SalaryInfo();
     }
 }*/

   /* static void Main()
    {
        Car car = new Car();
        Bike bike = new Bike();

        Console.WriteLine("Car:");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        Console.WriteLine("Bike:");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }*/
   
   static void Main()
   {
       ElectronicsStore store = new ElectronicsStore();

       Laptop laptop = new Laptop("Dell", 85000);
       Smartphone smartphone = new Smartphone("Samsung", 50000);

       store.AddDevice(laptop);
       store.AddDevice(smartphone);

       Console.WriteLine("\nAll Device Details:");
       store.ShowAllDeviceDetails();

       Console.WriteLine("\nRemoving Laptop:");
       store.RemoveDevice(laptop);

       Console.WriteLine("\nUpdated Device Details:");
       store.ShowAllDeviceDetails();
   }
}
   