using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Seedingfordifficultiesandregions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("3b24bfca-c619-4159-b14d-2ab8deefabc5"), "Easy" },
                    { new Guid("b34b4888-af21-482b-940b-407473ffdf04"), "Medium" },
                    { new Guid("d41e6581-8101-4c14-8162-8a6dad4e2202"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("3b24bfca-c619-4159-b14d-2ab8deefabc5"), "asda", "asd", "image" },
                    { new Guid("b34b4888-af21-482b-940b-407473ffdf04"), "asddfga", "dfdf", "imaasge" },
                    { new Guid("d41e6581-8101-4c14-8162-8a6dad4e2202"), "asdasa", "Easdfgssy", "imaasge" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("3b24bfca-c619-4159-b14d-2ab8deefabc5"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("b34b4888-af21-482b-940b-407473ffdf04"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("d41e6581-8101-4c14-8162-8a6dad4e2202"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("3b24bfca-c619-4159-b14d-2ab8deefabc5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("b34b4888-af21-482b-940b-407473ffdf04"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d41e6581-8101-4c14-8162-8a6dad4e2202"));
        }
    }
}
