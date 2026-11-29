using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiCoMet.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCertificadoArchivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificadoArchivoUrl",
                table: "Calibraciones");

            migrationBuilder.AddColumn<DateTime>(
                name: "CertificadoArchivoFecha",
                table: "Calibraciones",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificadoArchivoNombre",
                table: "Calibraciones",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificadoArchivoRuta",
                table: "Calibraciones",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CertificadoArchivoTamano",
                table: "Calibraciones",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificadoArchivoFecha",
                table: "Calibraciones");

            migrationBuilder.DropColumn(
                name: "CertificadoArchivoNombre",
                table: "Calibraciones");

            migrationBuilder.DropColumn(
                name: "CertificadoArchivoRuta",
                table: "Calibraciones");

            migrationBuilder.DropColumn(
                name: "CertificadoArchivoTamano",
                table: "Calibraciones");

            migrationBuilder.AddColumn<string>(
                name: "CertificadoArchivoUrl",
                table: "Calibraciones",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }
    }
}
