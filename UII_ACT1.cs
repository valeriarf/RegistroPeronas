
class Program
{
    static void Main()
    {
        int cantidad = 0;
        bool valido = false;

        while (!valido)
        {
            Console.Write("¿Cuántas personas desea ingresar? ");
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
            {
                valido = true;
            }
            else
            {
                Console.WriteLine("Dato inválido. Debe ser un número mayor o igual a 1.");
            }
        }

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("\nPersona " + (i + 1));

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            nombres.Add(nombre);

            int edad = 0;
            bool edadValida = false;

            while (!edadValida)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine() ?? "";

                if (int.TryParse(entradaEdad, out edad))
                {
                    edadValida = true;
                }
                else
                {
                    Console.WriteLine("Edad inválida. Ingrese solo números.");
                }
            }

            edades.Add(edad);
        }

        if (cantidad == 1)
        {
            Console.WriteLine("\nResultado:");
            Console.WriteLine(nombres[0] + " tiene " + edades[0] + " años.");

            if (edades[0] >= 18)
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");
        }
        else
        {
            Console.WriteLine("\nLista general:");
            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine(nombres[i] + " - " + edades[i] + " años");
            }

            List<string> mayores = new List<string>();
            List<string> menores = new List<string>();

            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] >= 18)
                {
                    mayores.Add(nombres[i] + " - " + edades[i] + " años");
                }
                else
                {
                    menores.Add(nombres[i] + " - " + edades[i] + " años");
                }
            }

            if (mayores.Count > 0)
            {
                Console.WriteLine("\nMayores de edad:");
                foreach (string persona in mayores)
                {
                    Console.WriteLine(persona);
                }
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\nMenores de edad:");
                foreach (string persona in menores)
                {
                    Console.WriteLine(persona);
                }
            }
        }
    }
}
