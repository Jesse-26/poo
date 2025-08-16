    using System;

    namespace programacion_orientada_objetos2
    {
        public class Cuenta
        {
            private readonly long numeroCuenta;
            private long dniCliente;
            private double saldoActual;
            private double interesAnual;

            public Cuenta()
            {
                numeroCuenta = GenerarNumeroCuenta();
                dniCliente = 0;
                saldoActual = 0.0;
                interesAnual = 0.0;
            }

            public Cuenta(long dniCliente, double saldoInicial, double interesAnual)
            {
                numeroCuenta = GenerarNumeroCuenta();
                this.dniCliente = dniCliente;
                this.saldoActual = saldoInicial;
                this.interesAnual = interesAnual;
            }

            private long GenerarNumeroCuenta()
            {
                Random rnd = new Random();
                int parteAlta = rnd.Next(100000, 999999);
                int parteBaja = rnd.Next(1000, 9999);
                return long.Parse($"{parteAlta}{parteBaja}");
            }

            public long NumeroCuenta => numeroCuenta;

            public long DniCliente
            {
                get => dniCliente;
                set => dniCliente = value;
            }

            public double SaldoActual
            {
                get => saldoActual;
                private set => saldoActual = value;
            }

            public double InteresAnual
            {
                get => interesAnual;
                set => interesAnual = value >= 0 ? value : 0;
            }

            public void ActualizarSaldo()
            {
                double interesDiario = interesAnual / 365 / 100;
                saldoActual += saldoActual * interesDiario;
            }

            public void Ingresar(double cantidad)
            {
                if (cantidad > 0)
                    saldoActual += cantidad;
                else
                    Console.WriteLine("❌ La cantidad a ingresar debe ser positiva.");
            }

            public void Retirar(double cantidad)
            {
                if (cantidad > 0)
                {
                    if (saldoActual >= cantidad)
                        saldoActual -= cantidad;
                    else
                        Console.WriteLine("❌ Saldo insuficiente.");
                }
                else
                {
                    Console.WriteLine("❌ La cantidad a retirar debe ser positiva.");
                }
            }

            public void MostrarDatos()
            {
                Console.WriteLine("\n=== Datos de la cuenta bancaria ===");
                Console.WriteLine($"Número de cuenta : {numeroCuenta}");
                Console.WriteLine($"DNI del cliente  : {dniCliente}");
                Console.WriteLine($"Saldo actual     : {saldoActual:C2}");
                Console.WriteLine($"Interés anual    : {interesAnual}%");
                Console.WriteLine("====================================");
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Cuenta cuenta1 = new Cuenta(12345678, 1000, 5);

                cuenta1.MostrarDatos();

                cuenta1.Ingresar(500);

                cuenta1.Retirar(300);

                cuenta1.ActualizarSaldo();

                cuenta1.MostrarDatos();

                Console.ReadLine();
            }
        }
    }
