using System.Collections.Generic;
Dictionary<string, int> estoque = new Dictionary<string, int>();

int opcao = 0;

while (opcao != 3)
{
    Console.WriteLine("/n MENU");
    Console.WriteLine("1 - Adicionar Produto");
    Console.WriteLine("2 - Remover Produto");
    Console.WriteLine("3 - Estoque");
    Console.WriteLine("4 - Sair");
    Console.WriteLine("Escolha: ");
    opcao = int.Parse(Console.ReadLine());


if (opcao == 1)
{
    string escolha;

    do
    {
        Console.WriteLine("Nome do Produto: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Preço: ");
        double valor = double.Parse(Console.ReadLine());

        Console.WriteLine("Quantidade: ");
        int quanto = int.Parse(Console.ReadLine());

        if (estoque.ContainsKey(nome))
        {
            estoque[nome] += quanto;
        }
        else
        {
            estoque.Add(nome, quanto);
        }

        Console.WriteLine("Deseja adicionar outro produto? (s = Sim / n = Voltar ao menu)");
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

            if (qntr >= estoque[nomer])
            {
                estoque.Remove(nomer);
                Console.WriteLine("Produto removido do estoque.");
            }
            else
            {
                estoque[nomer] -= qntr;
                Console.WriteLine($"Quantidade atual de {nomer}: {estoque[nomer]}");
            }
        }
        else
        {
            Console.WriteLine("Produto não encontrado no estoque.");
        }

        Console.Write("Deseja remover outro produto? (s = Sim / n = Voltar ao menu): ");
        escolha2 = Console.ReadLine().Trim().ToLower();

    } while (escolha2 == "s");
}
if (opcao == 3)
    {
        Console.WriteLine("\nClientes não são permitidos nessa área!");
        Console.WriteLine("Digite o usuário do proprietário: ");
        string user = Console.ReadLine();

        Console.WriteLine("Digite a senha do proprietário: ");
        int senha = int.Parse(Console.ReadLine());

        if (user != "Admin" || senha != 12345)
        {
            Console.WriteLine("Acesso bloqueado");
        }
        else
        {
            Console.WriteLine("User Moggado");

            Console.WriteLine("\nESTOQUE");

            foreach (var item in estoque)
            {
                Console.WriteLine(item.Key + ": " + item.Value);
            }
        }
    }
    if (opcao == 3)
    {
        Console.WriteLine("Saindo. . . .");
    }
    else
    {
        Console.WriteLine("Opção inválida");
    }
}