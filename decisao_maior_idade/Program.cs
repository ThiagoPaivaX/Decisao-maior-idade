using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace decisao_maior_idade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Solicitar a idade do usuário

            Console.WriteLine("Digite a sua idade: ");
            int idade = int.Parse(Console.ReadLine());

            // Solicitar a idade minima para tirar a carteira de motorista
            Console.WriteLine("Qual a idade minima para tirar a carteira de motorista? ");
            int idadeMinima = int.Parse(Console.ReadLine());

            Console.WriteLine("Estou calculando....");
            Thread.Sleep(2000); // Simula um tempo de processamento de 2 segundos

            // Verificar se o usuário é maior de idade e pode tirar a carteira de motorista

            if (idade >= idadeMinima)
            {
                Console.WriteLine("Você é maior de idade.");
                Console.WriteLine("Você pode tirar a carteira de motorista.");

            }
            // Se o usuário for menor de idade, informar quantos anos faltam para ele poder tirar a carteira de motorista
            else
            {
                Console.WriteLine("Você é menor de idade.");
                int anosFaltando = idadeMinima - idade;
                Console.WriteLine($"Faltam {anosFaltando} anos para você poder tirar a carteira de motorista.");

            }








        }
    }
}
