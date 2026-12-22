using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lms.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class MakeProgressCompletedAtNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseContentProgresses_CourseContents_CourseContentId",
                table: "CourseContentProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseContentProgresses_Users_UserId",
                table: "CourseContentProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CourseContentProgresses_UserId",
                table: "CourseContentProgresses");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CourseContentProgresses");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "CourseContentProgresses",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CompletedAt",
                table: "CourseContentProgresses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_CourseContentProgresses_EnrollmentId",
                table: "CourseContentProgresses",
                column: "EnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseContentProgresses_CourseContents_CourseContentId",
                table: "CourseContentProgresses",
                column: "CourseContentId",
                principalTable: "CourseContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseContentProgresses_Enrollments_EnrollmentId",
                table: "CourseContentProgresses",
                column: "EnrollmentId",
                principalTable: "Enrollments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseContentProgresses_CourseContents_CourseContentId",
                table: "CourseContentProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseContentProgresses_Enrollments_EnrollmentId",
                table: "CourseContentProgresses");

            migrationBuilder.DropIndex(
                name: "IX_CourseContentProgresses_EnrollmentId",
                table: "CourseContentProgresses");

            migrationBuilder.AlterColumn<bool>(
                name: "Status",
                table: "CourseContentProgresses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CompletedAt",
                table: "CourseContentProgresses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "CourseContentProgresses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_CourseContentProgresses_UserId",
                table: "CourseContentProgresses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseContentProgresses_CourseContents_CourseContentId",
                table: "CourseContentProgresses",
                column: "CourseContentId",
                principalTable: "CourseContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseContentProgresses_Users_UserId",
                table: "CourseContentProgresses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
