using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Uso de FUNCIÓN 1: Para obtener la cantidad de personas
        int cantidad = LeerEntero("¿Cuántas personas desea ingresar? ");

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona {i + 1}");
            Console.Write("Nombre: ");
            nombres.Add(Console.ReadLine() ?? "Sin nombre");

            // Reutilización de FUNCIÓN 1: Para validar la edad
            int edad = LeerEntero("Edad: ");
            edades.Add(edad);
        }

        // Uso de PROCEDIMIENTO: Para mostrar el reporte final
        MostrarReporte(nombres, edades);
    }

    // --- AQUÍ ESTÁN LAS ESTRUCTURAS QUE PIDE TU PRÁCTICA ---

    // 1. FUNCIÓN (Tiene tipo de retorno int)
    // Sirve para validar que el usuario ingrese números y no letras
    static int LeerEntero(string mensaje)
    {
        int numero;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out numero) && numero >= 0)
            {
                return numero; // Retorno del valor (Tipo de retorno: int)
            }
            Console.WriteLine("Dato inválido. Ingrese solo números positivos.");
        }
    }

    // 2. FUNCIÓN (Tiene tipo de retorno bool)
    // Determina si una persona es mayor de edad
    static bool EsMayorDeEdad(int edad)
    {
        return edad >= 18; // Retorna true o false (Tipo de retorno: bool)
    }

    // 3. PROCEDIMIENTO (Uso de Void - Sin retorno)
    // Este método solo imprime los resultados, no devuelve datos
    static void MostrarReporte(List<string> nombres, List<int> edades)
    {
        Console.WriteLine("\n--- LISTA GENERAL ---");
        List<string> mayores = new List<string>();
        List<string> menores = new List<string>();

        for (int i = 0; i < nombres.Count; i++)
        {
            string info = $"{nombres[i]} - {edades[i]} años";
            Console.WriteLine(info);

            // Llamada a la función EsMayorDeEdad
            if (EsMayorDeEdad(edades[i]))
                mayores.Add(info);
            else
                menores.Add(info);
        }

        ImprimirSeccion("Mayores de edad", mayores);
        ImprimirSeccion("Menores de edad", menores);
    }

    // Procedimiento auxiliar para organizar la salida
    static void ImprimirSeccion(string titulo, List<string> lista)
    {
        if (lista.Count > 0)
        {
            Console.WriteLine($"\n{titulo}:");
            foreach (var item in lista) Console.WriteLine(item);
        }
    }
}