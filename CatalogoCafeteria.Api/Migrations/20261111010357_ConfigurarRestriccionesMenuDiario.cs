using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogoCafeteria.Api.Migrations
{
    /// <inheritdoc />
    public partial class ConfigurarRestriccionesMenuDiario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MenuDiarioDetalles_MenuDiarioId",
                table: "MenuDiarioDetalles");

            migrationBuilder.CreateIndex(
                name: "IX_MenuDiarioDetalles_MenuDiarioId_ProductoId",
                table: "MenuDiarioDetalles",
                columns: new[] { "MenuDiarioId", "ProductoId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_MenuDiarioDetalle_PrecioDia",
                table: "MenuDiarioDetalles",
                sql: "[PrecioDia] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MenuDiarioDetalles_MenuDiarioId_ProductoId",
                table: "MenuDiarioDetalles");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MenuDiarioDetalle_PrecioDia",
                table: "MenuDiarioDetalles");

            migrationBuilder.CreateIndex(
                name: "IX_MenuDiarioDetalles_MenuDiarioId",
                table: "MenuDiarioDetalles",
                column: "MenuDiarioId");
        }
    }
}
