namespace VendaVeiculos.Api.DTOs;

// Dados recebidos no POST e PUT de Veiculo
public record VeiculoEntradaDto(
    string Modelo,
    int Ano,
    decimal Preco,
    int MarcaId
);

// Dados devolvidos ao cliente nas respostas de Veiculo
public record VeiculoSaidaDto(
    int Id,
    string Modelo,
    int Ano,
    decimal Preco,
    bool Vendido,
    int MarcaId,
    string NomeMarca
);