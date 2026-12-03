using System;
using System.Collections;
class Program {
    static void Main() {
        Stack recent = new Stack();
        recent.Push("Extra Virgin 500 ml");
        recent.Push("Virgin 250 ml");
        while (recent.Count > 0)
            Console.WriteLine(recent.Pop());
    }
}
