using System;
using System.Collections;
class Program {
    static void Main() {
        SortedList prices = new SortedList();
        prices.Add(1000, 3200);
        prices.Add(250, 950);
        prices.Add(500, 1800);
        foreach (DictionaryEntry item in prices)
            Console.WriteLine(item.Key + " ml: PKR " + item.Value);
    }
}
