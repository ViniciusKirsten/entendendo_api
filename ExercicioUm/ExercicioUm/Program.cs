using System;
using ExercicioUm.Models;
using ExercicioUm.Services;

class Program
{
    static void Main(string[] args)
    {
        var service = new SaudacaoServices();

        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();

        Pessoa pessoa = new Pessoa { Nome = nome };

        var resultado = service.CriarSaudacao(pessoa);

        Console.WriteLine(resultado);
    }
}