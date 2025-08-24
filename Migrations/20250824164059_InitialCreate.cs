using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookDoctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatientName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppointmentTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookDoctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookDoctors_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Img", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, "doctor5.jpg", "Dr. William Clark", "Neurology" },
                    { 2, "doctor5.jpg", "Dr. Anna Brown", "Oncology" },
                    { 3, "doctor3.jpg", "Dr. David Wilson", "Radiology" },
                    { 4, "doctor2.jpg", "Dr. Olivia Martinez", "Endocrinology" },
                    { 5, "doctor2.jpg", "Dr. James Anderson", "Gastroenterology" },
                    { 6, "doctor4.jpg", "Dr. Sophia Taylor", "Psychiatry" },
                    { 7, "doctor1.jpg", "Dr. John Smith", "Cardiology" },
                    { 8, "doctor2.jpg", "Dr. Sarah Johnson", "Pediatrics" },
                    { 9, "doctor4.jpg", "Dr. Emily Davis", "Dermatology" },
                    { 10, "doctor3.jpg", "Dr. Michael Lee", "Orthopedics" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookDoctors_DoctorId",
                table: "BookDoctors",
                column: "DoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookDoctors");

            migrationBuilder.DropTable(
                name: "Doctors");
        }
    }
}
