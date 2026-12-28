using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GolfProgress.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedBenchmarkValuess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "DistanceM",
                table: "BenchmarkValues",
                type: "numeric(6,1)",
                precision: 6,
                scale: 1,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.InsertData(
                table: "BenchmarkValues",
                columns: new[] { "Id", "DistanceM", "ExpectedStrokes", "HandicapLevel", "Lie" },
                values: new object[,]
                {
                    { 1, 91.4m, 2.92m, 0, "Tee" },
                    { 2, 137.2m, 2.98m, 0, "Tee" },
                    { 3, 160.0m, 3.04m, 0, "Tee" },
                    { 4, 182.9m, 3.12m, 0, "Tee" },
                    { 5, 274.3m, 3.71m, 0, "Tee" },
                    { 6, 320.0m, 3.89m, 0, "Tee" },
                    { 7, 365.8m, 3.99m, 0, "Tee" },
                    { 8, 411.5m, 4.13m, 0, "Tee" },
                    { 9, 457.2m, 4.41m, 0, "Tee" },
                    { 10, 502.9m, 4.70m, 0, "Tee" },
                    { 11, 548.6m, 4.82m, 0, "Tee" },
                    { 12, 18.3m, 2.40m, 0, "Fairway" },
                    { 13, 18.3m, 2.59m, 0, "Rough" },
                    { 14, 18.3m, 2.53m, 0, "Sand" },
                    { 15, 18.3m, 3.51m, 0, "Recovery" },
                    { 16, 27.4m, 2.52m, 0, "Fairway" },
                    { 17, 27.4m, 2.70m, 0, "Rough" },
                    { 18, 27.4m, 2.66m, 0, "Sand" },
                    { 19, 27.4m, 3.57m, 0, "Recovery" },
                    { 20, 45.7m, 2.66m, 0, "Fairway" },
                    { 21, 45.7m, 2.87m, 0, "Rough" },
                    { 22, 45.7m, 2.92m, 0, "Sand" },
                    { 23, 45.7m, 3.79m, 0, "Recovery" },
                    { 24, 68.6m, 2.74m, 0, "Fairway" },
                    { 25, 68.6m, 2.95m, 0, "Rough" },
                    { 26, 68.6m, 3.23m, 0, "Sand" },
                    { 27, 68.6m, 3.84m, 0, "Recovery" },
                    { 28, 91.4m, 2.80m, 0, "Fairway" },
                    { 29, 91.4m, 3.02m, 0, "Rough" },
                    { 30, 91.4m, 3.23m, 0, "Sand" },
                    { 31, 91.4m, 3.80m, 0, "Recovery" },
                    { 32, 114.3m, 2.87m, 0, "Fairway" },
                    { 33, 114.3m, 3.10m, 0, "Rough" },
                    { 34, 114.3m, 3.21m, 0, "Sand" },
                    { 35, 114.3m, 3.78m, 0, "Recovery" },
                    { 36, 137.2m, 2.95m, 0, "Fairway" },
                    { 37, 137.2m, 3.19m, 0, "Rough" },
                    { 38, 137.2m, 3.25m, 0, "Sand" },
                    { 39, 137.2m, 3.80m, 0, "Recovery" },
                    { 40, 160.0m, 3.06m, 0, "Fairway" },
                    { 41, 160.0m, 3.29m, 0, "Rough" },
                    { 42, 160.0m, 3.37m, 0, "Sand" },
                    { 43, 160.0m, 3.82m, 0, "Recovery" },
                    { 44, 182.9m, 3.19m, 0, "Fairway" },
                    { 45, 182.9m, 3.42m, 0, "Rough" },
                    { 46, 182.9m, 3.55m, 0, "Sand" },
                    { 47, 182.9m, 3.87m, 0, "Recovery" },
                    { 48, 205.7m, 3.35m, 0, "Fairway" },
                    { 49, 205.7m, 3.56m, 0, "Rough" },
                    { 50, 205.7m, 3.74m, 0, "Sand" },
                    { 51, 205.7m, 3.93m, 0, "Recovery" },
                    { 52, 228.6m, 3.52m, 0, "Fairway" },
                    { 53, 228.6m, 3.69m, 0, "Rough" },
                    { 54, 228.6m, 3.88m, 0, "Sand" },
                    { 55, 228.6m, 4.00m, 0, "Recovery" },
                    { 56, 274.3m, 3.78m, 0, "Fairway" },
                    { 57, 274.3m, 3.90m, 0, "Rough" },
                    { 58, 274.3m, 4.04m, 0, "Sand" },
                    { 59, 274.3m, 4.20m, 0, "Recovery" },
                    { 60, 365.8m, 4.11m, 0, "Fairway" },
                    { 61, 365.8m, 4.30m, 0, "Rough" },
                    { 62, 365.8m, 4.69m, 0, "Sand" },
                    { 63, 365.8m, 4.75m, 0, "Recovery" },
                    { 64, 457.2m, 4.50m, 0, "Fairway" },
                    { 65, 457.2m, 4.77m, 0, "Rough" },
                    { 66, 457.2m, 5.40m, 0, "Sand" },
                    { 67, 457.2m, 5.22m, 0, "Recovery" },
                    { 68, 548.6m, 4.89m, 0, "Fairway" },
                    { 69, 548.6m, 5.25m, 0, "Rough" },
                    { 70, 548.6m, 6.10m, 0, "Sand" },
                    { 71, 548.6m, 5.70m, 0, "Recovery" },
                    { 72, 0.3m, 1.00m, 0, "Green" },
                    { 73, 0.9m, 1.04m, 0, "Green" },
                    { 74, 1.5m, 1.23m, 0, "Green" },
                    { 75, 2.4m, 1.50m, 0, "Green" },
                    { 76, 3.0m, 1.61m, 0, "Green" },
                    { 77, 4.6m, 1.78m, 0, "Green" },
                    { 78, 6.1m, 1.87m, 0, "Green" },
                    { 79, 9.1m, 1.98m, 0, "Green" },
                    { 80, 12.2m, 2.06m, 0, "Green" },
                    { 81, 18.3m, 2.20m, 0, "Green" },
                    { 82, 30.5m, 2.45m, 0, "Green" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "BenchmarkValues",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.AlterColumn<int>(
                name: "DistanceM",
                table: "BenchmarkValues",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(6,1)",
                oldPrecision: 6,
                oldScale: 1);
        }
    }
}
