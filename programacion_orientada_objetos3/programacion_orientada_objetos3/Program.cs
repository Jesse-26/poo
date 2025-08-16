using System;

namespace ProgramacionOrientadaObjetos3
{
    public class Motor
    {
        public void Arrancar()
        {
            Console.WriteLine(" El motor ha arrancado.");
        }

        public void Apagar()
        {
            Console.WriteLine(" El motor se ha apagado.");
        }
    }

    public class Rueda
    {
        public void Inflar()
        {
            Console.WriteLine(" La rueda está inflada.");
        }

        public void Desinflar()
        {
            Console.WriteLine(" La rueda está desinflada.");
        }
    }

    public class Ventana
    {
        public void Abrir()
        {
            Console.WriteLine(" La ventana está abierta.");
        }

        public void Cerrar()
        {
            Console.WriteLine(" La ventana está cerrada.");
        }
    }

    public class Puerta
    {
        private Ventana ventana = new Ventana();

        public void AbrirPuerta()
        {
            Console.WriteLine(" La puerta está abierta.");
        }

        public void CerrarPuerta()
        {
            Console.WriteLine(" La puerta está cerrada.");
        }

        public void AbrirVentana()
        {
            ventana.Abrir();
        }

        public void CerrarVentana()
        {
            ventana.Cerrar();
        }
    }

    public class Coche
    {
        private Motor motor = new Motor();
        private Rueda[] ruedas = new Rueda[4];
        private Puerta[] puertas = new Puerta[2];

        public Coche()
        {
            for (int i = 0; i < ruedas.Length; i++)
                ruedas[i] = new Rueda();

            for (int i = 0; i < puertas.Length; i++)
                puertas[i] = new Puerta();
        }

        public void ArrancarCoche()
        {
            motor.Arrancar();
        }

        public void ApagarCoche()
        {
            motor.Apagar();
        }

        public void InflarTodasLasRuedas()
        {
            for (int i = 0; i < ruedas.Length; i++)
            {
                Console.Write($"Rueda {i + 1}: ");
                ruedas[i].Inflar();
            }
        }

        public void AbrirTodasLasPuertas()
        {
            for (int i = 0; i < puertas.Length; i++)
            {
                Console.Write($"Puerta {i + 1}: ");
                puertas[i].AbrirPuerta();
            }
        }

        public void CerrarTodasLasPuertas()
        {
            for (int i = 0; i < puertas.Length; i++)
            {
                Console.Write($"Puerta {i + 1}: ");
                puertas[i].CerrarPuerta();
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Coche miCoche = new Coche();

            miCoche.ArrancarCoche();
            miCoche.InflarTodasLasRuedas();
            miCoche.AbrirTodasLasPuertas();
            miCoche.CerrarTodasLasPuertas();
            miCoche.ApagarCoche();

            Console.WriteLine(" Programa finalizado.");
            Console.ReadLine();
        }
    }
}
