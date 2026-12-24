using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OBB.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Atmospheres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atmospheres", x => x.Id);
                    table.CheckConstraint("CK_Atmospheres_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_Atmospheres_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Companions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companions", x => x.Id);
                    table.CheckConstraint("CK_Companions_Name_NotBlank", "length(trim(\"Name\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "CreditRoles",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", nullable: false),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditRoles", x => x.Key);
                    table.CheckConstraint("CK_CreditRoles_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_CreditRoles_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Disks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    Twin = table.Column<string>(type: "TEXT", nullable: false),
                    VolumeSerial = table.Column<string>(type: "TEXT", nullable: true),
                    Label = table.Column<string>(type: "TEXT", nullable: true),
                    CapacityBytes = table.Column<long>(type: "INTEGER", nullable: true),
                    PurchasedOn = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disks", x => x.Id);
                    table.CheckConstraint("CK_Disks_CapacityBytes_Positive", "\"CapacityBytes\" > 0");
                    table.CheckConstraint("CK_Disks_Number_Positive", "\"Number\" > 0");
                    table.CheckConstraint("CK_Disks_Twin", "\"Twin\" GLOB '[A-Z]'");
                });

            migrationBuilder.CreateTable(
                name: "Franchises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameOriginal = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Franchises", x => x.Id);
                    table.CheckConstraint("CK_Franchises_NameOriginal_NotBlank", "length(trim(\"NameOriginal\")) > 0");
                    table.CheckConstraint("CK_Franchises_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                    table.CheckConstraint("CK_Genres_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_Genres_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "ItemKinds",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", nullable: false),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemKinds", x => x.Key);
                    table.CheckConstraint("CK_ItemKinds_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_ItemKinds_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Code);
                    table.CheckConstraint("CK_Languages_Code", "\"Code\" GLOB '[a-z][a-z][a-z]'");
                    table.CheckConstraint("CK_Languages_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_Languages_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "LinkKinds",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", nullable: false),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false),
                    ReverseNameRu = table.Column<string>(type: "TEXT", nullable: false),
                    ReverseNameEn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkKinds", x => x.Key);
                    table.CheckConstraint("CK_LinkKinds_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameEn_NotBlank", "length(trim(\"ReverseNameEn\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameRu_NotBlank", "length(trim(\"ReverseNameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NameRu = table.Column<string>(type: "TEXT", nullable: true),
                    NameOriginal = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                    table.CheckConstraint("CK_People_Name", "\"NameRu\" IS NOT NULL OR \"NameOriginal\" IS NOT NULL");
                    table.CheckConstraint("CK_People_NameOriginal_NotBlank", "length(trim(\"NameOriginal\")) > 0");
                    table.CheckConstraint("CK_People_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                    table.CheckConstraint("CK_Publishers_Name_NotBlank", "length(trim(\"Name\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Translators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translators", x => x.Id);
                    table.CheckConstraint("CK_Translators_Name_NotBlank", "length(trim(\"Name\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    WhyHere = table.Column<string>(type: "TEXT", nullable: true),
                    WishNote = table.Column<string>(type: "TEXT", nullable: true),
                    HuntStartedOn = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    ReleaseDay = table.Column<int>(type: "INTEGER", nullable: true),
                    ReleaseMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.UniqueConstraint("AK_Items_Id_Kind", x => new { x.Id, x.Kind });
                    table.CheckConstraint("CK_Items_ReleaseDay", "\"ReleaseDay\" IS NULL OR (\"ReleaseDay\" BETWEEN 1 AND 31 AND (\"ReleaseYear\" < 0 OR date(printf('%04d-%02d-%02d', \"ReleaseYear\", \"ReleaseMonth\", \"ReleaseDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"ReleaseYear\", \"ReleaseMonth\", \"ReleaseDay\")))");
                    table.CheckConstraint("CK_Items_ReleaseDayHasMonth", "\"ReleaseDay\" IS NULL OR \"ReleaseMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_Items_ReleaseMonth", "\"ReleaseMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_Items_ReleaseYear", "\"ReleaseYear\" BETWEEN -3000 AND 9999");
                    table.ForeignKey(
                        name: "FK_Items_ItemKinds_Kind",
                        column: x => x.Kind,
                        principalTable: "ItemKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CollectionNumbers",
                columns: table => new
                {
                    Number = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    IssuedOn = table.Column<DateOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionNumbers", x => x.Number);
                    table.CheckConstraint("CK_CollectionNumbers_Number_Positive", "\"Number\" > 0");
                    table.ForeignKey(
                        name: "FK_CollectionNumbers_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Copies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Class = table.Column<string>(type: "TEXT", nullable: true),
                    Edition = table.Column<string>(type: "TEXT", nullable: true),
                    PublisherId = table.Column<int>(type: "INTEGER", nullable: true),
                    SourceText = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Copies", x => x.Id);
                    table.UniqueConstraint("AK_Copies_Id_ItemId", x => new { x.Id, x.ItemId });
                    table.CheckConstraint("CK_Copies_Class", "\"Class\" IN ('MasterGrade','UltraFidelity','Standard')");
                    table.ForeignKey(
                        name: "FK_Copies_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Copies_Publishers_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Publishers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Credits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    PersonId = table.Column<int>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Credits", x => x.Id);
                    table.CheckConstraint("CK_Credits_Position_Positive", "\"Position\" > 0");
                    table.ForeignKey(
                        name: "FK_Credits_CreditRoles_Role",
                        column: x => x.Role,
                        principalTable: "CreditRoles",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Credits_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Credits_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Films",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    ImdbId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Films", x => x.ItemId);
                    table.CheckConstraint("CK_Films_ImdbId", "\"ImdbId\" GLOB 'tt[0-9]*' AND substr(\"ImdbId\", 3) NOT GLOB '*[^0-9]*'");
                    table.CheckConstraint("CK_Films_Kind", "\"Kind\" = 'film'");
                    table.ForeignKey(
                        name: "FK_Films_Items_ItemId_Kind",
                        columns: x => new { x.ItemId, x.Kind },
                        principalTable: "Items",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FranchiseItems",
                columns: table => new
                {
                    FranchiseId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FranchiseItems", x => new { x.FranchiseId, x.ItemId });
                    table.CheckConstraint("CK_FranchiseItems_Position_Positive", "\"Position\" > 0");
                    table.ForeignKey(
                        name: "FK_FranchiseItems_Franchises_FranchiseId",
                        column: x => x.FranchiseId,
                        principalTable: "Franchises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FranchiseItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    RelativePath = table.Column<string>(type: "TEXT", nullable: false),
                    SourceUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsMain = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.CheckConstraint("CK_Images_Kind", "\"Kind\" IN ('Poster','Cover','Still','Photo','Other')");
                    table.CheckConstraint("CK_Images_RelativePath_NotBlank", "length(trim(\"RelativePath\")) > 0");
                    table.CheckConstraint("CK_Images_RelativePath_Relative", "substr(\"RelativePath\", 2, 1) <> ':' AND substr(\"RelativePath\", 1, 1) NOT IN ('\\', '/')");
                    table.ForeignKey(
                        name: "FK_Images_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemAtmospheres",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    AtmosphereId = table.Column<int>(type: "INTEGER", nullable: false),
                    Strength = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAtmospheres", x => new { x.ItemId, x.AtmosphereId });
                    table.CheckConstraint("CK_ItemAtmospheres_Strength", "\"Strength\" BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_ItemAtmospheres_Atmospheres_AtmosphereId",
                        column: x => x.AtmosphereId,
                        principalTable: "Atmospheres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemAtmospheres_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemGenres",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemGenres", x => new { x.ItemId, x.GenreId });
                    table.CheckConstraint("CK_ItemGenres_Position_Positive", "\"Position\" > 0");
                    table.ForeignKey(
                        name: "FK_ItemGenres_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemGenres_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FromItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    ToItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    Why = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemLinks", x => x.Id);
                    table.CheckConstraint("CK_ItemLinks_NotSelf", "\"FromItemId\" <> \"ToItemId\"");
                    table.ForeignKey(
                        name: "FK_ItemLinks_Items_FromItemId",
                        column: x => x.FromItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemLinks_Items_ToItemId",
                        column: x => x.ToItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemLinks_LinkKinds_Kind",
                        column: x => x.Kind,
                        principalTable: "LinkKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemTitles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsRussian = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsOriginal = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTitles", x => x.Id);
                    table.CheckConstraint("CK_ItemTitles_Position_Positive", "\"Position\" > 0");
                    table.CheckConstraint("CK_ItemTitles_Text_NotBlank", "length(trim(\"Text\")) > 0");
                    table.ForeignKey(
                        name: "FK_ItemTitles_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CopyParts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CopyId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: true),
                    Layout = table.Column<string>(type: "TEXT", nullable: false),
                    SizeBytes = table.Column<long>(type: "INTEGER", nullable: true),
                    Sha256 = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CopyParts", x => x.Id);
                    table.CheckConstraint("CK_CopyParts_Layout", "\"Layout\" IN ('File','Folder')");
                    table.CheckConstraint("CK_CopyParts_Position_Positive", "\"Position\" > 0");
                    table.CheckConstraint("CK_CopyParts_Sha256_Hex", "length(\"Sha256\") = 64 AND \"Sha256\" NOT GLOB '*[^0-9a-f]*'");
                    table.CheckConstraint("CK_CopyParts_SizeBytes_Positive", "\"SizeBytes\" > 0");
                    table.ForeignKey(
                        name: "FK_CopyParts_Copies_CopyId",
                        column: x => x.CopyId,
                        principalTable: "Copies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    CopyId = table.Column<int>(type: "INTEGER", nullable: true),
                    Rating = table.Column<int>(type: "INTEGER", nullable: true),
                    Words = table.Column<string>(type: "TEXT", nullable: true),
                    WatchedDay = table.Column<int>(type: "INTEGER", nullable: true),
                    WatchedMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    WatchedYear = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.CheckConstraint("CK_Tickets_Rating", "\"Rating\" BETWEEN 1 AND 10");
                    table.CheckConstraint("CK_Tickets_WatchedDay", "\"WatchedDay\" IS NULL OR (\"WatchedDay\" BETWEEN 1 AND 31 AND (\"WatchedYear\" < 0 OR date(printf('%04d-%02d-%02d', \"WatchedYear\", \"WatchedMonth\", \"WatchedDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"WatchedYear\", \"WatchedMonth\", \"WatchedDay\")))");
                    table.CheckConstraint("CK_Tickets_WatchedDayHasMonth", "\"WatchedDay\" IS NULL OR \"WatchedMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_Tickets_WatchedMonth", "\"WatchedMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_Tickets_WatchedYear", "\"WatchedYear\" BETWEEN -3000 AND 9999");
                    table.ForeignKey(
                        name: "FK_Tickets_Copies_CopyId_ItemId",
                        columns: x => new { x.CopyId, x.ItemId },
                        principalTable: "Copies",
                        principalColumns: new[] { "Id", "ItemId" });
                    table.ForeignKey(
                        name: "FK_Tickets_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CopyPartId = table.Column<int>(type: "INTEGER", nullable: false),
                    DiskId = table.Column<int>(type: "INTEGER", nullable: false),
                    RelativePath = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                    table.CheckConstraint("CK_Files_RelativePath_NotBlank", "length(trim(\"RelativePath\")) > 0");
                    table.CheckConstraint("CK_Files_RelativePath_Relative", "substr(\"RelativePath\", 2, 1) <> ':' AND substr(\"RelativePath\", 1, 1) NOT IN ('\\', '/')");
                    table.ForeignKey(
                        name: "FK_Files_CopyParts_CopyPartId",
                        column: x => x.CopyPartId,
                        principalTable: "CopyParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Files_Disks_DiskId",
                        column: x => x.DiskId,
                        principalTable: "Disks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VideoParts",
                columns: table => new
                {
                    CopyPartId = table.Column<int>(type: "INTEGER", nullable: false),
                    Width = table.Column<int>(type: "INTEGER", nullable: false),
                    Height = table.Column<int>(type: "INTEGER", nullable: false),
                    Codec = table.Column<string>(type: "TEXT", nullable: false),
                    HasHdr10 = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasHdr10Plus = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasHlg = table.Column<bool>(type: "INTEGER", nullable: false),
                    DolbyVision = table.Column<string>(type: "TEXT", nullable: true),
                    BitrateKbps = table.Column<int>(type: "INTEGER", nullable: true),
                    DurationSeconds = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoParts", x => x.CopyPartId);
                    table.CheckConstraint("CK_VideoParts_BitrateKbps_Positive", "\"BitrateKbps\" > 0");
                    table.CheckConstraint("CK_VideoParts_Codec", "\"Codec\" IN ('Hevc','Avc','Av1','Vc1','Mpeg2','Other')");
                    table.CheckConstraint("CK_VideoParts_DolbyVision", "\"DolbyVision\" IN ('Profile5','Profile7Mel','Profile7Fel','Profile8','Unknown')");
                    table.CheckConstraint("CK_VideoParts_DurationSeconds_Positive", "\"DurationSeconds\" > 0");
                    table.CheckConstraint("CK_VideoParts_Hdr10Plus", "\"HasHdr10Plus\" = 0 OR \"HasHdr10\" = 1");
                    table.CheckConstraint("CK_VideoParts_Height_Positive", "\"Height\" > 0");
                    table.CheckConstraint("CK_VideoParts_Width_Positive", "\"Width\" > 0");
                    table.ForeignKey(
                        name: "FK_VideoParts_CopyParts_CopyPartId",
                        column: x => x.CopyPartId,
                        principalTable: "CopyParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TicketCompanions",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "INTEGER", nullable: false),
                    CompanionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketCompanions", x => new { x.TicketId, x.CompanionId });
                    table.ForeignKey(
                        name: "FK_TicketCompanions_Companions_CompanionId",
                        column: x => x.CompanionId,
                        principalTable: "Companions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketCompanions_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FileChecks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FileId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Result = table.Column<string>(type: "TEXT", nullable: false),
                    ActualSha256 = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileChecks", x => x.Id);
                    table.CheckConstraint("CK_FileChecks_ActualSha256_Hex", "length(\"ActualSha256\") = 64 AND \"ActualSha256\" NOT GLOB '*[^0-9a-f]*'");
                    table.CheckConstraint("CK_FileChecks_MismatchHasSha256", "\"Result\" <> 'Mismatch' OR \"ActualSha256\" IS NOT NULL");
                    table.CheckConstraint("CK_FileChecks_Result", "\"Result\" IN ('Ok','Mismatch','Missing','ReadError')");
                    table.ForeignKey(
                        name: "FK_FileChecks_Files_FileId",
                        column: x => x.FileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AudioTracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VideoPartId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    LanguageCode = table.Column<string>(type: "TEXT", nullable: true),
                    Codec = table.Column<string>(type: "TEXT", nullable: false),
                    ObjectAudio = table.Column<string>(type: "TEXT", nullable: true),
                    Channels = table.Column<string>(type: "TEXT", nullable: false),
                    Translation = table.Column<string>(type: "TEXT", nullable: true),
                    TranslatorId = table.Column<int>(type: "INTEGER", nullable: true),
                    BitrateKbps = table.Column<int>(type: "INTEGER", nullable: true),
                    Title = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudioTracks", x => x.Id);
                    table.CheckConstraint("CK_AudioTracks_BitrateKbps_Positive", "\"BitrateKbps\" > 0");
                    table.CheckConstraint("CK_AudioTracks_Channels", "\"Channels\" GLOB '[0-9].[0-9]' OR \"Channels\" GLOB '[0-9][0-9].[0-9]'");
                    table.CheckConstraint("CK_AudioTracks_Codec", "\"Codec\" IN ('TrueHd','DtsHdMa','DtsHdHra','Dts','Eac3','Ac3','Lpcm','Flac','Aac','Opus','Other')");
                    table.CheckConstraint("CK_AudioTracks_ObjectAudio", "\"ObjectAudio\" IN ('Atmos','DtsX')");
                    table.CheckConstraint("CK_AudioTracks_ObjectAudioCodec", "\"ObjectAudio\" IS NULL OR (\"ObjectAudio\" = 'Atmos' AND \"Codec\" IN ('TrueHd','Eac3')) OR (\"ObjectAudio\" = 'DtsX' AND \"Codec\" = 'DtsHdMa')");
                    table.CheckConstraint("CK_AudioTracks_OriginalHasNoTranslator", "\"Translation\" IS NOT 'Original' OR \"TranslatorId\" IS NULL");
                    table.CheckConstraint("CK_AudioTracks_Position_Positive", "\"Position\" > 0");
                    table.CheckConstraint("CK_AudioTracks_Translation", "\"Translation\" IN ('Original','Dub','Mvo','Dvo','Avo','Commentary')");
                    table.ForeignKey(
                        name: "FK_AudioTracks_Languages_LanguageCode",
                        column: x => x.LanguageCode,
                        principalTable: "Languages",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_AudioTracks_Translators_TranslatorId",
                        column: x => x.TranslatorId,
                        principalTable: "Translators",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AudioTracks_VideoParts_VideoPartId",
                        column: x => x.VideoPartId,
                        principalTable: "VideoParts",
                        principalColumn: "CopyPartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubtitleTracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VideoPartId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    LanguageCode = table.Column<string>(type: "TEXT", nullable: true),
                    Format = table.Column<string>(type: "TEXT", nullable: false),
                    IsForced = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsSdh = table.Column<bool>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubtitleTracks", x => x.Id);
                    table.CheckConstraint("CK_SubtitleTracks_Format", "\"Format\" IN ('Pgs','Srt','Ass','VobSub','Other')");
                    table.CheckConstraint("CK_SubtitleTracks_Position_Positive", "\"Position\" > 0");
                    table.ForeignKey(
                        name: "FK_SubtitleTracks_Languages_LanguageCode",
                        column: x => x.LanguageCode,
                        principalTable: "Languages",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_SubtitleTracks_VideoParts_VideoPartId",
                        column: x => x.VideoPartId,
                        principalTable: "VideoParts",
                        principalColumn: "CopyPartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CreditRoles",
                columns: new[] { "Key", "NameEn", "NameRu" },
                values: new object[,]
                {
                    { "actor", "Actor", "Актёр" },
                    { "composer", "Composer", "Композитор" },
                    { "director", "Director", "Режиссёр" },
                    { "producer", "Producer", "Продюсер" },
                    { "writer", "Writer", "Сценарист" }
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "NameEn", "NameRu" },
                values: new object[,]
                {
                    { 1, "Action", "Боевик" },
                    { 2, "Adventure", "Приключения" },
                    { 3, "Sci-Fi", "Фантастика" },
                    { 4, "Fantasy", "Фэнтези" },
                    { 5, "Thriller", "Триллер" },
                    { 6, "Horror", "Ужасы" },
                    { 7, "Mystery", "Детектив" },
                    { 8, "Supernatural", "Мистика" },
                    { 9, "Crime", "Криминал" },
                    { 10, "Drama", "Драма" },
                    { 11, "Comedy", "Комедия" },
                    { 12, "Romance", "Мелодрама" },
                    { 13, "Animation", "Анимация" },
                    { 14, "Family", "Семейный" },
                    { 15, "History", "История" },
                    { 16, "War", "Военный" },
                    { 17, "Biography", "Биография" },
                    { 18, "Documentary", "Документальный" },
                    { 19, "Music", "Музыка" },
                    { 20, "Western", "Вестерн" },
                    { 21, "Peplum", "Пеплум" },
                    { 22, "Dystopia", "Антиутопия" }
                });

            migrationBuilder.InsertData(
                table: "ItemKinds",
                columns: new[] { "Key", "NameEn", "NameRu" },
                values: new object[] { "film", "Film", "Фильм" });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Code", "NameEn", "NameRu" },
                values: new object[,]
                {
                    { "deu", "German", "Немецкий" },
                    { "eng", "English", "Английский" },
                    { "fra", "French", "Французский" },
                    { "ita", "Italian", "Итальянский" },
                    { "jpn", "Japanese", "Японский" },
                    { "kor", "Korean", "Корейский" },
                    { "rus", "Russian", "Русский" },
                    { "spa", "Spanish", "Испанский" },
                    { "ukr", "Ukrainian", "Украинский" },
                    { "zho", "Chinese", "Китайский" }
                });

            migrationBuilder.InsertData(
                table: "LinkKinds",
                columns: new[] { "Key", "NameEn", "NameRu", "ReverseNameEn", "ReverseNameRu" },
                values: new object[,]
                {
                    { "adaptation", "Adaptation of", "Экранизация", "Adapted as", "Экранизировано" },
                    { "atmosphere", "Continues the atmosphere", "Продолжает атмосферу", "Atmosphere continued by", "Его атмосферу продолжает" },
                    { "inspired", "Inspired by", "Вдохновлено", "Inspired", "Вдохновило" },
                    { "remake", "Remake of", "Ремейк", "Remade as", "Переснято" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Atmospheres_NameEn",
                table: "Atmospheres",
                column: "NameEn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Atmospheres_NameRu",
                table: "Atmospheres",
                column: "NameRu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AudioTracks_LanguageCode",
                table: "AudioTracks",
                column: "LanguageCode");

            migrationBuilder.CreateIndex(
                name: "IX_AudioTracks_TranslatorId",
                table: "AudioTracks",
                column: "TranslatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AudioTracks_VideoPartId_Position",
                table: "AudioTracks",
                columns: new[] { "VideoPartId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CollectionNumbers_ItemId",
                table: "CollectionNumbers",
                column: "ItemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companions_Name",
                table: "Companions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Copies_ItemId",
                table: "Copies",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Copies_PublisherId",
                table: "Copies",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_CopyParts_CopyId_Position",
                table: "CopyParts",
                columns: new[] { "CopyId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CopyParts_Sha256",
                table: "CopyParts",
                column: "Sha256");

            migrationBuilder.CreateIndex(
                name: "IX_Credits_ItemId_PersonId_Role",
                table: "Credits",
                columns: new[] { "ItemId", "PersonId", "Role" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Credits_ItemId_Role_Position",
                table: "Credits",
                columns: new[] { "ItemId", "Role", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Credits_PersonId",
                table: "Credits",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Credits_Role",
                table: "Credits",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Disks_Number_Twin",
                table: "Disks",
                columns: new[] { "Number", "Twin" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Disks_VolumeSerial",
                table: "Disks",
                column: "VolumeSerial",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileChecks_FileId_CheckedAt",
                table: "FileChecks",
                columns: new[] { "FileId", "CheckedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Files_CopyPartId_DiskId",
                table: "Files",
                columns: new[] { "CopyPartId", "DiskId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_DiskId_RelativePath",
                table: "Files",
                columns: new[] { "DiskId", "RelativePath" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Films_ImdbId",
                table: "Films",
                column: "ImdbId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Films_ItemId_Kind",
                table: "Films",
                columns: new[] { "ItemId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseItems_FranchiseId_Position",
                table: "FranchiseItems",
                columns: new[] { "FranchiseId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseItems_ItemId",
                table: "FranchiseItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Franchises_NameRu",
                table: "Franchises",
                column: "NameRu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Genres_NameEn",
                table: "Genres",
                column: "NameEn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Genres_NameRu",
                table: "Genres",
                column: "NameRu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Images_ItemId",
                table: "Images",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_ItemId_Main",
                table: "Images",
                column: "ItemId",
                unique: true,
                filter: "\"IsMain\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Images_RelativePath",
                table: "Images",
                column: "RelativePath",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemAtmospheres_AtmosphereId",
                table: "ItemAtmospheres",
                column: "AtmosphereId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemGenres_GenreId",
                table: "ItemGenres",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemGenres_ItemId_Position",
                table: "ItemGenres",
                columns: new[] { "ItemId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemLinks_FromItemId_ToItemId_Kind",
                table: "ItemLinks",
                columns: new[] { "FromItemId", "ToItemId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemLinks_Kind",
                table: "ItemLinks",
                column: "Kind");

            migrationBuilder.CreateIndex(
                name: "IX_ItemLinks_ToItemId",
                table: "ItemLinks",
                column: "ToItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_Kind",
                table: "Items",
                column: "Kind");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTitles_ItemId_Original",
                table: "ItemTitles",
                column: "ItemId",
                unique: true,
                filter: "\"IsOriginal\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTitles_ItemId_Position",
                table: "ItemTitles",
                columns: new[] { "ItemId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemTitles_ItemId_Russian",
                table: "ItemTitles",
                column: "ItemId",
                unique: true,
                filter: "\"IsRussian\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTitles_ItemId_Text",
                table: "ItemTitles",
                columns: new[] { "ItemId", "Text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemTitles_Text",
                table: "ItemTitles",
                column: "Text");

            migrationBuilder.CreateIndex(
                name: "IX_People_NameOriginal",
                table: "People",
                column: "NameOriginal");

            migrationBuilder.CreateIndex(
                name: "IX_People_NameRu",
                table: "People",
                column: "NameRu");

            migrationBuilder.CreateIndex(
                name: "IX_Publishers_Name",
                table: "Publishers",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubtitleTracks_LanguageCode",
                table: "SubtitleTracks",
                column: "LanguageCode");

            migrationBuilder.CreateIndex(
                name: "IX_SubtitleTracks_VideoPartId_Position",
                table: "SubtitleTracks",
                columns: new[] { "VideoPartId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketCompanions_CompanionId",
                table: "TicketCompanions",
                column: "CompanionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CopyId_ItemId",
                table: "Tickets",
                columns: new[] { "CopyId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ItemId",
                table: "Tickets",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Translators_Name",
                table: "Translators",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudioTracks");

            migrationBuilder.DropTable(
                name: "CollectionNumbers");

            migrationBuilder.DropTable(
                name: "Credits");

            migrationBuilder.DropTable(
                name: "FileChecks");

            migrationBuilder.DropTable(
                name: "Films");

            migrationBuilder.DropTable(
                name: "FranchiseItems");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "ItemAtmospheres");

            migrationBuilder.DropTable(
                name: "ItemGenres");

            migrationBuilder.DropTable(
                name: "ItemLinks");

            migrationBuilder.DropTable(
                name: "ItemTitles");

            migrationBuilder.DropTable(
                name: "SubtitleTracks");

            migrationBuilder.DropTable(
                name: "TicketCompanions");

            migrationBuilder.DropTable(
                name: "Translators");

            migrationBuilder.DropTable(
                name: "CreditRoles");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "Franchises");

            migrationBuilder.DropTable(
                name: "Atmospheres");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "LinkKinds");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "VideoParts");

            migrationBuilder.DropTable(
                name: "Companions");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Disks");

            migrationBuilder.DropTable(
                name: "CopyParts");

            migrationBuilder.DropTable(
                name: "Copies");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropTable(
                name: "ItemKinds");
        }
    }
}
