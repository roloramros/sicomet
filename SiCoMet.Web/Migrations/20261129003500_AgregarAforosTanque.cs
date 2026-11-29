using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SiCoMet.Web.Migrations
{
    /// <summary>
    /// Historial de aforos de tanques. Crea la tabla AforosTanque, copia a ella el certificado
    /// que cada tanque tenía en sus columnas (FechaUltimaCalibracion, NumeroCertificadoAforo,
    /// EntidadAforo, VigenciaCertificado) y después quita esas columnas de Tanques.
    /// El orden importa: primero se crea la tabla y se copian los datos, al final se borran las columnas.
    /// </summary>
    public partial class AgregarAforosTanque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AforosTanque",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TanqueId = table.Column<int>(type: "integer", nullable: false),
                    FechaAforo = table.Column<DateOnly>(type: "date", nullable: false),
                    VigenciaHasta = table.Column<DateOnly>(type: "date", nullable: true),
                    CertificadoNumero = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EntidadAforo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CertificadoArchivoNombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    CertificadoArchivoRuta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CertificadoArchivoTamano = table.Column<long>(type: "bigint", nullable: true),
                    CertificadoArchivoFecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RegistradoPorId = table.Column<string>(type: "text", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AforosTanque", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AforosTanque_AspNetUsers_RegistradoPorId",
                        column: x => x.RegistradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AforosTanque_Tanques_TanqueId",
                        column: x => x.TanqueId,
                        principalTable: "Tanques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AforosTanque_RegistradoPorId",
                table: "AforosTanque",
                column: "RegistradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_AforosTanque_TanqueId",
                table: "AforosTanque",
                column: "TanqueId");

            // Traspaso: lo que cada tanque tenía registrado pasa a ser su primer aforo (sin PDF).
            migrationBuilder.Sql("""
                INSERT INTO "AforosTanque"
                    ("TanqueId", "FechaAforo", "VigenciaHasta", "CertificadoNumero", "EntidadAforo",
                     "Observaciones", "FechaRegistro")
                SELECT "Id",
                       COALESCE("FechaUltimaCalibracion", CURRENT_DATE),
                       "VigenciaCertificado",
                       "NumeroCertificadoAforo",
                       "EntidadAforo",
                       CASE WHEN "FechaUltimaCalibracion" IS NULL
                            THEN 'Migrado del registro anterior del tanque (no tenía fecha de aforo; se usó la fecha de la migración).'
                            ELSE 'Migrado del registro anterior del tanque.' END,
                       NOW()
                FROM "Tanques"
                WHERE "FechaUltimaCalibracion" IS NOT NULL
                   OR "NumeroCertificadoAforo" IS NOT NULL
                   OR "EntidadAforo" IS NOT NULL
                   OR "VigenciaCertificado" IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "EntidadAforo",
                table: "Tanques");

            migrationBuilder.DropColumn(
                name: "FechaUltimaCalibracion",
                table: "Tanques");

            migrationBuilder.DropColumn(
                name: "NumeroCertificadoAforo",
                table: "Tanques");

            migrationBuilder.DropColumn(
                name: "VigenciaCertificado",
                table: "Tanques");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntidadAforo",
                table: "Tanques",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaUltimaCalibracion",
                table: "Tanques",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroCertificadoAforo",
                table: "Tanques",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "VigenciaCertificado",
                table: "Tanques",
                type: "date",
                nullable: true);

            // Vuelta atrás: cada tanque recupera los datos de su aforo más reciente.
            migrationBuilder.Sql("""
                UPDATE "Tanques" t
                SET "FechaUltimaCalibracion" = a."FechaAforo",
                    "VigenciaCertificado"    = a."VigenciaHasta",
                    "NumeroCertificadoAforo" = a."CertificadoNumero",
                    "EntidadAforo"           = a."EntidadAforo"
                FROM (
                    SELECT DISTINCT ON ("TanqueId") *
                    FROM "AforosTanque"
                    ORDER BY "TanqueId", "FechaAforo" DESC, "Id" DESC
                ) a
                WHERE a."TanqueId" = t."Id";
                """);

            migrationBuilder.DropTable(
                name: "AforosTanque");
        }
    }
}
