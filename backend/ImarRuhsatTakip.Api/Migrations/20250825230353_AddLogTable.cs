using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImarRuhsatTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EvrakTuru",
                table: "Evraklar");

            migrationBuilder.RenameColumn(
                name: "YuklenmeTarihi",
                table: "Evraklar",
                newName: "YüklemeTarihi");

            migrationBuilder.AlterColumn<string>(
                name: "DosyaYolu",
                table: "Evraklar",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 300);

            migrationBuilder.AddColumn<string>(
                name: "DosyaAdi",
                table: "Evraklar",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Loglar",
                columns: table => new
                {
                    LogKaydiId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    KullaniciAdi = table.Column<string>(type: "TEXT", nullable: true),
                    Islem = table.Column<string>(type: "TEXT", nullable: false),
                    Detay = table.Column<string>(type: "TEXT", nullable: true),
                    IpAdres = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loglar", x => x.LogKaydiId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Loglar");

            migrationBuilder.DropColumn(
                name: "DosyaAdi",
                table: "Evraklar");

            migrationBuilder.RenameColumn(
                name: "YüklemeTarihi",
                table: "Evraklar",
                newName: "YuklenmeTarihi");

            migrationBuilder.AlterColumn<string>(
                name: "DosyaYolu",
                table: "Evraklar",
                type: "TEXT",
                maxLength: 300,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EvrakTuru",
                table: "Evraklar",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "");
        }
    }
}
