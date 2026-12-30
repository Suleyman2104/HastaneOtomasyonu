using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalAutomation.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddUserApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Üyelik onayı gelmeden önce açılmış hesaplar kullanılmaya devam eder.
            migrationBuilder.Sql("UPDATE [Users] SET [IsApproved] = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Users");
        }
    }
}
