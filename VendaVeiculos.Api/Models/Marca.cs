namespace VendaVeiculos.Api.Models;

// Representa a tabela Marcas (ex.: Toyota, Honda)
public class Marca
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    // 1:N -> Uma marca possui vários veículos
    public List<Veiculo> Veiculos { get; set; } = [];
}