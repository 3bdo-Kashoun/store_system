using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace store_system.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class add_delete_to_Warehouse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "warehouses",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "warehouses");
        }
    }
}
