using System;

namespace SEMANA12_EJER_PROPUESTO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string keep = null;
            Libreria l = new Libreria();//

            do //Genera un bucle que permite repetir el proceso hasta que el usuario decida salir
            {
                Console.Clear(); //Permite limpiar la consola después de haber realizado una operación
                Console.WriteLine("\nBIENVENIDOS AL SISTEMA DE GESTION DE LIBROS Y PRECIOS\n");
                Console.WriteLine("*****************MENU DE OPCIONES*****************");
                Console.WriteLine("*    1. REGISTRAR                                *");
                Console.WriteLine("*    2. MOSTRAR                                  *");
                Console.WriteLine("*    3. MODIFICAR                                *");
                Console.WriteLine("*    4. ELIMINAR                                 *");
                Console.WriteLine("*    0. SALIR                                    *");
                Console.WriteLine("**************************************************\n");

                int num; // Variable que almacena la opción seleccionada por el usuario

                while (true) //Este bucle (while) permite iterar (repetir) hasta que el usuario ingrese una opción válida
                {                    
                    Console.Write("\nElija una opción del menú: "); 

                    if (int.TryParse(Console.ReadLine(), out num) && num >= 0 && num <= 4) //Valida que la opción seleccionada esté dentro del rango permitido
                    {
                        break; // Si la opción es válida, se sale del bucle
                    }
                    else
                    {
                        Console.WriteLine("\nOpción inválida. Por favor, ingrese un número entre 0 y 4.");
                    }
                }                
                switch (num) // Permite ejecutar diferentes bloques de código según la opción seleccionada por el usuario
                {                    
                    case 1: l.Registrar();
                        break;
                    case 2: l.Mostrar();
                        break;
                    case 3: l.Modificar();
                        break;
                    case 4: l.Eliminar();
                        break;
                    case 0: keep = "N"; // Si el usuario selecciona '0', se asigna 'N' a la variable 'keep' para salir del bucle principal
                        break; 

                }
                if (num != 0) // Si la opción seleccionada no es '0', se pregunta al usuario si desea realizar otra operación
                {
                    while (true) //Este bucle (while) funciona para iterar (repetir) si el usuario desea continuar realizando cualquier operación dentro del menú.
                    {                        
                        Console.Write("\n¿Desea realizar otra operación?\nElija (S/N): ");
                        keep = Console.ReadLine().ToUpper();
                        if (keep == "S" || keep == "N") //Valida que la opción seleccionada se limite a 'S' o 'N'
                        {
                            break; // Si la opción es válida, se sale del bucle
                        }
                        else
                        {
                            Console.WriteLine("Opción inválida. Por favor, ingrese 'S' o 'N'.");
                        }
                    }
                }           
            } while(keep =="S");
            Console.WriteLine("\n¡Gracias por utilizar el Sistema de Información de Libros!");
            Console.ReadKey(); 
        }   
    }
}
