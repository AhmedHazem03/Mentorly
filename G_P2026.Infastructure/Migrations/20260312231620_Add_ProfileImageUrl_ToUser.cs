using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_P2026.Infastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_ProfileImageUrl_ToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfilePictureUrl",
                table: "AspNetUsers",
                newName: "ProfileImageUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfileImageUrl",
                table: "AspNetUsers",
                newName: "ProfilePictureUrl");
        }
    }
}
