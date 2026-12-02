namespace VendaVeiculos.Api.Models;

// Tabela Clientes (1:N com Venda)
public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Venda> Vendas { get; set; } = [];
}