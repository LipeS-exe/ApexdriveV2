using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VendaVeiculos.Api.Migrations;

/// <inheritdoc />
public partial class _20261201143442_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Cpf = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Marcas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Marcas", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Veiculos",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Modelo = table.Column<string>(type: "TEXT", nullable: false),
                Ano = table.Column<int>(type: "INTEGER", nullable: false),
                Preco = table.Column<decimal>(type: "TEXT", nullable: false),
                Vendido = table.Column<bool>(type: "INTEGER", nullable: false),
                MarcaId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Veiculos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Veiculos_Marcas_MarcaId",
                    column: x => x.MarcaId,
                    principalTable: "Marcas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Vendas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                DataVenda = table.Column<DateTime>(type: "TEXT", nullable: false),
                ValorVenda = table.Column<decimal>(type: "TEXT", nullable: false),
                ClienteId = table.Column<int>(type: "INTEGER", nullable: false),
                VeiculoId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vendas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vendas_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Vendas_Veiculos_VeiculoId",
                    column: x => x.VeiculoId,
                    principalTable: "Veiculos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Veiculos_MarcaId",
            table: "Veiculos",
            column: "MarcaId");

        migrationBuilder.CreateIndex(
            name: "IX_Vendas_ClienteId",
            table: "Vendas",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Vendas_VeiculoId",
            table: "Vendas",
            column: "VeiculoId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Vendas");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropTable(
            name: "Veiculos");

        migrationBuilder.DropTable(
            name: "Marcas");
    }
}
