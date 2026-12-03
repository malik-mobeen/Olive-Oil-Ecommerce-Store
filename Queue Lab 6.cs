using System;
using System.Collections;
class Program {
    static void Main() {
        Queue orders = new Queue();
        orders.Enqueue("ORD101");
        orders.Enqueue("ORD102");
        orders.Enqueue("ORD103");
        while (orders.Count > 0)
            Console.WriteLine(orders.Dequeue());
    }
}
