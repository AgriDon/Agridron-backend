using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Agridron.Backend.API.Infrastructure.Persistence.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class AddWeatherRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "weather_records",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    mission_id = table.Column<long>(type: "bigint", nullable: false),
                    mission_code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    parcel_id = table.Column<long>(type: "bigint", nullable: false),
                    parcel_name = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    latitude = table.Column<double>(type: "double", nullable: false),
                    longitude = table.Column<double>(type: "double", nullable: false),
                    temperature = table.Column<double>(type: "double", nullable: false),
                    humidity = table.Column<int>(type: "int", nullable: false),
                    wind_speed = table.Column<double>(type: "double", nullable: false),
                    precipitation = table.Column<double>(type: "double", nullable: false),
                    precipitation_probability = table.Column<int>(type: "int", nullable: false),
                    observed_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    alert_level = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_weather_records", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_weather_records_parcel_id",
                table: "weather_records",
                column: "parcel_id");

            migrationBuilder.CreateIndex(
                name: "ix_weather_records_recorded_at",
                table: "weather_records",
                column: "recorded_at");

            migrationBuilder.CreateIndex(
                name: "ux_weather_records_mission_id",
                table: "weather_records",
                column: "mission_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "weather_records");
        }
    }
}
