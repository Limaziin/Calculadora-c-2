using System;

class Calculadora
{
    static void Main()
    {
        Console.WriteLine("=== Calculadora em C# ===");

        Console.Write("Digite o primeiro número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Escolha a operação (+, -, *, /): ");
        string operacao = Console.ReadLine();

        double resultado = 0;
        bool operacaoValida = true;

        switch (operacao)
        {
            case "+":
                resultado = num1 + num2;
                break;
            case "-":
                resultado = num1 - num2;
                break;
            case "*":
                resultado = num1 * num2;
                break;
            case "/":
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Erro: divisão por zero não é permitida.");
                    operacaoValida = false;
                }
                break;
            default:
                Console.WriteLine("Operação inválida.");
                operacaoValida = false;
                break;
        }

        if (operacaoValida)
        {
            Console.WriteLine($"Resultado: {resultado}");
        }
    }
}