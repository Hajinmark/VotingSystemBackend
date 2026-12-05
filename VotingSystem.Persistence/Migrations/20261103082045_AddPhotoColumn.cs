using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VotingSystem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhotoColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Photo",
                table: "Candidates",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoContent",
                table: "Candidates",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "PhotoContent",
                table: "Candidates");
        }
    }
}
