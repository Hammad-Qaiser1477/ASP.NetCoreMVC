using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Project.Migrations
{
    /// <inheritdoc />
    public partial class changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_admin",
                columns: table => new
                {
                    admin_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    admin_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    admin_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    admin_password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    admin_image = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_admin", x => x.admin_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_airlines",
                columns: table => new
                {
                    airline_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    airline_name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_airlines", x => x.airline_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_flights",
                columns: table => new
                {
                    Flight_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Flight_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Flight_To_Time = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Flight_To_Dest = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Flight_From_Time = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Flight_From_Dest = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Flight_Price = table.Column<int>(type: "int", nullable: false),
                    Flight_Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_flights", x => x.Flight_Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_register",
                columns: table => new
                {
                    Reg_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reg_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reg_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reg_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reg_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reg_password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reg_Credit = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_register", x => x.Reg_Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_airlinePackages",
                columns: table => new
                {
                    AirlinePackage_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AirlineDestination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AirlineTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AirlineDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AirlineId = table.Column<int>(type: "int", nullable: false),
                    AirlinePrice = table.Column<int>(type: "int", nullable: true),
                    AirlineImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_airlinePackages", x => x.AirlinePackage_id);
                    table.ForeignKey(
                        name: "FK_tbl_airlinePackages_tbl_airlines_AirlineId",
                        column: x => x.AirlineId,
                        principalTable: "tbl_airlines",
                        principalColumn: "airline_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    package_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_booking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_booking_tbl_airlinePackages_package_id",
                        column: x => x.package_id,
                        principalTable: "tbl_airlinePackages",
                        principalColumn: "AirlinePackage_id");
                });

            migrationBuilder.CreateTable(
                name: "tbl_payment",
                columns: table => new
                {
                    payment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    book_id = table.Column<int>(type: "int", nullable: true),
                    Customer_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Card_Number = table.Column<int>(type: "int", nullable: true),
                    Exp_Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Card_Pin = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_payment", x => x.payment_id);
                    table.ForeignKey(
                        name: "FK_tbl_payment_tbl_booking_book_id",
                        column: x => x.book_id,
                        principalTable: "tbl_booking",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_airlinePackages_AirlineId",
                table: "tbl_airlinePackages",
                column: "AirlineId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_booking_package_id",
                table: "tbl_booking",
                column: "package_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_payment_book_id",
                table: "tbl_payment",
                column: "book_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_admin");

            migrationBuilder.DropTable(
                name: "tbl_flights");

            migrationBuilder.DropTable(
                name: "tbl_payment");

            migrationBuilder.DropTable(
                name: "tbl_register");

            migrationBuilder.DropTable(
                name: "tbl_booking");

            migrationBuilder.DropTable(
                name: "tbl_airlinePackages");

            migrationBuilder.DropTable(
                name: "tbl_airlines");
        }
    }
}
