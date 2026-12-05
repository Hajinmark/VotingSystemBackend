using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VotingSystem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTableCandidates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Candidates");

            migrationBuilder.RenameColumn(
                name: "PhotoContent",
                table: "Candidates",
                newName: "ImageFilePath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageFilePath",
                table: "Candidates",
                newName: "PhotoContent");

            migrationBuilder.AddColumn<byte[]>(
                name: "Photo",
                table: "Candidates",
                type: "varbinary(max)",
                nullable: true);
        }
    }
}
