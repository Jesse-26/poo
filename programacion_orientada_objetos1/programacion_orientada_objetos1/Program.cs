using System;

class Racional
{
    public int numerador;
    public int denominador;

    public Racional()
    {
        numerador = 0;
        denominador = 1; 
    }

    public Racional(int num, int den)
    {
        if (den == 0)
        {
            Console.WriteLine("El denominador no puede ser cero se usara el 1");
            den = 1;
        }
        numerador = num;
        denominador = den;
    }

    public int Numerador
    {
        get { return numerador; }
        set { numerador = value; }
    }

    public int Denominador
    {
        get { return denominador; }
        set
        {
            if (value == 0)
                Console.WriteLine("El denominador no puede ser cero.");
            else
                denominador = value;
        }
    }

    public void Leer()
    {
        Console.Write("Ingrese numerador: ");
        numerador = int.Parse(Console.ReadLine());

        Console.Write("Ingrese denominador: ");
        denominador = int.Parse(Console.ReadLine());

        if (denominador == 0)
        {
            Console.WriteLine("El denominador no puede ser 0, se usará 1.");
            denominador = 1;
        }
    }

    public void Mostrar()
    {
        Console.WriteLine($"{numerador}/{denominador}");
    }

    public Racional Sumar(Racional otro)
    {
        int num = numerador * otro.denominador + otro.numerador * denominador;
        int den = denominador * otro.denominador;
        return new Racional(num, den);
    }

    public Racional Restar(Racional otro)
    {
        int num = numerador * otro.denominador - otro.numerador * denominador;
        int den = denominador * otro.denominador;
        return new Racional(num, den);
    }

    public Racional Multiplicar(Racional otro)
    {
        int num = numerador * otro.numerador;
        int den = denominador * otro.denominador;
        return new Racional(num, den);
    }

    public Racional Dividir(Racional otro)
    {
        int num = numerador * otro.denominador;
        int den = denominador * otro.numerador;
        return new Racional(num, den);
    }
}

class Program
{
    static void Main()
    {
        Racional r1 = new Racional(1, 2);
        Racional r2 = new Racional(3, 4);

        Console.Write("Fracción 1: "); r1.Mostrar();
        Console.Write("Fracción 2: "); r2.Mostrar();

        Racional suma = r1.Sumar(r2);
        Console.Write("Suma: "); suma.Mostrar();

        Racional resta = r1.Restar(r2);
        Console.Write("Resta: "); resta.Mostrar();

        Racional mult = r1.Multiplicar(r2);
        Console.Write("Multiplicación: "); mult.Mostrar();

        Racional div = r1.Dividir(r2);
        Console.Write("División: "); div.Mostrar();
    }
}

