using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnterprisePOS.API.Migrations
{
    /// <inheritdoc />
    public partial class AddedAppSettingsForLandingPageConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<long>(type: "bigint", nullable: false),
                    HEADERCOLOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HEADERERLOGO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRIMARYCOLOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SECONDARYCOLOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TERTIARYCOLOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FOOTERCOLOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FOOTERLOGO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FAVICON = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WEBSITETITLE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TERMSANDCONDITION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRIVACYPOLICY = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CONTACTNUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMAILADDRESS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreated = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSettings_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppSettings_TenantId",
                table: "AppSettings",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");
        }
    }
}
