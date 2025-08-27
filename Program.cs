using System;
using System.Globalization;
using TimeApp;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Demo Time ===");
        Console.WriteLine("1) Demostración automática (casos de prueba)");
        Console.WriteLine("2) Ingresar tiempos manualmente");
        Console.Write("Elige una opción (1/2): ");
        var opt = Console.ReadLine();

        if (opt == "1")
        {
            EjecutarDemo();
        }
        else
        {
            EjecutarInteractivo();
        }

        Console.WriteLine("\nFin. Presiona ENTER para salir.");
        Console.ReadLine();
    }

    // --------- Modo DEMO: imprime casos de prueba y muestra excepciones ----------
    static void EjecutarDemo()
    {
        // Cada bloque imprime: hora, ms/seg/min, Add, IsOtherDay
        ImprimirBloque(new Time(), new Time(9, 34));
        ImprimirBloque(new Time(2), new Time(9, 34));
        ImprimirBloque(new Time(9, 34), new Time(21, 34));
        ImprimirBloque(new Time(7, 45, 56), new Time(5, 19, 0, 0));
        ImprimirBloque(new Time(11, 3, 45, 678), new Time(8, 37, 45, 678));

        // Ejemplo de excepción:
        try
        {
            var tInvalida = new Time(45); // dispara la excepción requerida
            Console.WriteLine(tInvalida.ToString()); // no se ejecuta
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine(ex.Message);
        }
    }

    // --------- Modo INTERACTIVO: usuario ingresa datos ----------
    static void EjecutarInteractivo()
    {
        Console.WriteLine("\nVamos a ingresar dos tiempos. Deja vacío para asumir 0.");
        var t1 = LeerTimeDesdeConsola("Tiempo A");
        var t2 = LeerTimeDesdeConsola("Tiempo B");

        Console.WriteLine();
        ImprimirBloque(t1, t2);
    }

    // ------ Utilidades de impresión / entrada (en el principal, NO en la clase) ------
    static void ImprimirBloque(Time t, Time other)
    {
    Console.WriteLine($"Time: {t}");
    Console.WriteLine($"Milliseconds: {t.ToMilliseconds(),10:N0}");
    Console.WriteLine($"Seconds     : {t.ToSeconds(),10:N0}");
    Console.WriteLine($"Minutes     : {t.ToMinutes(),10:N0}");
    Console.WriteLine($"Add         : {t.Add(other)}");
    Console.WriteLine($"Is Other day: {t.IsOtherDay(other)}");
    Console.WriteLine();
    }

    static Time LeerTimeDesdeConsola(string etiqueta)
    {
        while (true)
        {
            try
            {
                Console.WriteLine($"\n{etiqueta}:");
                int h = LeerEnteroOpcional("Horas (0-23)        ", 0);
                int m = LeerEnteroOpcional("Minutos (0-59)      ", 0);
                int s = LeerEnteroOpcional("Segundos (0-59)     ", 0);
                int ms = LeerEnteroOpcional("Milisegundos (0-999)", 0);

                // Si algún campo lo quieres "no especificado", déjalo vacío y toma 0.
                return new Time(h, m, s, ms); // valida y podría lanzar excepción
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Intentemos de nuevo…");
            }
        }
    }

    static int LeerEnteroOpcional(string prompt, int defecto)
    {
        Console.Write($"{prompt} [vacío = {defecto}]: ");
        var txt = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(txt)) return defecto;

        if (int.TryParse(txt, NumberStyles.Integer, CultureInfo.InvariantCulture, out int val))
            return val;

        Console.WriteLine("No es un número válido. Se tomará el valor por defecto.");
        return defecto;
    }
}
