    using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLKhoaHoc.DAO.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentClassesAndNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Lop",
                table: "HocVien",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "DangKy",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "DangKy",
                keyColumns: new[] { "MaHV", "MaKH" },
                keyValues: new object[] { "HV001", "KH001" },
                column: "GhiChu",
                value: "Hoàn thành tốt");

            migrationBuilder.UpdateData(
                table: "DangKy",
                keyColumns: new[] { "MaHV", "MaKH" },
                keyValues: new object[] { "HV001", "KH002" },
                column: "GhiChu",
                value: null);

            migrationBuilder.UpdateData(
                table: "DangKy",
                keyColumns: new[] { "MaHV", "MaKH" },
                keyValues: new object[] { "HV001", "KH003" },
                column: "GhiChu",
                value: "Xuất sắc");

            migrationBuilder.UpdateData(
                table: "DangKy",
                keyColumns: new[] { "MaHV", "MaKH" },
                keyValues: new object[] { "HV002", "KH001" },
                column: "GhiChu",
                value: null);

            migrationBuilder.UpdateData(
                table: "DangKy",
                keyColumns: new[] { "MaHV", "MaKH" },
                keyValues: new object[] { "HV003", "KH004" },
                column: "GhiChu",
                value: null);

            migrationBuilder.UpdateData(
                table: "HocVien",
                keyColumn: "MaHV",
                keyValue: "HV001",
                column: "Lop",
                value: "CNTT-K22B");

            migrationBuilder.UpdateData(
                table: "HocVien",
                keyColumn: "MaHV",
                keyValue: "HV002",
                column: "Lop",
                value: "CNTT-K22A");

            migrationBuilder.UpdateData(
                table: "HocVien",
                keyColumn: "MaHV",
                keyValue: "HV003",
                column: "Lop",
                value: "KTPM-K21A");

            migrationBuilder.UpdateData(
                table: "HocVien",
                keyColumn: "MaHV",
                keyValue: "HV004",
                column: "Lop",
                value: "HTTT-K22A");

            migrationBuilder.UpdateData(
                table: "HocVien",
                keyColumn: "MaHV",
                keyValue: "HV005",
                column: "Lop",
                value: "CNTT-K23A");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Lop",
                table: "HocVien");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "DangKy");
        }
    }
}
