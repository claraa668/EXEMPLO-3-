using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Aula_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o seu nome" +
            string nome = Console.ReadLine()
 
            Console.WriteLine("Digite a sua idade")
 
            int idade = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("O seu nome é :" +nome)
            Console.WriteLine("A sua idade é: " + idade);
    }
}
