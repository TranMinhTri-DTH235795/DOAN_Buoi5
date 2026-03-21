using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHang.Migrations
{
    /// <inheritdoc />
    public partial class Updatedulieu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuocGia",
                table: "HangSanXuat");

            migrationBuilder.DropColumn(
                name: "ThongTinLienHe",
                table: "HangSanXuat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuocGia",
                table: "HangSanXuat",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThongTinLienHe",
                table: "HangSanXuat",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
