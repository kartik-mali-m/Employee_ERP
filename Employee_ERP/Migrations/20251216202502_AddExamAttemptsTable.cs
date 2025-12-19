using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeERP.Migrations
{
    /// <inheritdoc />
    public partial class AddExamAttemptsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Question",
                table: "ExamQuestions",
                newName: "QuestionText");

            migrationBuilder.RenameColumn(
                name: "QuestionId",
                table: "ExamQuestions",
                newName: "Id");

            migrationBuilder.CreateTable(
                name: "ExamAttempts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    AttemptNo = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    AttemptDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamAttempts", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamAttempts");

            migrationBuilder.RenameColumn(
                name: "QuestionText",
                table: "ExamQuestions",
                newName: "Question");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ExamQuestions",
                newName: "QuestionId");
        }
    }
}
