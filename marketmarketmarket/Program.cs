
using System;

namespace marketmarketmarket

{
    class Program
    {
        public static void Main()

        {
            string[] produtos = { "Arroz", "Feijao", "Macarrão", "Refrigerante", "Cartela de ovos" };
            int[] estoque = { 10, 4, 2, 1, 6 };
            double[] valores = { 18.90, 10.35, 5.60, 7.99, 13.47 };
            double carrinho = 0;


            Console.WriteLine("Bem vindo ao mercadinho Dona Pomba");
            Console.WriteLine("Gostaria de consultar nosso estoque? Digite S ou 0 para sair.");

            string r = Console.ReadLine();

            if (r == "s" || r == "S")
            {
                Console.WriteLine("\nOba! Seguem nossos produtos:\n");


                Console.WriteLine($"{"Cód.",-4}  {"Produto",-23}  {"Preco",6}  {"Qtd. Disponível",24}");
                Console.WriteLine(new string('~', 70));


                for (int i = 0; i < produtos.Length; i++)

                {
                    Console.WriteLine($"{i + 1,3} | \t{produtos[i],-22}\t| R$ {valores[i],-8:F2}\t| {estoque[i],-5}");
                }

                bool comprando = true;

                while (comprando)
                {
                    Console.WriteLine("\nDigite o código do que você precisa:");

                    int compra = int.Parse(Console.ReadLine());

                    if (compra == 0)
                    {
                        comprando = false;
                    }

                    else if
                        (compra >= 1 && compra <= produtos.Length)
                    {
                        int indice = compra - 1;

                        Console.WriteLine($"Informe a quantidade de {produtos[indice]}");
                        int qntd = int.Parse(Console.ReadLine());

                        if
                        (estoque[indice] >= qntd)
                        {
                            estoque[indice] -= qntd;
                            double total1 = qntd * valores[indice];
                            carrinho += total1;

                            Console.WriteLine($"{qntd} x {produtos[indice]} adicionado(s) ao carrinho!");

                        }
                        else
                        {
                            Console.WriteLine("Estoque insuficiente");

                        }
                    }

                    else
                    {
                        Console.WriteLine("Código invalido");
                    }

                }

                Console.WriteLine("Estoque atualizado:"); 


                Console.WriteLine($"Compra finalizada! Total à pagar: R$ {carrinho:F2} :)\n ");
                Console.WriteLine("Estoque atualizado:\n");
                Console.WriteLine($"{"Cód.",-4}  {"Produto",-23}  {"Preco",6}  {"Qtd. Disponível",24}");
                Console.WriteLine(new string('~', 70));

                for (int i = 0; i < produtos.Length; i++)
                {
                    Console.WriteLine($"{i + 1,3} | \t{produtos[i],-20}\t| R$ {valores[i],-8:F2}\t| {estoque[i],-5}");

                                  }
                Console.WriteLine("\nAté a próxima :)");


            }
            else

            {
                Console.WriteLine("Que pena! Nos vemos na próxima.");
            }

        }
    }
}




    
