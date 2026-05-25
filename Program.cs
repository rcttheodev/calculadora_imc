using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("=== SEJA BEM VINDO A CALCULADORA DE IMC ===");
        Console.WriteLine("*** COM ELA VOCÊ VAI SABER SE TÁ SECO IGUAL UMA CANA SECA OU ENTÃO GORDO FEITO UM HIPOPÓTAMO ***\n");

        double peso;
        Console.Write("Digite o seu peso em kg (ex: 70.5): ");
        while (!double.TryParse(Console.ReadLine(), out peso) || peso < 2 || peso > 500)
        {
            Console.WriteLine("Peso inválido! Digite um valor entre 2kg e 500kg.");
            Console.Write("Digite o seu peso em kg (ex: 70.5): ");
        }

        double altura;
        Console.Write("\nDigite a sua altura em metros (ex: 1.75): ");
        while (!double.TryParse(Console.ReadLine(), out altura) || altura < 0.5 || altura > 2.5)
        {
            Console.WriteLine("Altura inválida! Digite um valor entre 0.5m e 2.5m.");
            Console.Write("Digite a sua altura em metros (ex: 1.75): ");
        }

        double imc = peso / (altura * altura);

        Console.WriteLine();
        Console.WriteLine($"\nSeu IMC é: {imc:F2}");

        var mensagem = imc switch
        {
            < 18.5 => "=== VOCÊ TÁ SECO IGUAL UMA CANA SECA ===",
            < 25 => "=== AI SIM EIN! SEU IMC TÁ LEGAL, BOA ===",
            < 30 => "=== III, VOCÊ JÁ TÁ COMEÇANDO A FICAR COM BUCHO ===",
            < 35 => "=== VOCÊ JÁ TÁ COM BARRIGA DE CERVEJA ===",
            < 40 => "=== VOCÊ JÁ TÁ COM 2 QUEIXOS ===",
            _ => "=== VOCÊ ESTÁ GORDO FEITO UM HIPOPÓTAMO ==="
        };

        Console.WriteLine(mensagem);
    }
}