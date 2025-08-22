using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MobileShoppeWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddMobileModelTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MobileModels",
                columns: table => new
                {
                    ModelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableQty = table.Column<int>(type: "int", nullable: false),
                    CompID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileModels", x => x.ModelID);
                    table.ForeignKey(
                        name: "FK_MobileModels_Companies_CompID",
                        column: x => x.CompID,
                        principalTable: "Companies",
                        principalColumn: "CompID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MobileModels_CompID",
                table: "MobileModels",
                column: "CompID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MobileModels");
        }
    }
}
