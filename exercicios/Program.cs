using System;
namespace exercicios
{
    public class Program
    {
        public static void Main()
        {
            exercicio3();
            Exercicio2();

            int origem;
            string escreve = "Olá, sua origem é :";


            Console.WriteLine("Digite um número para saber qual continete você sé encaixa:");

                origem = int.Parse(Console.ReadLine());

            if (origem == 1)
            {
                Console.WriteLine($"{escreve}Sual");

            }
            else if (origem == 2)
            {
                Console.WriteLine($"{escreve}Norte");

            }

            else if (origem == 3)
            {
                Console.WriteLine($"{escreve}Leste");
            }

            else if (origem == 4)
            {
                Console.WriteLine($"{escreve}Oeste");
            }

            else if (origem == 5 || origem == 6)
            {
                Console.WriteLine($"{escreve}Nordeste");
            }

            else if (origem == 7 || origem == 8 || origem == 9)
            {
                Console.WriteLine($"{escreve}Sudeste");
            }
            else
            {
                Console.WriteLine("Este código de origem não existe, por favor dígite código novamente!");
            }
        
      }
      public static void Exercicio2()
        {
            //string name = Console.WriteLine("Sua categoria é :");
            int idade;

            Console.WriteLine("Digite sua idade nadador:");
            idade = int.Parse(Console.ReadLine());

            if (idade <= 4)
            {
                Console.WriteLine("Esse numero não pode ser digitado, Por favo dígite novamente");
            }
            else if (idade == 5 || idade <= 7)
            {
                Console.WriteLine("Categoria Infati A");

            }
            else if (idade == 8 || idade <= 10)
            {
                
                Console.WriteLine("Categoria Infatil B");

            }
            else if (idade == 11 || idade <= 13)
            {
                Console.WriteLine("Categoria Juvenil A");
            }
            else if (idade == 14 || idade <= 17)
            {
                Console.WriteLine("Categoria Juvenil B");
                
            }
            else if (idade >= 18 && idade <= 100)
            {
                Console.WriteLine("Categoria Sênior");
               

            }else
            {
                Console.WriteLine("Essa idade não corresponde a nenhuma categoria, por favor dígite novamente");
            }

        }

        public static void exercicio3()
        {
            int valor;
            int segundoValor;
            
            Console.WriteLine("Digite um numero ");
            valor = int.Parse(Console.ReadLine());


            switch (valor) 
            {
                case 1: case 2: case 3: case 4:

                    Console.WriteLine("Dígite outro Número!");
                    //segundoValor = int.Parse(Console.ReadLine());  
                    break;

                case 5: case 6: case 7:

                    Console.WriteLine("Modelidade Infantil A");
                     
                    break;

                case 8: case 9: case 10:

                    Console.WriteLine("Modalidade Infantil B");
                    break;

                case 11: case 12: case 13: 
                    Console.WriteLine("Modalidade Juvenil A");
                    break;

                case 14: case 15: case 16: case 17:

                    Console.WriteLine("Modalidade Juvenil B");
                    break;
                case int t when (t > 18 && t <= 50): 

                    Console.WriteLine("Modalidade Sênio");
                    break;

                default: Console.WriteLine("Nenhum intem incontrado");
                    break;
            }



        }
   }

}


