using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consoles
{
    internal class Program
    {
        enum Opcao { Calculadora = 1, Conversor, Massa, Jogo, Equacao, Fraccao, Sair }

        static void ClearScreen()
        {
            Console.Clear();
        }

        static void Calculadora()
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("1 - Soma\n2 - Subtração\n3 - Multiplicação\n4 - Divisão\n5 - Voltar ao menu principal");
            Console.WriteLine("=======================================");
            Console.Write("Escolha uma das opções acima: ");

            string index = Console.ReadLine();

            switch (index)
            {
                case "1":
                    ClearScreen();
                    Console.Write("Digite o primeiro número: ");
                    float num1 = float.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    float num2 = float.Parse(Console.ReadLine());
                    float sum = num1 + num2;
                    Console.WriteLine($"O resultado da soma é: {sum}");
                    NewMenu();
                    break;
                case "2":
                    ClearScreen();
                    Console.Write("Digite o primeiro número: ");
                    float num1_ = float.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    float num2_ = float.Parse(Console.ReadLine());
                    float sub = num1_ - num2_;
                    Console.WriteLine($"O resultado da subtração é: {sub}");
                    NewMenu();
                    break;
                case "3":
                    ClearScreen();
                    Console.Write("Digite o primeiro número: ");
                    float num1__ = float.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    float num2__ = float.Parse(Console.ReadLine());
                    float mult = num1__ * num2__;
                    Console.WriteLine($"O resultado da multiplicação é: {mult}");
                    NewMenu();
                    break;
                case "4":
                    ClearScreen();
                    Console.Write("Digite o primeiro número: ");
                    float num1___ = float.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    float num2___ = float.Parse(Console.ReadLine());
                    float div = num1___ / num2___;
                    Console.WriteLine($"O resultado da divisão é: {div}");
                    NewMenu();
                    break;
                case "5":
                    ClearScreen();
                    ProgramaPrincipal();
                    break;
                default:
                    ClearScreen();
                    Console.WriteLine("Não encontramos a opção selecionada");
                    NewMenu();
                    break;
            }

        }

        static void NewMenu()
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("1 - Voltar ao Menu Principal\n2 - Sair");
            Console.WriteLine("=======================================");
            Console.Write("Escolha uma das opções acima: ");


            int valorDigitado = int.Parse(Console.ReadLine());

            if(valorDigitado == 1)
            {
                ClearScreen();
                ProgramaPrincipal();
            }
            else
            {
                Environment.Exit(0);
            }
        }

        static void ProgramaPrincipal()
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("=======================================");
            Console.WriteLine("============ Eliúdy Tomás =============");
            Console.WriteLine("=======================================");
            Console.WriteLine("=======================================");
            Console.WriteLine(" 1 - Calculadora\n 2 - Conversor de Moeda\n 3 - IMC \n 4 - Jogo\n 5 - Equação do Segundo Grau\n 6 - Fracção\n 7 - Sair");
            Console.WriteLine("=======================================");
            Console.Write("Escolha uma das opções acima: ");


            string index = Console.ReadLine();

            switch (index)
            {
                case "1":
                    ClearScreen();
                    Calculadora();
                    break;
                case "2":
                    ClearScreen();
                    break;
                case "3":
                    ClearScreen();
                    break;
                case "4":
                    break;
                case "5":
                    break;
                case "6":
                    break;
                case "7":
                    Environment.Exit(0);
                    break;
                default:
                    ClearScreen();
                    Console.WriteLine("Não encontramos a opção selecionada");
                    NewMenu();
                    break;
            }
        }

        static void Main(string[] args)
        {
            ProgramaPrincipal();   
        }
    }
}