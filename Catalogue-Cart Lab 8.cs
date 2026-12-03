using System;
class Program {
    static void Main() {
        decimal price = 1800m;
        int stock = 25, quantity = 2;
        if (quantity > 0 && quantity <= stock)
            Console.WriteLine("Cart total: PKR " + price * quantity);
        else
            Console.WriteLine("Invalid quantity");
    }
}
