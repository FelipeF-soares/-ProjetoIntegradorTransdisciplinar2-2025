using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SimpleInventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "Name", "PhotoPath", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, "Um clássico aveludado com massa vermelha macia e leve toque de cacau, coberto com creme cheese frosting suave e levemente adocicado.", "Cupcake Red Velvet Supreme", "/images/NoImagemAvailable.png", 7.98m, 100 },
                    { 2, "Massa de chocolate intenso com pedaços crocantes de avelã, recheado com ganache cremoso e finalizado com cobertura de chocolate meio amargo.", "Cupcake Choco-Crocante", "/images/NoImagemAvailable.png", 8.99m, 50 },
                    { 3, "Massa de baunilha com pedacinhos de morango fresco, recheio de geleia artesanal e cobertura de chantilly com calda de morango.", "Cupcake Morango dos Sonhos", "/images/NoImagemAvailable.png", 7.99m, 50 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
