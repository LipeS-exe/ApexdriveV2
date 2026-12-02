namespace VendaVeiculos.Api.DTOs;

// Dados recebidos no POST e PUT de Marca
public record MarcaEntradaDto(string Nome);

// Dados devolvidos ao cliente nas respostas de Marca
public record MarcaSaidaDto(int Id, string Nome);