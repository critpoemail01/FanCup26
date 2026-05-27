using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FanCup26.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AiInsights",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Delta = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PremiumOnly = table.Column<bool>(type: "bit", nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    GeneratedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiInsights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlayerCount = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    Accuracy = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "HostCities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Venue = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    ImageKey = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostCities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RankingEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RankingType = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    CorrectWinners = table.Column<int>(type: "int", nullable: false),
                    ExactGoalPredictions = table.Column<int>(type: "int", nullable: false),
                    AiProjectedPoints = table.Column<int>(type: "int", nullable: false),
                    IsCurrentUser = table.Column<bool>(type: "bit", nullable: false),
                    IsAi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RankingEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SponsorPrizes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SponsorName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PrizeName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SponsorPrizes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    IsPremiumUnlocked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SponsorPrizeRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SponsorPrizeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SponsorPrizeRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SponsorPrizeRules_SponsorPrizes_SponsorPrizeId",
                        column: x => x.SponsorPrizeId,
                        principalTable: "SponsorPrizes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    KickoffUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TeamAId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeamBId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HostCityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HumanTeamAChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HumanDrawChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HumanTeamBChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HumanExpectedGoals = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    IsLive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_HostCities_HostCityId",
                        column: x => x.HostCityId,
                        principalTable: "HostCities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Teams_TeamAId",
                        column: x => x.TeamAId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Teams_TeamBId",
                        column: x => x.TeamBId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PremiumEntitlements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ExternalReference = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PurchasedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PremiumEntitlements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PremiumEntitlements_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AiMatchProjections",
                columns: table => new
                {
                    MatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Pick = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    WinnerChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ExpectedGoals = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    ExtraTimeChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PenaltiesChance = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Signal = table.Column<string>(type: "nvarchar(280)", maxLength: 280, nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    GeneratedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiMatchProjections", x => x.MatchId);
                    table.ForeignKey(
                        name: "FK_AiMatchProjections_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPredictions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Winner = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Goals = table.Column<int>(type: "int", nullable: false),
                    ExtraTime = table.Column<bool>(type: "bit", nullable: false),
                    Penalties = table.Column<bool>(type: "bit", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPredictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPredictions_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPredictions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Code", "Accuracy", "Name", "PlayerCount", "Points" },
                values: new object[,]
                {
                    { "AI", 0m, "FanCup26 IA", 0, 0 },
                    { "AR", 0m, "Argentina", 0, 0 },
                    { "BR", 0m, "Brasil", 0, 0 },
                    { "CA", 0m, "Canada", 0, 0 },
                    { "FR", 0m, "Franca", 0, 0 },
                    { "MX", 0m, "Mexico", 0, 0 },
                    { "PT", 0m, "Portugal", 0, 0 },
                    { "US", 0m, "Estados Unidos", 0, 0 }
                });

            migrationBuilder.InsertData(
                table: "SponsorPrizes",
                columns: new[] { "Id", "PrizeName", "SponsorName", "Summary" },
                values: new object[] { new Guid("35823d5d-56a6-4e7f-8c62-8086ea5f8948"), "Viagem a Portugal", "Advance", "Concurso gratuito do patrocinador para a final, separado do acesso premium." });

            migrationBuilder.InsertData(
                table: "SponsorPrizeRules",
                columns: new[] { "Id", "Description", "SortOrder", "SponsorPrizeId", "Title" },
                values: new object[,]
                {
                    { new Guid("6d841b51-bc02-4647-98ea-d11eaa1cb63b"), "Ganha a submissao valida mais antiga apos aplicacao dos criterios objetivos.", 3, new Guid("35823d5d-56a6-4e7f-8c62-8086ea5f8948"), "Desempate auditavel" },
                    { new Guid("8c42b748-ee4e-4269-8b2a-a2b01ab6ee68"), "Comprar premium nao aumenta a probabilidade de ganhar o premio.", 4, new Guid("35823d5d-56a6-4e7f-8c62-8086ea5f8948"), "Separacao comercial" },
                    { new Guid("95e88d9d-70d4-4b4e-9232-f8406419c6f9"), "Indicar marcador decisivo, momento e metodo da vitoria.", 2, new Guid("35823d5d-56a6-4e7f-8c62-8086ea5f8948"), "Quem, quando e como" },
                    { new Guid("c9005413-2ef6-435b-b2e7-2538dca61ee9"), "Acertar vencedor, total de golos, prolongamento e penaltis da final.", 1, new Guid("35823d5d-56a6-4e7f-8c62-8086ea5f8948"), "Resultado exato" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiInsights_GeneratedAt",
                table: "AiInsights",
                column: "GeneratedAt");

            migrationBuilder.CreateIndex(
                name: "IX_HostCities_Code",
                table: "HostCities",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HostCities_CountryCode",
                table: "HostCities",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_Code",
                table: "Matches",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_HostCityId",
                table: "Matches",
                column: "HostCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_KickoffUtc",
                table: "Matches",
                column: "KickoffUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TeamAId",
                table: "Matches",
                column: "TeamAId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TeamBId",
                table: "Matches",
                column: "TeamBId");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumEntitlements_UserId_IsActive",
                table: "PremiumEntitlements",
                columns: new[] { "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_RankingEntries_CountryCode",
                table: "RankingEntries",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_RankingEntries_RankingType_Position",
                table: "RankingEntries",
                columns: new[] { "RankingType", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SponsorPrizeRules_SponsorPrizeId_SortOrder",
                table: "SponsorPrizeRules",
                columns: new[] { "SponsorPrizeId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_Code",
                table: "Teams",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_CountryCode",
                table: "Teams",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserPredictions_MatchId",
                table: "UserPredictions",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPredictions_SubmittedAt",
                table: "UserPredictions",
                column: "SubmittedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserPredictions_UserId_MatchId",
                table: "UserPredictions",
                columns: new[] { "UserId", "MatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CountryCode",
                table: "Users",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DisplayName",
                table: "Users",
                column: "DisplayName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiInsights");

            migrationBuilder.DropTable(
                name: "AiMatchProjections");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "PremiumEntitlements");

            migrationBuilder.DropTable(
                name: "RankingEntries");

            migrationBuilder.DropTable(
                name: "SponsorPrizeRules");

            migrationBuilder.DropTable(
                name: "UserPredictions");

            migrationBuilder.DropTable(
                name: "SponsorPrizes");

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "HostCities");

            migrationBuilder.DropTable(
                name: "Teams");
        }
    }
}
