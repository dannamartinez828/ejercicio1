using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace BadCalcVeryBad
{
    // ==========================
    // CLASE REGISTRO
    // ==========================
    // Antes: había una clase U con ArrayList G público, string last, counter público, misc.
    // Problemas: todo era público (cualquiera podía cambiarlo), ArrayList no tenía tipo seguro, misc no se usaba.
    // Ahora: clase Registro controla el historial de manera segura.
    public class Registro
    {
        // Constructor protegido: evita que alguien cree instancias de Registro.
        // Antes: no había control de instancias.
        protected Registro() { }

        // Lista interna privada para guardar historial
        // Antes: era un ArrayList público
        private static readonly List<string> historialInterno = new List<string>();

        // Contador de operaciones
        // Antes: era un int público llamado counter
        private static int contador = 0;

        // Propiedad pública de solo lectura para ver historial
        // Antes: cualquiera podía modificar directamente G
        public static IReadOnlyList<string> Historial => historialInterno;

        // Método para agregar datos al historial
        // Antes: se hacía con G.Add(line)
        public static void Agregar(string dato) => historialInterno.Add(dato);

        // Método para incrementar el contador
        public static void IncrementarContador() => contador++;

        // Método para obtener el contador
        public static int ObtenerContador() => contador;
    }

    // ==========================
    // CLASE CALCULADORA
    // ==========================
    // Antes: ShoddyCalc con DoIt que convertía strings a double, operaciones raras (*1, +0-0), división insegura
    // Problemas: impreciso, difícil de leer, manejo de errores confuso, lógica extraña
    public static class Calculadora
    {
        // Método principal para ejecutar operaciones
        public static double Ejecutar(string a, string b, string operacion)
        {
            // Convertimos los strings a double de forma segura
            double op1 = double.Parse(a, CultureInfo.InvariantCulture);
            double op2 = double.Parse(b, CultureInfo.InvariantCulture);

            // Antes: if's largos y redundantes; ahora usamos switch moderno
            return operacion switch
            {
                "+" => op1 + op2,
                "-" => op1 - op2,
                "*" => op1 * op2,
                "/" => Dividir(op1, op2),    // Método seguro para división
                "^" => Math.Pow(op1, op2),   // Antes: loop manual
                "%" => op1 % op2,
                "sqrt" => Math.Sqrt(op1),    // Antes: TrySqrt con loop manual
                _ => 0                       // Operación desconocida retorna 0
            };
        }

        // Método privado para dividir de manera segura
        private static double Dividir(double a, double b)
        {
            const double EPSILON = 1E-12; // Pequeño número para evitar división exacta por cero
            if (Math.Abs(b) < EPSILON)
                throw new DivideByZeroException("No se puede dividir entre cero"); // Antes: sumaba 0.0000001
            return a / b;
        }
    }

    // ==========================
    // CLASE APLICACION (INTERFAZ CON EL USUARIO)
    // ==========================
    // Antes: todo estaba en Main con goto start/finish, mezclado con historial y cálculo
    // Problemas: difícil de leer, código duplicado, uso de Random y Thread.Sleep innecesario
    public static class Aplicacion
    {
        // Traduce la opción del usuario (número) a símbolo matemático
        private static string TraducirOpcion(string opcion) => opcion switch
        {
            "1" => "+",
            "2" => "-",
            "3" => "*",
            "4" => "/",
            "5" => "^",
            "6" => "%",
            "7" => "sqrt",
            "9" => "hist", // Antes: "9" mostraba U.G directamente
            _ => ""
        };

        // Procesa la opción elegida por el usuario
        private static void Procesar(string input)
        {
            string oper = TraducirOpcion(input);

            // Mostrar historial
            if (oper == "hist")
            {
                foreach (var linea in Registro.Historial)
                    Console.WriteLine(linea);
                return;
            }

            string a, b;

            // Pedir primer número
            Console.Write("a: ");
            a = Console.ReadLine();

            // Pedir segundo número solo si no es raíz
            if (oper != "sqrt")
            {
                Console.Write("b: ");
                b = Console.ReadLine();
            }
            else
            {
                b = "0"; // sqrt no usa b
            }

            try
            {
                // Ejecutar cálculo usando clase Calculadora
                double resultado = Calculadora.Ejecutar(a, b, oper);

                // Registrar operación en historial
                string registro = $"{a}|{b}|{oper}|{resultado.ToString("0.########", CultureInfo.InvariantCulture)}";

                Registro.Agregar(registro);                       // Antes: U.G.Add(line)
                File.AppendAllText("historial_guardado.txt", registro + Environment.NewLine); // Antes: history.txt

                Console.WriteLine("Resultado => " + resultado);

                Registro.IncrementarContador(); // Antes: U.counter++
            }
            catch (Exception e)
            {
                // Mostrar errores claramente
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // Método Main
        public static void Main()
        {
            string opcion;

            // Bucle principal usando do/while (antes goto)
            do
            {
                Console.WriteLine("\nCALCULADORA REFACTORIZADA");
                Console.WriteLine("1) Suma  2) Resta  3) Multiplicación  4) División");
                Console.WriteLine("5) Potencia  6) Módulo  7) Raíz  9) Historial");
                Console.WriteLine("0) Salir");
                Console.Write("Elija opción: ");
                opcion = Console.ReadLine();

                if (opcion != "0")
                {
                    Procesar(opcion); // Llama al método que maneja la opción
                }

            } while (opcion != "0"); // Salir si el usuario elige 0
        }
    }
}
