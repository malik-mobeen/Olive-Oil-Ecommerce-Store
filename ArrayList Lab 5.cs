using System;
using System.Collections;
class Program {
    static void Main() {
        ArrayList oils = new ArrayList();
        oils.Add("Extra Virgin");
        oils.Add("Virgin");
        oils.Add("Refined");
        foreach (string oil in oils)
            Console.WriteLine(oil);
    }
}
