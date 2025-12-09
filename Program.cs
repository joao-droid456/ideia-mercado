using System.Collections.Generic;

Dictionary<string, (int quantidade, double preco)> estoque = new Dictionary<string, (int, double)>();

int opcao = 0;

while (opcao != 4)
{
    Console.WriteLine("\n MENU");
    Console.WriteLine("1 - Adicionar Produto");
    Console.WriteLine("2 - Remover Produto");
    Console.WriteLine("3 - Estoque");
    Console.WriteLine("4 - Sair");
    Console.Write("Escolha: ");
    opcao = int.Parse(Console.ReadLine());


    if (opcao == 1)
    {
        string escolha;

        do
        {
            Console.Write("Nome do Produto: ");
            string nome = Console.ReadLine();

            Console.Write("Preço: ");
            double valor = double.Parse(Console.ReadLine());

            Console.Write("Quantidade: ");
            int quanto = int.Parse(Console.ReadLine());

            if (estoque.ContainsKey(nome))
            {
                int novaQtd = estoque[nome].quantidade + quanto;

                estoque[nome] = (novaQtd, valor);
            }
            else
            {
                estoque.Add(nome, (quanto, valor));
            }

            Console.Write("Deseja adicionar outro produto? (s / n): ");
            escolha = Console.ReadLine().Trim().ToLower();

        } while (escolha == "s");
    }

    if (opcao == 2)
    {
        string escolha2;

        do
        {
            Console.Write("Nome do produto a ser removido: ");
            string nomer = Console.ReadLine();

            if (estoque.ContainsKey(nomer))
            {
                Console.Write("Quantidade a ser removida: ");
                int qntr = int.Parse(Console.ReadLine());

                int qtdAtual = estoque[nomer].quantidade;

                if (qntr >= qtdAtual)
                {
                    estoque.Remove(nomer);
                    Console.WriteLine("Produto removido do estoque.");
                }
                else
                {
                    estoque[nomer] = (qtdAtual - qntr, estoque[nomer].preco);
                    Console.WriteLine($"Quantidade atual de {nomer}: {estoque[nomer].quantidade}");
                }
            }
            else
            {
                Console.WriteLine("Produto não encontrado no estoque.");
            }

            Console.Write("Deseja remover outro produto? (s / n): ");
            escolha2 = Console.ReadLine().Trim().ToLower();

        } while (escolha2 == "s");
    }

    if (opcao == 3)
    {
        string escolha3;

        do
        {
            Console.WriteLine("\nClientes não são permitidos nessa área!");
            Console.Write("Usuario: ");
            string user = Console.ReadLine();

            Console.Write("Senha: ");
            int senha = int.Parse(Console.ReadLine());

            if (user != "Admin" || senha != 12345)
            {
                Console.WriteLine("Acesso bloqueado");
            }
            else
            {
                Console.WriteLine("\nUser Moggado");
                Console.WriteLine("=== ESTOQUE ===");

                foreach (var item in estoque)
                {
                    double total = item.Value.quantidade * item.Value.preco;

                    Console.WriteLine(
                        $"{item.Key} | Quantidade: {item.Value.quantidade} | " +
                        $"Preço: R${item.Value.preco:F2} | Total: R${total:F2}"
                    );
                }
            }

            Console.Write("\nDeseja voltar ao menu anterior? (s / n): ");
            escolha3 = Console.ReadLine().Trim().ToLower();

        } while (escolha3 == "n");
    }

    if (opcao == 4)
    {
        Console.WriteLine("Saindo...");
        break;
    }
}
