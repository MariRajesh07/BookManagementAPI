using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMlaCitationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContainerTitle",
                table: "Books",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PageRange",
                table: "Books",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ContainerTitle", "PageRange" },
                values: new object[] { "Indian Literature Collection", "1-320" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ContainerTitle", "PageRange" },
                values: new object[] { "Tamil Literary Classics", "1-500" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ContainerTitle", "PageRange" },
                values: new object[] { "Malayalam Literary Works", "1-350" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ContainerTitle", "PageRange" },
                values: new object[] { "Indian English Literature", "1-280" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ContainerTitle", "PageRange" },
                values: new object[] { "Tamil Classical Literature", "1-150" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerTitle",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PageRange",
                table: "Books");
        }
    }
}
