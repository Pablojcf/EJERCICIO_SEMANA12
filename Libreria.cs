using System;
using System.Linq;


namespace SEMANA12_EJER_PROPUESTO
{
    internal class Libreria
    {
        //Variable global para registrar los títulos de los libros
        string[] titulos = new string[0];

        //Variable global para registrar los precios de los libros
        double[] precios = new double[0];


        //Metodo para registrar el título y precio de un libro
        public void Registrar()
        {
            //Se declara la variable universal
            string book;

            //Usamos el BUCLE do...while porque comprueba la condición después de ejecutar el bloque.  Garantiza que el bucle se ejecute al menos una vez
            do
            {
                Console.Clear();
                Console.WriteLine("\n*******REGISTRO DE LIBRO Y PRECIO*******");
                Console.Write("\nA. LIBRO: \n");
                Console.Write("\nIngrese el libro a registrar: ");
                book = Console.ReadLine();

                //Usamos el METODO IsNullOrWhiteSpace
                if (String.IsNullOrWhiteSpace(book)) //Revisa si el texto esta vacio(""), es nulo (null) o si solo tiene espacios (" ").
                {
                    Console.WriteLine("\nError. Ud. no ha registrado ningún libro.");
                    Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                    Console.ReadKey();
                }
            } while (string.IsNullOrWhiteSpace(book)); //Después de ejecutar el bloque, se evalúa esta condición. Si es verdadera, se vuelve a ejecutar el bloque. Si es falsa, el ciclo termina

            //PRIMERO se verifica si el libro ingresado ya existe en el array
            bool existe = false;
            for (int i = 0; i < titulos.Length; i++)
            {
                if (titulos[i].Equals(book, StringComparison.OrdinalIgnoreCase))//(titulos[i]) obtiene el título del libro en la posición (i). (Equals(nombreOriginal...) compara ese titulo con el valor de la variable nombre original. (string...) ignora si son mayusculas o minusculas
                {
                    existe = true; //Confirma su existencia en el arreglo
                    break;
                }
            }
            //AHORA evaluamos si existe fuera del bucle
            if (existe)
            {
                Console.WriteLine("\nError. El libro ingresado ya fue registrado");
                Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                Console.ReadKey();
                return;
            }
            else
            {
                //Se debe redimensionar el arreglo para que integre el nuevo libro
                Array.Resize(ref titulos, titulos.Length + 1); //El arreglo se dimensiona para ingresar el nuevo libro
                titulos[titulos.Length - 1] = book.Trim(); // Ingresa el nuevo libro en la posición 0 (spot inicia en 0), asume el valor de book.  

                //Se confirma el ingreso
                Console.WriteLine("\nEl libro se ha registrado correctamente");
                Console.WriteLine("\nPRESIONE CUALQUIER TECLA para continuar con el registro del precio del libro.");
                Console.ReadKey();
            }

            double precio;
            //Usamos el BUCLE do...while porque comprueba la condición después de ejecutar el bloque.  Garantiza que el bucle se ejecute al menos una vez
            do
            {
                Console.Clear();
                Console.WriteLine("\n*******REGISTRO DE LIBRO Y PRECIO*******");
                Console.Write("\nB. PRECIO: \n");
                Console.Write("\nIngrese el precio del libro registrado (1-1000): ");

                if (double.TryParse(Console.ReadLine(), out precio) && precio >= 1 && precio <= 1000)
                {
                    //Redimensionamos el arreglo para agregar el precio ingresado
                    Array.Resize(ref precios, precios.Length + 1); //Se redimensiona el arreglo con el nuevo precio ingresado
                    precios[precios.Length - 1] = precio; //Agrega el precio ingresado a la posicion 0, ya que el arreglo precios[] inicia en cero.
                    // Agrega una nueva posicion para el siguiente precio a ingresar

                    Console.WriteLine("\nPrecio registrado correctamente!");
                    Console.WriteLine("\nPRESIONE CUALQUIER TECLA para ir a resumen de operación.");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.WriteLine("\nError. Precio ingresado fuera de rango!");
                    Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                    Console.ReadKey(); //Permite pausar el programa en el error.
                }
            } while (true); //Repetimos hasta que el precio ingresado sea válido            

            Console.Clear(); //Limpia toda la información impresa en la consola dejando libro el resumen de registro
            Console.Write("\n*******RESUMEN DE REGISTRO*******\n");
            Console.WriteLine($"\nEl libro registrado es: {titulos[titulos.Length - 1]}.\n \nSu precio es: S/{precios[precios.Length - 1]}.");
        }

