using System;
using System.Collections.Generic;
class Program {
    static void Main() {
        Dictionary<int, string> products =
            new Dictionary<int, string>();
        products.Add(101, "Extra Virgin 500 ml");
        products.Add(102, "Virgin 250 ml");
        products[102] = "Virgin 500 ml";
        products.Remove(101);
        foreach (var item in products)
            Console.WriteLine(item.Key + ": " + item.Value);
    }
}
