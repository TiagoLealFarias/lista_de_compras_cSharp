using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> listaCompras = new List<string>();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\n--- LISTA DE COMPRAS ---");
            Console.WriteLine("1. Adicionar item");
            Console.WriteLine("2. Mostrar lista");
            Console.WriteLine("3. Remover item");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o nome do item: ");
                    string novoItem = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(novoItem))
                    {
                        listaCompras.Add(novoItem.Trim());
                        Console.WriteLine("Item adicionado!");
                    }
                    break;

                case "2":
                    Console.WriteLine("\nItens na lista:");
                    if (listaCompras.Count == 0)
                    {
                        Console.WriteLine("A lista está vazia.");
                    }
                    else
                    {
                        foreach (string item in listaCompras)
                        {
                            Console.WriteLine($"- {item}");
                        }
                    }
                    break;

                case "3":
                    Console.Write("Digite o nome exato do item para remover: ");
                    string itemRemover = Console.ReadLine();
                    if (listaCompras.Remove(itemRemover?.Trim()))
                    {
                        Console.WriteLine("Item removido!");
                    }
                    else
                    {
                        Console.WriteLine("Item não encontrado.");
                    }
                    break;

                case "4":
                    executando = false;
                    Console.WriteLine("Encerrando programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}