        //Método para mostrar el título y precio del libro registrado
        public void Mostrar()
        {
            Console.Clear();
            Console.WriteLine("\n*******REGISTROS REALIZADOS HASTA LA FECHA*******\n");

            Console.Write("Título:\t"); //Es el encabezado de la tabla superior horizontal que se formará
            for (int i = 0; i < titulos.Length; i++) //Recorre el arreglo de TITULOS
            {
                //(\t) agrega una tabulación para mejorar la visualización del arreglo
                Console.Write(titulos[i] + "\t"); //Muestra la posición de cada título en el arreglo
            }
            Console.WriteLine();


            Console.Write("Precio:\t"); //Es el encabezado de la tabla inferior horizontal que contendrá información sobre los precios de los títulos superiores
            for (int i = 0; i < precios.Length; i++) //Recorre el arreglo de PRECIOS
            {
                //(\t) agrega una tabulación para mejorar la visualización del arreglo
                Console.Write(precios[i] + "\t");//Muestra la posición inferior de los precios correspondiente a cada titulo agregado
            }
            Console.WriteLine();
            Console.WriteLine("\nPRESIONE CUALQUIER TECLA PARA CONTINUAR.");
            Console.ReadKey();
        }

        //Metodo para modificar el registro (libro, precio) ingresado
        public void Modificar()
        {
            Console.Clear();
            Console.WriteLine("\n*******MODIFICADOR DE REGISTRO*******");
            Console.Write("\nA. MODIFICAR LIBRO REGISTRADO: \n");

            Console.Write("\nIngrese el nombre del libro que desea modificar: ");
            string nombreOriginal = Console.ReadLine().Trim();

            //Buscar el índice 
            int indice = -1; //Se asume que el valor no existe (arreglos inician en 0).

            //El bucle for permite iterar todos los indices del arreglo, permitiendo que analice cada elemento del arreglo
            for (int i = 0; i < titulos.Length; i++) //El bucle recorre cada elemento de "titulos", desde el indice 0 (i asume el valor del indice 0) hasta el ultimo indice. aumenta en uno despues de cada repeticion (++)
            {
                //Se establece la condición de busqueda
                if (titulos[i]!= null && titulos[i].Equals(nombreOriginal, StringComparison.OrdinalIgnoreCase))//(titulos[i]) obtiene el título del libro en el indice (i). (Equals(nombreOriginal...) compara ese titulo con el valor de la variable nombre original. (string...) ignora si son mayusculas o minusculas
                {
                    indice = i; //Guarda el índice donde se encontró la coincidencia
                    break;
                }
            }             
            //Si no se encuentra el libro
            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe en el registro.");
                Console.WriteLine("\nPRESIONE CUALQUIER TECLA para volver al menú.");
                Console.ReadKey(); //Permite hacer una pausa y ver la información proporcionada al final
                return;
            }

            //Modificar el nombre del libro
            string nuevoNombre; 
            do
            {
                Console.Clear();
                Console.WriteLine("\n*******MODIFICAR NOMBRE*******");

                Console.WriteLine($"\nNombre actual: {titulos[indice]}"); //titulos[indice] es el valor del nombreOriginal que encontró en el bloque previo. 
                Console.Write("\nIngrese el nuevo nombre del libro: ");
                nuevoNombre = Console.ReadLine().Trim();

                //Utilizamos el MÉTODO ESTATICO de clase string IsNullOrWhiteSpace
                if (string.IsNullOrWhiteSpace(nuevoNombre)) //Evalua si la variable nuevoNombre está vacía, es nula o solo tiene espacios en blanco, entonces ejecuta el bloque de código que sigue.
                {
                    Console.WriteLine("\nError. El nombre no puede estar vacío.");
                    Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                    Console.ReadKey();
                }
                //titulos: Este es tu arreglo(o lista) de string.
                //(.)El punto: Significa que vas a ejecutar un "método" o una "acción" sobre el objeto que está a la izquierda(sobre titulos).
                //.Any() es un método que automáticamente recorre cada elemento por ti. Es un bucle for oculto. Devolverá true tan pronto como encuentre un elemento que cumpla la regla (igual que tu break;). Si llega al final y ninguno la cumple, devolverá false.
                //t => ... (La Expresión Lambda): Es una forma súper corta de escribir una regla o una mini-función. t: Esta es una variable temporal. Significa: "A medida que recorras el arreglo, llama a cada elemento t". 
                //=>: Esta flecha se lee como "tal que" o "donde". Separa la variable temporal (t) de la condición que debe cumplir.
                
                else if (titulos.Any(t => t.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase)))//Verifica si en la lista titulos existe al menos un título que sea igual a nuevoNombre, ignorando las diferencias entre mayúsculas y minúsculas.
                {

                    Console.WriteLine("\nError. Ya existe un libro con ese nombre.");
                    Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                    Console.ReadKey();

                }
                else
                {
                    titulos[indice] = nuevoNombre.Trim();//El MÉTODO "trim()." elimina todos los espacios en blanco que esten al principio y al final del texto.
                    Console.WriteLine("\nNombre modificado correctamente!");
                    Console.WriteLine("\nPRESIONE CUALQUIER TECLA para modificar el precio.");
                    Console.ReadKey();
                    break;
                }
            } while (true);

