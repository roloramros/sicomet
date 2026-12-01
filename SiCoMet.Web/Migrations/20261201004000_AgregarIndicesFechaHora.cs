using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiCoMet.Web.Migrations
{
    /// <summary>
    /// Índices por fecha en Auditoría y Control de acceso: ambas pantallas se consultan paginadas
    /// en la base, ordenadas por FechaHora. No modifica datos.
    /// </summary>
    public partial class AgregarIndicesFechaHora : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAuditoria_FechaHora",
                table: "RegistrosAuditoria",
                column: "FechaHora");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAcceso_FechaHora",
                table: "RegistrosAcceso",
                column: "FechaHora");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegistrosAuditoria_FechaHora",
                table: "RegistrosAuditoria");

            migrationBuilder.DropIndex(
                name: "IX_RegistrosAcceso_FechaHora",
                table: "RegistrosAcceso");
        }
    }
}
