using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_GetBooksByPublisher
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT Id, Publisher, Title, AuthorFirstName, AuthorLastName, Price, PublicationYear, PublisherLocation, Edition, ContainerTitle, PageRange
                    FROM dbo.Books
                    ORDER BY Publisher, AuthorLastName, AuthorFirstName, Title;
                END;
            ");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_GetBooksByAuthor
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT Id, Publisher, Title, AuthorFirstName, AuthorLastName, Price, PublicationYear, PublisherLocation, Edition, ContainerTitle, PageRange
                    FROM dbo.Books
                    ORDER BY AuthorLastName, AuthorFirstName, Title;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS dbo.sp_GetBooksByPublisher;
            ");

            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS dbo.sp_GetBooksByAuthor;
            ");
        }
    }
}
