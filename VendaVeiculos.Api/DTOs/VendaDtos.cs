namespace VendaVeiculos.Api.DTOs;

// Dados recebidos no POST de Venda
public record VendaEntradaDto(
    decimal ValorVenda,
    int ClienteId,
    int VeiculoId
);

// Dados devolvidos ao cliente nas respostas de Venda
public record VendaSaidaDto(
    int Id,
    DateTime DataVenda,
    decimal ValorVenda,
    int ClienteId,
    string NomeCliente,
    int VeiculoId,
    string ModeloVeiculo
);