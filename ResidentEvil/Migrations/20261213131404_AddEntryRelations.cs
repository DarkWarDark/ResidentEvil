using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResidentEvil.Migrations
{
    /// <inheritdoc />
    public partial class AddEntryRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntryRelations",
                columns: table => new
                {
                    EntryId = table.Column<int>(type: "INTEGER", nullable: false),
                    RelatedEntryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntryRelations", x => new { x.EntryId, x.RelatedEntryId });
                    table.ForeignKey(
                        name: "FK_EntryRelations_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntryRelations_Entries_RelatedEntryId",
                        column: x => x.RelatedEntryId,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntryRelations_RelatedEntryId",
                table: "EntryRelations",
                column: "RelatedEntryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntryRelations");
        }
    }
}
