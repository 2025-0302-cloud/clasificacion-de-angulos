using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el valor del angulo en grados:");
        double angulo = Convert.ToDouble(Console.ReadLine());
        if (angulo < 0 || angulo > 360)
        {
            Console.WriteLine("El angulo debe estar entre 0 y 360 grados.");
        }
        else if (angulo < 90)
        {
            Console.WriteLine("El angulo es agudo.");
        }
        else if (angulo == 90)
        {
            Console.WriteLine("El angulo es recto.");
        }
        else if (angulo > 90 && angulo < 180)
        {
            Console.WriteLine("El angulo es obtuso.");
        }
        else
        {
            Console.WriteLine("El angulo es llano.");
        }
    }
}