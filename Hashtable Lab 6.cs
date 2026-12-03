using System;
using System.Collections;
class Program {
    static void Main() {
        Hashtable stock = new Hashtable();
        stock.Add("OIL101", 25);
        stock.Add("OIL102", 15);
        Console.WriteLine("OIL101: " + stock["OIL101"]);
    }
}
