namespace VendaVeiculos.Api.Models;

// Tabela Veiculos (N:1 com Marca, 1:1 com Venda)
public class Veiculo
{
    public int Id { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public decimal Preco { get; set; }
    public bool Vendido { get; set; }

    public int MarcaId { get; set; }
    public Marca? Marca { get; set; }

    public Venda? Venda { get; set; }
}