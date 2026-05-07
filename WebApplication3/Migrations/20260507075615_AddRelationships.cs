using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication3.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentId",
                table: "Personalinfo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GuardianId",
                table: "Personalinfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personalinfo_DocumentId",
                table: "Personalinfo",
                column: "DocumentId",
                unique: true,
                filter: "[DocumentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Personalinfo_GuardianId",
                table: "Personalinfo",
                column: "GuardianId",
                unique: true,
                filter: "[GuardianId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Personalinfo_Document_DocumentId",
                table: "Personalinfo",
                column: "DocumentId",
                principalTable: "Document",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Personalinfo_Guardian_GuardianId",
                table: "Personalinfo",
                column: "GuardianId",
                principalTable: "Guardian",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personalinfo_Document_DocumentId",
                table: "Personalinfo");

            migrationBuilder.DropForeignKey(
                name: "FK_Personalinfo_Guardian_GuardianId",
                table: "Personalinfo");

            migrationBuilder.DropIndex(
                name: "IX_Personalinfo_DocumentId",
                table: "Personalinfo");

            migrationBuilder.DropIndex(
                name: "IX_Personalinfo_GuardianId",
                table: "Personalinfo");

            migrationBuilder.DropColumn(
                name: "DocumentId",
                table: "Personalinfo");

            migrationBuilder.DropColumn(
                name: "GuardianId",
                table: "Personalinfo");
        }
    }
}
