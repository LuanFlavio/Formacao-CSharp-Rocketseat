// See https://aka.ms/new-console-template for more information
using System;

namespace DesafioRocketSeat
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Escolha o exercício para executar:\n1 - Saudação Personalizada\n2 - Nome Completo\n3 - Operações Matemáticas\n4 - Contagem de Caracteres");
			var opcao = Console.ReadLine();
			switch (opcao)
			{
				case "1":
					SaudacaoPersonalizada.Executar();
					break;
				case "2":
					NomeCompleto.Executar();
					break;
				case "3":
					OperacoesMatematicas.Executar();
					break;
				case "4":
					ContagemCaracteres.Executar();
					break;
				default:
					Console.WriteLine("Opção inválida.");
					break;
			}
		}
	}

	class SaudacaoPersonalizada
	{
		public static void Executar()
		{
			Console.Write("Digite seu nome: ");
			var nome = Console.ReadLine();
			Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
		}
	}

	class NomeCompleto
	{
		public static void Executar()
		{
			Console.Write("Digite seu nome: ");
			var nome = Console.ReadLine();
			Console.Write("Digite seu sobrenome: ");
			var sobrenome = Console.ReadLine();
			Console.WriteLine($"{nome} {sobrenome}");
		}
	}

	class OperacoesMatematicas
	{
		public static void Executar()
		{
			Console.Write("Digite o primeiro valor: ");
			if (!double.TryParse(Console.ReadLine(), out double valor1))
			{
				Console.WriteLine("Valor inválido.");
				return;
			}
			Console.Write("Digite o segundo valor: ");
			if (!double.TryParse(Console.ReadLine(), out double valor2))
			{
				Console.WriteLine("Valor inválido.");
				return;
			}
			Console.WriteLine($"Soma: {valor1 + valor2}");
			Console.WriteLine($"Subtração: {valor1 - valor2}");
			Console.WriteLine($"Multiplicação: {valor1 * valor2}");
			if (valor2 == 0)
				Console.WriteLine("Divisão: Não é possível dividir por zero.");
			else
				Console.WriteLine($"Divisão: {valor1 / valor2}");
			Console.WriteLine($"Média: {(valor1 + valor2) / 2}");
		}
	}

	class ContagemCaracteres
	{
		public static void Executar()
		{
			Console.Write("Digite uma ou mais palavras: ");
			var texto = Console.ReadLine();
			int qtd = texto?.Length ?? 0;
			Console.WriteLine($"{qtd} caracteres");
		}
	}
}
