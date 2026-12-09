using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Internet_Banking.Migrations;

/// <inheritdoc />
public partial class _20261202203102_initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NombreCompleto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Correo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cuentas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClienteId = table.Column<int>(type: "int", nullable: false),
                NumeroCuenta = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Saldo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TipoCuenta = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cuentas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cuentas_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Transacciones",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CuentaOrigenId = table.Column<int>(type: "int", nullable: true),
                CuentaDestinoId = table.Column<int>(type: "int", nullable: true),
                TipoTransaccion = table.Column<int>(type: "int", nullable: false),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transacciones", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transacciones_Cuentas_CuentaDestinoId",
                    column: x => x.CuentaDestinoId,
                    principalTable: "Cuentas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Transacciones_Cuentas_CuentaOrigenId",
                    column: x => x.CuentaOrigenId,
                    principalTable: "Cuentas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cuentas_ClienteId",
            table: "Cuentas",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Cuentas_NumeroCuenta",
            table: "Cuentas",
            column: "NumeroCuenta",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transacciones_CuentaDestinoId",
            table: "Transacciones",
            column: "CuentaDestinoId");

        migrationBuilder.CreateIndex(
            name: "IX_Transacciones_CuentaOrigenId",
            table: "Transacciones",
            column: "CuentaOrigenId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Transacciones");

        migrationBuilder.DropTable(
            name: "Cuentas");

        migrationBuilder.DropTable(
            name: "Clientes");
    }
}
