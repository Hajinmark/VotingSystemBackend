using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VotingSystem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNullColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElectionVoters_Elections_ElectionID",
                table: "ElectionVoters");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegisteredAt",
                table: "ElectionVoters",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "ElectionID",
                table: "ElectionVoters",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ElectionVoters_Elections_ElectionID",
                table: "ElectionVoters",
                column: "ElectionID",
                principalTable: "Elections",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElectionVoters_Elections_ElectionID",
                table: "ElectionVoters");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegisteredAt",
                table: "ElectionVoters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ElectionID",
                table: "ElectionVoters",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ElectionVoters_Elections_ElectionID",
                table: "ElectionVoters",
                column: "ElectionID",
                principalTable: "Elections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
