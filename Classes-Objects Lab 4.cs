using System;
class OliveOil {
    public string Name;
    public int VolumeMl;
    public decimal Price;
    public void Display() {
        Console.WriteLine(Name + " - " + VolumeMl + " ml");
        Console.WriteLine("Price: PKR " + Price);
    }
}
class Customer {
    public string Name;
    public void Display() {
        Console.WriteLine("Customer: " + Name);
    }
}
class Program {
    static void Main() {
        OliveOil oil = new OliveOil();
        oil.Name = "Extra Virgin Olive Oil";
        oil.VolumeMl = 500;
        oil.Price = 1800;
        Customer c = new Customer();
        c.Name = "Ali";
        oil.Display();
        c.Display();
    }
}
