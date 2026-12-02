namespace VendaVeiculos.Api.DTOs;

// Dados recebidos no POST e PUT de Cliente
public record ClienteEntradaDto(
    string Nome,
    string Cpf,
    string Email
);

// Dados devolvidos ao cliente nas respostas de Cliente
public record ClienteSaidaDto(
    int Id,
    string Nome,
    string Cpf,
    string Email
);