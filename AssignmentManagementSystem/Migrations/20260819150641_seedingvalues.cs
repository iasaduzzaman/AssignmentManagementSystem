using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssignmentManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class seedingvalues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentEnrollment_ClassEntities_ClassId",
                table: "StudentEnrollment");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentEnrollment_Students_StudentId",
                table: "StudentEnrollment");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignment_ClassEntities_ClassId",
                table: "TeacherAssignment");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignment_Subjects_SubjectId",
                table: "TeacherAssignment");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignment_Teachers_TeacherId",
                table: "TeacherAssignment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeacherAssignment",
                table: "TeacherAssignment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentEnrollment",
                table: "StudentEnrollment");

            migrationBuilder.RenameTable(
                name: "TeacherAssignment",
                newName: "TeacherAssignments");

            migrationBuilder.RenameTable(
                name: "StudentEnrollment",
                newName: "StudentEnrollments");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignment_TeacherId",
                table: "TeacherAssignments",
                newName: "IX_TeacherAssignments_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignment_SubjectId",
                table: "TeacherAssignments",
                newName: "IX_TeacherAssignments_SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignment_ClassId",
                table: "TeacherAssignments",
                newName: "IX_TeacherAssignments_ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentEnrollment_StudentId",
                table: "StudentEnrollments",
                newName: "IX_StudentEnrollments_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentEnrollment_ClassId",
                table: "StudentEnrollments",
                newName: "IX_StudentEnrollments_ClassId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeacherAssignments",
                table: "TeacherAssignments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentEnrollments",
                table: "StudentEnrollments",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Name", "SubjectId" },
                values: new object[,]
                {
                    { new Guid("80000000-0000-0000-0000-000000000001"), "Abdul Rahim", null },
                    { new Guid("80000000-0000-0000-0000-000000000002"), "Mahmudul Hasan", null },
                    { new Guid("80000000-0000-0000-0000-000000000003"), "Mohammad Rafiq", null }
                });

            migrationBuilder.InsertData(
                table: "StudentEnrollments",
                columns: new[] { "Id", "ClassId", "StudentId" },
                values: new object[,]
                {
                    { new Guid("70000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000001"), new Guid("80000000-0000-0000-0000-000000000001") },
                    { new Guid("70000000-0000-0000-0000-000000000002"), new Guid("40000000-0000-0000-0000-000000000003"), new Guid("80000000-0000-0000-0000-000000000003") }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_StudentEnrollments_ClassEntities_ClassId",
                table: "StudentEnrollments",
                column: "ClassId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentEnrollments_Students_StudentId",
                table: "StudentEnrollments",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_ClassEntities_ClassId",
                table: "TeacherAssignments",
                column: "ClassId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_Subjects_SubjectId",
                table: "TeacherAssignments",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_Teachers_TeacherId",
                table: "TeacherAssignments",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentEnrollments_ClassEntities_ClassId",
                table: "StudentEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentEnrollments_Students_StudentId",
                table: "StudentEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_ClassEntities_ClassId",
                table: "TeacherAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_Subjects_SubjectId",
                table: "TeacherAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_Teachers_TeacherId",
                table: "TeacherAssignments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeacherAssignments",
                table: "TeacherAssignments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentEnrollments",
                table: "StudentEnrollments");

            migrationBuilder.DeleteData(
                table: "StudentEnrollments",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "StudentEnrollments",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"));

            migrationBuilder.RenameTable(
                name: "TeacherAssignments",
                newName: "TeacherAssignment");

            migrationBuilder.RenameTable(
                name: "StudentEnrollments",
                newName: "StudentEnrollment");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignments_TeacherId",
                table: "TeacherAssignment",
                newName: "IX_TeacherAssignment_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignments_SubjectId",
                table: "TeacherAssignment",
                newName: "IX_TeacherAssignment_SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherAssignments_ClassId",
                table: "TeacherAssignment",
                newName: "IX_TeacherAssignment_ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentEnrollments_StudentId",
                table: "StudentEnrollment",
                newName: "IX_StudentEnrollment_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentEnrollments_ClassId",
                table: "StudentEnrollment",
                newName: "IX_StudentEnrollment_ClassId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeacherAssignment",
                table: "TeacherAssignment",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentEnrollment",
                table: "StudentEnrollment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentEnrollment_ClassEntities_ClassId",
                table: "StudentEnrollment",
                column: "ClassId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentEnrollment_Students_StudentId",
                table: "StudentEnrollment",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignment_ClassEntities_ClassId",
                table: "TeacherAssignment",
                column: "ClassId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignment_Subjects_SubjectId",
                table: "TeacherAssignment",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignment_Teachers_TeacherId",
                table: "TeacherAssignment",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
