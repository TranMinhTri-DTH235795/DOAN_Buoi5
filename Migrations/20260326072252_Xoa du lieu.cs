using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHang.Migrations
{
    /// <inheritdoc />
    public partial class Xoadulieu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoTa",
                table: "LoaiSanPham");

            migrationBuilder.DropColumn(
                name: "ThuTuHienThi",
                table: "LoaiSanPham");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                table: "LoaiSanPham",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThuTuHienThi",
                table: "LoaiSanPham",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
