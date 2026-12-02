using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddBookDatas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorFirstName", "AuthorLastName", "Edition", "Price", "PublicationYear", "Publisher", "PublisherLocation", "Title" },
                values: new object[,]
                {
                    { 1, "Murugan", "S", "1st", 550.00m, 2008, "Mari Rajesh", "Upper Saddle River", "Clean Code" },
                    { 2, "Robert", "Martin", "1st", 450.00m, 2011, "Addison-Wesley", "Boston", "The Clean Coder" },
                    { 3, "Thomas", "Cormen", "3rd", 750.00m, 2009, "Pearson", "Cambridge", "Introduction to Algorithms" },
                    { 4, "Steve", "McConnell", "2nd", 650.00m, 2004, "Microsoft Press", "Redmond", "Code Complete" },
                    { 5, "Erich", "Gamma", "1st", 600.00m, 1994, "O'Reilly Media", "Sebastopol", "Design Patterns" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
