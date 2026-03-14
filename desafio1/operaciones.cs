namespace desafio1;

public class operaciones
{
    class Operaciones
    {
        public static int Sumar(int a, int b)
        {
            return a + b;
        }
        public static int Restar(int a, int b)
        {
            return a - b;
        }
        public static int Multiplicar(int a, int b)
        {
            return a * b;
        }
        public static int Dividir(int a, int b)
        {
            return a / b;
        }
        static void Main(string[] args)
        {
            int num1, num2;

            Console.Write("Ingrese el primer número: ");
            num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Suma: " + Sumar(num1, num2));
            Console.WriteLine("resta: " + Restar(num1, num2));
            Console.WriteLine("mltiplicacio: " + Multiplicar(num1, num2));
            Console.WriteLine("división: " + Dividir(num1, num2));
        }
    }

}