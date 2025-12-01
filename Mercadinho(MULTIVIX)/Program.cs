using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaComercial
{
    class Program
    {
        static List<Produto> estoque = new List<Produto>();
        static List<string> historicoVendas = new List<string>(); // Log de vendas para auditoria
        static int contadorId = 1;
        static decimal caixaTotal = 0; // Quanto a loja faturou

        static void Main(string[] args)
        {
            // Configura o console para aceitar acentuação (opcional, mas bom para português)
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool sistemaAberto = true;

            while (sistemaAberto)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTÃO COMERCIAL v1.0 ===");
                Console.WriteLine($"Caixa Atual: {caixaTotal.ToString("C2")}"); // Mostra o dinheiro em caixa no topo
                Console.WriteLine("========================================");
                Console.WriteLine("1. Cadastrar Produto (Estoque)");
                Console.WriteLine("2. Listar Produtos");
                Console.WriteLine("3. Realizar Venda (PDV)");
                Console.WriteLine("4. Relatório de Vendas");
                Console.WriteLine("5. Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarProduto();
                        break;
                    case "2":
                        ListarProdutos();
                        break;
                    case "3":
                        RealizarVenda();
                        break;
                    case "4":
                        VerRelatorio();
                        break;
                    case "5":
                        sistemaAberto = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (sistemaAberto)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        // --- MÉTODOS DO SISTEMA ---

        static void CadastrarProduto()
        {
            Console.WriteLine("--- NOVO PRODUTO ---");
            Console.Write("Nome do produto: ");
            string nome = Console.ReadLine();

            Console.Write("Preço unitário (ex: 10,50): ");
            // Tenta converter o preço. Se falhar, define como 0.
            if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
            {
                Console.WriteLine("Preço inválido!");
                return;
            }

            Console.Write("Quantidade inicial no estoque: ");
            if (!int.TryParse(Console.ReadLine(), out int qtd))
            {
                Console.WriteLine("Quantidade inválida!");
                return;
            }

            Produto novoProduto = new Produto(contadorId, nome, preco, qtd);
            estoque.Add(novoProduto);
            contadorId++;

            Console.WriteLine("Produto cadastrado com sucesso!");
        }

        static void ListarProdutos()
        {
            Console.WriteLine("--- ESTOQUE ATUAL ---");
            if (estoque.Count == 0)
            {
                Console.WriteLine("Estoque vazio.");
            }
            else
            {
                foreach (var prod in estoque)
                {
                    Console.WriteLine(prod);
                }
            }
        }

        static void RealizarVenda()
        {
            ListarProdutos(); // Mostra os produtos para o vendedor escolher
            Console.WriteLine("---------------------");

            Console.Write("Digite o ID do produto vendido: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // Busca o produto no estoque
                Produto produto = estoque.FirstOrDefault(p => p.Id == id);

                if (produto != null)
                {
                    Console.Write($"Produto selecionado: {produto.Nome}. Digite a quantidade vendida: ");
                    if (int.TryParse(Console.ReadLine(), out int qtdVenda) && qtdVenda > 0)
                    {
                        // Validação Comercial: Tem estoque suficiente?
                        if (produto.Estoque >= qtdVenda)
                        {
                            // Lógica da Venda
                            produto.Estoque -= qtdVenda; // Baixa no estoque
                            decimal totalVenda = produto.Preco * qtdVenda;
                            caixaTotal += totalVenda; // Entra dinheiro no caixa

                            // Registra no histórico (Auditoria)
                            string log = $"{DateTime.Now}: Venda de {qtdVenda}x {produto.Nome} - Total: {totalVenda.ToString("C2")}";
                            historicoVendas.Add(log);

                            Console.WriteLine($"Venda realizada! Total a cobrar: {totalVenda.ToString("C2")}");
                        }
                        else
                        {
                            Console.WriteLine($"Erro: Estoque insuficiente! Restam apenas {produto.Estoque} unidades.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Quantidade inválida.");
                    }
                }
                else
                {
                    Console.WriteLine("Produto não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
        }

        static void VerRelatorio()
        {
            Console.WriteLine("--- RELATÓRIO DE VENDAS DO DIA ---");
            if (historicoVendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda realizada hoje.");
            }
            else
            {
                foreach (var item in historicoVendas)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"FATURAMENTO TOTAL: {caixaTotal.ToString("C2")}");
            }
        }
    }
}