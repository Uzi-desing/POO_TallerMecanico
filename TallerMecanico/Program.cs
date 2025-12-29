using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Probando Sistema de Taller ---");

            try
            {
                // PRUEBA 1: Crear un auto válido y mostrar sus datos
                Console.WriteLine("\nCreando auto válido...");
                Auto miAuto = new Auto("ABC123", "Ford", "Eco Sport", "2.0", false, 2012, 200, 5, Transmision.Manual);
                Console.WriteLine(miAuto.ObtenerDatos());

               


                // PRUEBA 2: Probar el motor
                Console.WriteLine("\nEncendiendo motor...");
                miAuto.EncenderMotor();
                Console.WriteLine($"Estado: {miAuto.ComprobarEstado()}");

                // PRUEBA 3: Probar la antigüedad
                Console.WriteLine($"Antigüedad: {miAuto.CalcularAntiguedad()} años.");

                // PRUEBA 4: Forzar un error de validación (el que tenías tú)
                Console.WriteLine("\nIntentando crear auto con puertas inválidas...");
                Auto autoError = new Auto("ERR123", "Test", "Falla", "1.0", false, 2020, 100, -1, Transmision.Manual);
            }
            catch (ArgumentException ex)
            {
                // Aquí caerá cuando las puertas sean -1 o el año sea menor a 1885
                Console.WriteLine($"!!! ERROR DE VALIDACIÓN: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Aquí caerá cualquier otro error (como encender el motor dos veces)
                Console.WriteLine($"!!! ERROR GENERAL: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();


            try
            {
                Console.WriteLine("\n--- Probando Clase Moto ---");

                // 1. Crear una moto válida
                Moto miMoto = new Moto("MOT-789", "Yamaha", "MT-07", "689cc", false, 2022, 210, 689);
                Console.WriteLine(miMoto.ObtenerDatos());

                // 2. Probar el Aumento de Cilindrada (Tuning)
                Console.WriteLine($"\nCilindrada actual: {miMoto.Cilindrada}cc");
                Console.WriteLine("Aumentando 100cc...");
                miMoto.AumentarCilindrada(100);
                Console.WriteLine($"Nueva cilindrada: {miMoto.Cilindrada}cc");

                // 3. Probar el Límite Máximo (Límite era 2500)
                Console.WriteLine("\nIntentando aumentar a 3000cc (Debería rebotar por la ternaria)...");
                miMoto.AumentarCilindrada(2500);
                Console.WriteLine($"Cilindrada tras intento fallido: {miMoto.Cilindrada}cc");

                // 4. Probar error de creación (Cilindrada inválida)
                Console.WriteLine("\nIntentando crear moto con 10cc (Mínimo es 50)...");
                Moto motoChica = new Moto("TINY", "Zanella", "Sol", "50", false, 2010, 50, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"!!! ERROR DE VALIDACIÓN MOTO: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! ERROR GENERAL: {ex.Message}");
            }



        }

    }
    
}
