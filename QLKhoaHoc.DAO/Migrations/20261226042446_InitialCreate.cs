using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QLKhoaHoc.DAO.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HocVien",
                columns: table => new
                {
                    MaHV = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocVien", x => x.MaHV);
                });

            migrationBuilder.CreateTable(
                name: "KhoaHoc",
                columns: table => new
                {
                    MaKH = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    TenKH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoTinChi = table.Column<int>(type: "int", nullable: false),
                    HocPhi = table.Column<decimal>(type: "decimal(18,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhoaHoc", x => x.MaKH);
                    table.CheckConstraint("CK_KhoaHoc_SoTinChi", "[SoTinChi] >= 1 AND [SoTinChi] <= 10");
                });

            migrationBuilder.CreateTable(
                name: "DangKy",
                columns: table => new
                {
                    MaHV = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    MaKH = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    NgayDangKy = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    DiemTongKet = table.Column<decimal>(type: "decimal(4,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKy", x => new { x.MaHV, x.MaKH });
                    table.CheckConstraint("CK_DangKy_DiemTongKet", "[DiemTongKet] IS NULL OR ([DiemTongKet] >= 0 AND [DiemTongKet] <= 10)");
                    table.ForeignKey(
                        name: "FK_DangKy_HocVien_MaHV",
                        column: x => x.MaHV,
                        principalTable: "HocVien",
                        principalColumn: "MaHV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKy_KhoaHoc_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhoaHoc",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "HocVien",
                columns: new[] { "MaHV", "Email", "HoTen", "NgaySinh" },
                values: new object[,]
                {
                    { "HV001", "khointm@student.edu.vn", "Nguyễn Trần Minh Khôi", new DateTime(2004, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV002", "anhttl@student.edu.vn", "Trần Thị Lan Anh", new DateTime(2004, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV003", "namlh@student.edu.vn", "Lê Hoàng Nam", new DateTime(2003, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV004", "ducpm@student.edu.vn", "Phạm Minh Đức", new DateTime(2004, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV005", "havtt@student.edu.vn", "Võ Thị Thu Hà", new DateTime(2005, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "KhoaHoc",
                columns: new[] { "MaKH", "HocPhi", "SoTinChi", "TenKH" },
                values: new object[,]
                {
                    { "KH001", 1800000m, 3, "Lập trình C# căn bản" },
                    { "KH002", 1800000m, 3, "Cơ sở dữ liệu SQL Server" },
                    { "KH003", 2100000m, 3, "Lập trình Cơ sở dữ liệu" },
                    { "KH004", 2200000m, 3, "Lập trình Web nâng cao" },
                    { "KH005", 2800000m, 4, "Trí tuệ nhân tạo cơ bản" },
                    { "KH006", 1500000m, 2, "An toàn thông tin" }
                });

            migrationBuilder.InsertData(
                table: "DangKy",
                columns: new[] { "MaHV", "MaKH", "DiemTongKet", "NgayDangKy" },
                values: new object[,]
                {
                    { "HV001", "KH001", 8.5m, new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV001", "KH002", 7.8m, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV001", "KH003", 9.2m, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV002", "KH001", 8.0m, new DateTime(2025, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "HV003", "KH004", null, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DangKy_MaKH",
                table: "DangKy",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_HocVien_Email",
                table: "HocVien",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DangKy");

            migrationBuilder.DropTable(
                name: "HocVien");

            migrationBuilder.DropTable(
                name: "KhoaHoc");
        }
    }
}
