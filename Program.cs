namespace task1;

class Program
{
    static void Main(string[] args)
    {
        // Expr1. Intercambiar valores
        int a = 5;
        int b = 10;

        // Con variable temporal
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"Expr1 (con temp): a = {a}, b = {b}");

        // // Sin variable temporal (suma/resta)
        // a = 5;
        // b = 10;
        // a = a + b;
        // b = a - b;
        // a = a - b;
        // Console.WriteLine($"Expr1 (sin temp): a = {a}, b = {b}");

        
        // // Expr2. Invertir número de 3 cifras
        // int n = 123;
        // int centenas = n / 100;
        // int decenas = (n / 10) % 10;
        // int unidades = n % 10;
        // int invertido = unidades * 100 + decenas * 10 + centenas;
        // Console.WriteLine($"Expr2: {invertido}");

        
        // // Expr4. Números menores que N divisibles por X o Y
        
        // int N = 100;
        // int X = 3;
        // int Y = 5;
        // int count = (N - 1) / X + (N - 1) / Y - (N - 1) / MCM(X, Y);
        // Console.WriteLine($"Expr4: {count}");
    }
}