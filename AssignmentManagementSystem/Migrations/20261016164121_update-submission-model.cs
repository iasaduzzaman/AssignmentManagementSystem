using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class updatesubmissionmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClassName",
                table: "Submissions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubjectName",
                table: "Submissions",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassName",
                table: "Submissions");

            migrationBuilder.DropColumn(
                name: "SubjectName",
                table: "Submissions");
        }
    }
}
