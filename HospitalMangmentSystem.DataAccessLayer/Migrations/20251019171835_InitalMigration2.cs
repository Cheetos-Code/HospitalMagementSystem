using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMangmentSystem.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitalMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_clinics_clinicId1",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_clinicId1",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "clinicId1",
                table: "Doctors");

            migrationBuilder.AlterColumn<int>(
                name: "clinicId",
                table: "Doctors",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_clinicId",
                table: "Doctors",
                column: "clinicId");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_clinics_clinicId",
                table: "Doctors",
                column: "clinicId",
                principalTable: "clinics",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_clinics_clinicId",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_clinicId",
                table: "Doctors");

            migrationBuilder.AlterColumn<string>(
                name: "clinicId",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinicId1",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_clinicId1",
                table: "Doctors",
                column: "clinicId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_clinics_clinicId1",
                table: "Doctors",
                column: "clinicId1",
                principalTable: "clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
