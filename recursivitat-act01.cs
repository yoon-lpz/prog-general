/*
 Escriu una funci recursiva que mostri per pantalla els nombres de n fins a 0
Exemple
Countdown(5)
Sortida:
5
4
3
2
1
 */

using System;

public class CountdownMain
{
    public static void Main()
    {
        Countdown(5);
    }

    public static void Countdown(int n)
    {
        Console.WriteLine(n);
        if (n > 0)
        {
            Countdown(n - 1);
        }
    }
}
