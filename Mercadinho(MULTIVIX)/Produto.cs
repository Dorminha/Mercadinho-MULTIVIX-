using System;
using System.Globalization; // Necessário para formatar moeda (R$)

namespace SistemaComercial
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        // Em sistemas comerciais, SEMPRE usamos 'decimal' para dinheiro para evitar erros de arredondamento
        public decimal Preco { get; set; }

        // Quantidade disponível no estoque
        public int Estoque { get; set; }

        public Produto(int id, string nome, decimal preco, int estoque)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
        }

        // Método para formatar a exibição do produto na listagem
        public override string ToString()
        {
            // "C2" formata automaticamente para moeda (R$ 10,00)
            return $"ID: {Id} | {Nome} | Preço: {Preco.ToString("C2")} | Estoque: {Estoque} un.";
        }
    }
}