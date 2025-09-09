using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_soma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declarar as variaveis
            float n1, n2, total;
            string nome;
            
            Console.WriteLine("Projeto soma"); //mostra o escreva

            Console.WriteLine("Digite o seu nome: ");
            nome = Console.ReadLine(); //digitar um texto
            Console.WriteLine("Digite o primeiro Valor: ");
            n1 = float.Parse(Console.ReadLine()); //Parse == converte para alguam variavel sem ser string
            Console.WriteLine("Digite o segundo Valor: ");
            n2 = float.Parse(Console.ReadLine()); 

            //Processamento

            total = n1 + n2;

            //Saida do programa
             
            Console.WriteLine("Olá " + nome + ", Seu resultado : " + total); // texto = ""; sem "" = atribulto
            Console.WriteLine("Pressione a tecla ENTER para continuar");
            Console.ReadKey(); //receba uma tecla para execultar
        }
    }
}
