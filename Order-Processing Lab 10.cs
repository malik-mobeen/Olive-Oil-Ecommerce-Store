using System;
class Program {
    static void Main() {
        int stock = 25, quantity = 2;
        decimal price = 1800m;
        if (quantity > 0 && quantity <= stock) {
            stock -= quantity;
            Console.WriteLine("Order confirmed (COD)");
            Console.WriteLine("Total: PKR " + price * quantity);
            Console.WriteLine("Remaining stock: " + stock);
        } else {
            Console.WriteLine("Order rejected");
        }
    }
}
