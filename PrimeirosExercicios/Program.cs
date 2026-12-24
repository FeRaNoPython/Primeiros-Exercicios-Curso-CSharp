using PrimeirosExercicios;
using System.Globalization;

Console.Write("Qual exercício executar?\n" +
    "Digite o número do exercício\n" +
    "Duas pessoas - nomes e idades - pessoa mais velha (1)\n" +
    "Dois funcionários - nomes e salários - salário médio (2)\n" +
    ">");//resposta do usuário

int.TryParse(Console.ReadLine(), out int exercicio);
if (exercicio == 1)
{
    Console.WriteLine("Exercício Pessoas ------------------------------------------------------");

    Pessoa p1, p2;

    p1 = new Pessoa();
    p2 = new Pessoa();

    Console.WriteLine("Dados da primeira pessoa:");
    Console.Write("Nome: "); p1.nome = Console.ReadLine();
    Console.Write("Idade: "); int.TryParse(Console.ReadLine(), out p1.idade);

    Console.WriteLine("Dados da segunda pessoa:");
    Console.Write("Nome: "); p2.nome = Console.ReadLine();
    Console.Write("Idade: "); int.TryParse(Console.ReadLine(), out p2.idade);

    if (p1.idade > p2.idade)
    {
        Console.WriteLine($"Pessoa mais velha: {p1.nome}");
    }
    else if (p2.idade > p1.idade)
    {
        Console.WriteLine($"Pessoa mais velha: {p2.nome}");
    }
    else
    {
        Console.WriteLine("Ambas as pessoas têm a mesma idade");
    }

}
else if (exercicio == 2)
{

Console.WriteLine("Exercício Funcionários ------------------------------------------------------");

Funcionario f1, f2;

f1 = new Funcionario();
f2 = new Funcionario();

Console.WriteLine("Dados do primeiro funcionário:");
Console.Write("Nome: "); f1.nome = Console.ReadLine();
Console.Write("Salário: "); decimal.TryParse(Console.ReadLine(), out f1.salario);

Console.WriteLine("Dados do segundo funcionário:");
Console.Write("Nome: "); f2.nome = Console.ReadLine();
Console.Write("Salário: "); decimal.TryParse(Console.ReadLine(), out f2.salario);

decimal salarioMedio = (f1.salario + f2.salario) / 2;

Console.WriteLine("Salário médio: " + salarioMedio.ToString("F2", CultureInfo.InvariantCulture));
}
else
{
    Console.WriteLine("Esse exercício não existe");
}
