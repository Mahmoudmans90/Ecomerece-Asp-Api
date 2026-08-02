using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomerece.Infrastructur.Migrations
{
    /// <inheritdoc />
    public partial class FixDeliveryMethodPropertyNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DlivaryTime",
                table: "DliveryMethods",
                newName: "DeliveryTime");

           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeliveryTime",
                table: "DliveryMethods",
                newName: "DlivaryTime");

          
        }
    }
}
