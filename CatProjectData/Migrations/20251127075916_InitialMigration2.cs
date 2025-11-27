using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatProjectData.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cats_Breeds_BreedId",
                table: "Cats");

            migrationBuilder.AlterColumn<Guid>(
                name: "BreedId",
                table: "Cats",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Cats_Breeds_BreedId",
                table: "Cats",
                column: "BreedId",
                principalTable: "Breeds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cats_Breeds_BreedId",
                table: "Cats");

            migrationBuilder.AlterColumn<Guid>(
                name: "BreedId",
                table: "Cats",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Cats_Breeds_BreedId",
                table: "Cats",
                column: "BreedId",
                principalTable: "Breeds",
                principalColumn: "Id");
        }
    }
}