            //Modificar el precio del libro
            double nuevoPrecio;
            do
            {
                Console.Clear();
                Console.WriteLine("\n*******MODIFICAR PRECIO*******");
                Console.WriteLine($"\nPrecio actual: S/{precios[indice]}");

                Console.Write("\nIngrese el nuevo precio (1 - 1000): ");

                if (double.TryParse(Console.ReadLine(), out nuevoPrecio) && nuevoPrecio >= 1 && nuevoPrecio <= 1000)
                {
                    precios[indice] = nuevoPrecio; //Se actualiza el valor que se encuentra en la posición indicada por indice dentro del arreglo precios, reemplazándolo por el nuevo valor contenido en la variable nuevoPrecio
                    Console.WriteLine("\nPrecio modificado correctamente!");
                    Console.WriteLine("\nPRESIONE CUALQUIER TECLA para ver el resumen.");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.WriteLine("\nError. Precio fuera de rango o inválido.");
                    Console.WriteLine("\nIntente nuevamente (PRESIONE CUALQUIER TECLA)");
                    Console.ReadKey();
                }
            } while (true);

            // Mostrar resumen
            Console.Clear();
            Console.WriteLine("\n*******RESUMEN DE MODIFICACIÓN*******");

            Console.WriteLine($"\nNuevo nombre del libro: {titulos[indice]}");
            Console.WriteLine($"\nNuevo precio: S/{precios[indice]}");
        }

        //Método para eliminar el libro y precio del libro registrado
        public void Eliminar()
        {

            // Si no hay datos, se sale del método
            if (titulos == null || precios == null || titulos.Length == 0 || precios.Length == 0)
                return;            

            Console.Clear();
            Console.WriteLine("\n*******ELIMINAR LIBRO Y PRECIO DEL REGISTRO*******");
            
            Console.Write("\n(El precio se elimina por defecto)\n");
            Console.Write("\nIngrese el nombre del libro a eliminar: ");

            string nombre = Console.ReadLine().Trim();

            // Si no ingresa información en console, vuelve al menu principal
            if (string.IsNullOrWhiteSpace(nombre))
                return;            

            nombre =nombre.Trim();

            // Buscar índice del libro (ignorando mayúsculas/minúsculas)
            int index = -1;
            for (int i = 0; i < titulos.Length; i++)
            {
                if (titulos[i] != null &&
                    titulos[i].Trim().Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break; //Toma el valor de la primera coincidencia de i
                }
            }
            if (index == -1)
            {
                Console.WriteLine("\nNo se encontró el libro especificado.");
                Console.WriteLine("\nPRESIONE CUALQUIER TECLA para continuar.");
                Console.ReadKey();
                return;
            }
            //Definimos las variables eliminadas
            string libroEliminado = titulos[index];
            double precioEliminado = precios[index];

            //Desplazar los elementos hacia la izquierda de REGISTRO Y PRECIO desde "index" hasta el penúltimo
            for (int j = index; j < titulos.Length - 1; j++)
            {
                titulos[j] = titulos[j + 1];
                precios[j] = precios[j + 1];                
            }
            //Limpiar la última posición que queda vacia
            titulos[titulos.Length - 1] = null;

            Array.Resize(ref titulos, titulos.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.Clear();
            Console.WriteLine("\n*******RESUMEN DE REGISTRO ELIMINADO*******");
            Console.WriteLine("\nSe ha eliminado el siguiente registro:");
            Console.WriteLine($"\nLibro: {libroEliminado}\nPrecio: S/{precioEliminado}");
            Console.WriteLine("\nPRESIONE CUALQUIER TECLA para continuar.");
            Console.ReadKey();       
        }
    }
} 


          

