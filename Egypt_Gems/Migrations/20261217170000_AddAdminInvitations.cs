using Egypt_Gems.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Egypt_Gems.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261217170000_AddAdminInvitations")]
public partial class AddAdminInvitations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AdminInvitations",
            columns: table => new
            {
                AdminInvitationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CodeHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                CreatedByAdminId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                RedeemedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AdminInvitations", x => x.AdminInvitationId);
                table.ForeignKey(
                    name: "FK_AdminInvitations_AspNetUsers_CreatedByAdminId",
                    column: x => x.CreatedByAdminId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AdminInvitations_CodeHash",
            table: "AdminInvitations",
            column: "CodeHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AdminInvitations_CreatedByAdminId",
            table: "AdminInvitations",
            column: "CreatedByAdminId");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "AdminInvitations");
}
