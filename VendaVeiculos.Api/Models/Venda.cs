namespace VendaVeiculos.Api.Models;

// Tabela Vendas (N:1 com Cliente, 1:1 com Veiculo)
public class Venda
{
    public int Id { get; set; }
    public DateTime DataVenda { get; set; } = DateTime.UtcNow;
    public decimal ValorVenda { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int VeiculoId { get; set; }
    public Veiculo? Veiculo { get; set; }
}