using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("=== SEJA BEM VINDO A CALCULADORA DE IMC ===");

        Console.WriteLine("*** COM ELA VOCÊ VAI SABER SE TÁ SECO IGUAL UMA CANA SECA OU ENTÃO GORDO FEITO UM HIPOPÓTAMO ***");

        Console.Write("Digite o seu peso (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Digite a sua altura (m): ");
        double altura = double.Parse(Console.ReadLine());

        double imc = peso / (altura * altura);

        Console.WriteLine();
        Console.WriteLine($"Seu IMC é: {imc:F2}");

        if (imc < 18.5)
        {
            Console.WriteLine("=== VOCÊ TÁ SECO IGUAL UMA CANA SECA ===");
        }
        else if (imc < 25)
        {
            Console.WriteLine("=== AI SIM EIN!SEU IMC TÁ LEGAL, BOUA ===");
        }
        else if (imc < 30)
        {
            Console.WriteLine("=== III, VOCÊ JÁ TÁ COMEÇANDO A FICAR COM BUCHO ===");
        }
        else if (imc < 35)
        {
            Console.WriteLine("=== VOCÊ JÁ TÁ COM BARRIGA DE CERVEJA ===");
        }
        else if (imc < 40)
        {
            Console.WriteLine("=== VOCÊ JÁ TÁ COM 2 QUEIXOS ===");
        }
        else
        {
            Console.WriteLine("=== VOCÊ ESTÁ GORDO FEITO UM HIPOPÓTAMO ===");
        }
    }
}