using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImarRuhsatTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    KullaniciAdi = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    SifreHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "Vatandaslar",
                columns: table => new
                {
                    VatandasId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TcNo = table.Column<string>(type: "TEXT", maxLength: 11, nullable: true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vatandaslar", x => x.VatandasId);
                });

            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    BasvuruId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VatandasId = table.Column<int>(type: "INTEGER", nullable: true),
                    ParselNo = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BasvuruTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    RuhsatTuru = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.BasvuruId);
                    table.ForeignKey(
                        name: "FK_Basvurular_Vatandaslar_VatandasId",
                        column: x => x.VatandasId,
                        principalTable: "Vatandaslar",
                        principalColumn: "VatandasId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Evraklar",
                columns: table => new
                {
                    EvrakId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BasvuruId = table.Column<int>(type: "INTEGER", nullable: false),
                    EvrakTuru = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    DosyaYolu = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    YuklenmeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evraklar", x => x.EvrakId);
                    table.ForeignKey(
                        name: "FK_Evraklar_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_VatandasId",
                table: "Basvurular",
                column: "VatandasId");

            migrationBuilder.CreateIndex(
                name: "IX_Evraklar_BasvuruId",
                table: "Evraklar",
                column: "BasvuruId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Evraklar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Basvurular");

            migrationBuilder.DropTable(
                name: "Vatandaslar");
        }
    }
}
