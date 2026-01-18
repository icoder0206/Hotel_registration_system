using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel_registration_system.Web.Migrations
{
    /// <inheritdoc />
    public partial class create_Hotel_Db : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HotelRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PricePernight = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheckOutDate = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelRegistrations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "HotelRegistrations",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "Email", "Password", "PricePernight", "RoomType", "Username" },
                values: new object[] { 1, "2025-02-20", "2025-02-21", "rahuljadhav@2600gmail.com", "123@32", 2000, "single", "Rahul" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HotelRegistrations");
        }
    }
}
