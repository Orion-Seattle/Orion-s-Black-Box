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
                name: "Changes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    OtherSubjectId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Action = table.Column<string>(type: "TEXT", nullable: false),
                    TableName = table.Column<string>(type: "TEXT", nullable: false),
                    RowId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Changes", x => x.Id);
                    table.CheckConstraint("CK_Changes_Action", "\"Action\" IN ('Created','Updated','Deleted','Trashed','Restored','Purged')");
                    table.CheckConstraint("CK_Changes_TableName_NotBlank", "length(trim(\"TableName\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Disks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    VolumeSerial = table.Column<string>(type: "TEXT", nullable: true),
                    CapacityBytes = table.Column<long>(type: "INTEGER", nullable: true),
                    PurchasedOn = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disks", x => x.Id);
                    table.CheckConstraint("CK_Disks_CapacityBytes_Positive", "\"CapacityBytes\" > 0");
                    table.CheckConstraint("CK_Disks_Name_NotBlank", "length(trim(\"Name\")) > 0");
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
                    NameEn = table.Column<string>(type: "TEXT", nullable: true),
                    ReverseNameRu = table.Column<string>(type: "TEXT", nullable: true),
                    ReverseNameEn = table.Column<string>(type: "TEXT", nullable: true),
                    IsCustom = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkKinds", x => x.Key);
                    table.CheckConstraint("CK_LinkKinds_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_NameEnRequired", "\"IsCustom\" = 1 OR \"NameEn\" IS NOT NULL");
                    table.CheckConstraint("CK_LinkKinds_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameEn_NotBlank", "length(trim(\"ReverseNameEn\")) > 0");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameEnHasRu", "\"ReverseNameEn\" IS NULL OR \"ReverseNameRu\" IS NOT NULL");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameEnRequired", "\"IsCustom\" = 1 OR \"ReverseNameRu\" IS NULL OR \"ReverseNameEn\" IS NOT NULL");
                    table.CheckConstraint("CK_LinkKinds_ReverseNameRu_NotBlank", "length(trim(\"ReverseNameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "SubjectKinds",
                columns: table => new
                {
                    Key = table.Column<string>(type: "TEXT", nullable: false),
                    NameRu = table.Column<string>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false),
                    IsWork = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectKinds", x => x.Key);
                    table.UniqueConstraint("AK_SubjectKinds_Key_IsWork", x => new { x.Key, x.IsWork });
                    table.CheckConstraint("CK_SubjectKinds_NameEn_NotBlank", "length(trim(\"NameEn\")) > 0");
                    table.CheckConstraint("CK_SubjectKinds_NameRu_NotBlank", "length(trim(\"NameRu\")) > 0");
                });

            migrationBuilder.CreateTable(
                name: "ChangeFields",
                columns: table => new
                {
                    ChangeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    OldValue = table.Column<string>(type: "TEXT", nullable: true),
                    NewValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeFields", x => new { x.ChangeId, x.Name });
                    table.CheckConstraint("CK_ChangeFields_Differs", "\"OldValue\" IS NOT \"NewValue\"");
                    table.CheckConstraint("CK_ChangeFields_Name_NotBlank", "length(trim(\"Name\")) > 0");
                    table.ForeignKey(
                        name: "FK_ChangeFields_Changes_ChangeId",
                        column: x => x.ChangeId,
                        principalTable: "Changes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LinkRules",
                columns: table => new
                {
                    LinkKind = table.Column<string>(type: "TEXT", nullable: false),
                    FromKind = table.Column<string>(type: "TEXT", nullable: false),
                    ToKind = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkRules", x => new { x.LinkKind, x.FromKind, x.ToKind });
                    table.ForeignKey(
                        name: "FK_LinkRules_LinkKinds_LinkKind",
                        column: x => x.LinkKind,
                        principalTable: "LinkKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LinkRules_SubjectKinds_FromKind",
                        column: x => x.FromKind,
                        principalTable: "SubjectKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LinkRules_SubjectKinds_ToKind",
                        column: x => x.ToKind,
                        principalTable: "SubjectKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                    table.UniqueConstraint("AK_Subjects_Id_Kind", x => new { x.Id, x.Kind });
                    table.ForeignKey(
                        name: "FK_Subjects_SubjectKinds_Kind",
                        column: x => x.Kind,
                        principalTable: "SubjectKinds",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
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
                        name: "FK_Images_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Impressions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WrittenOn = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Text = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Impressions", x => x.Id);
                    table.CheckConstraint("CK_Impressions_Text_NotBlank", "length(trim(\"Text\")) > 0");
                    table.ForeignKey(
                        name: "FK_Impressions_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Links",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FromId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FromKind = table.Column<string>(type: "TEXT", nullable: false),
                    ToId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ToKind = table.Column<string>(type: "TEXT", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: true),
                    Strength = table.Column<int>(type: "INTEGER", nullable: true),
                    Note = table.Column<string>(type: "TEXT", nullable: true),
                    EndedDay = table.Column<int>(type: "INTEGER", nullable: true),
                    EndedMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    EndedYear = table.Column<int>(type: "INTEGER", nullable: true),
                    StartedDay = table.Column<int>(type: "INTEGER", nullable: true),
                    StartedMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    StartedYear = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Links", x => x.Id);
                    table.UniqueConstraint("AK_Links_Id_Kind", x => new { x.Id, x.Kind });
                    table.CheckConstraint("CK_Links_EndedDay", "\"EndedDay\" IS NULL OR (\"EndedDay\" BETWEEN 1 AND 31 AND (\"EndedYear\" < 0 OR date(printf('%04d-%02d-%02d', \"EndedYear\", \"EndedMonth\", \"EndedDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"EndedYear\", \"EndedMonth\", \"EndedDay\")))");
                    table.CheckConstraint("CK_Links_EndedDayHasMonth", "\"EndedDay\" IS NULL OR \"EndedMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_Links_EndedMonth", "\"EndedMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_Links_EndedMonthHasYear", "\"EndedMonth\" IS NULL OR \"EndedYear\" IS NOT NULL");
                    table.CheckConstraint("CK_Links_EndedYear", "\"EndedYear\" BETWEEN -3000 AND 9999 AND \"EndedYear\" <> 0");
                    table.CheckConstraint("CK_Links_NotSelf", "\"FromId\" <> \"ToId\"");
                    table.CheckConstraint("CK_Links_Position_Positive", "\"Position\" > 0");
                    table.CheckConstraint("CK_Links_StartedDay", "\"StartedDay\" IS NULL OR (\"StartedDay\" BETWEEN 1 AND 31 AND (\"StartedYear\" < 0 OR date(printf('%04d-%02d-%02d', \"StartedYear\", \"StartedMonth\", \"StartedDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"StartedYear\", \"StartedMonth\", \"StartedDay\")))");
                    table.CheckConstraint("CK_Links_StartedDayHasMonth", "\"StartedDay\" IS NULL OR \"StartedMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_Links_StartedMonth", "\"StartedMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_Links_StartedMonthHasYear", "\"StartedMonth\" IS NULL OR \"StartedYear\" IS NOT NULL");
                    table.CheckConstraint("CK_Links_StartedYear", "\"StartedYear\" BETWEEN -3000 AND 9999 AND \"StartedYear\" <> 0");
                    table.CheckConstraint("CK_Links_Strength", "\"Strength\" BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Links_LinkRules_Kind_FromKind_ToKind",
                        columns: x => new { x.Kind, x.FromKind, x.ToKind },
                        principalTable: "LinkRules",
                        principalColumns: new[] { "LinkKind", "FromKind", "ToKind" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Links_Subjects_FromId_FromKind",
                        columns: x => new { x.FromId, x.FromKind },
                        principalTable: "Subjects",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Links_Subjects_ToId_ToKind",
                        columns: x => new { x.ToId, x.ToKind },
                        principalTable: "Subjects",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    BornDay = table.Column<int>(type: "INTEGER", nullable: true),
                    BornMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    BornYear = table.Column<int>(type: "INTEGER", nullable: true),
                    DiedDay = table.Column<int>(type: "INTEGER", nullable: true),
                    DiedMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    DiedYear = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.SubjectId);
                    table.CheckConstraint("CK_People_BornDay", "\"BornDay\" IS NULL OR (\"BornDay\" BETWEEN 1 AND 31 AND (\"BornYear\" < 0 OR date(printf('%04d-%02d-%02d', \"BornYear\", \"BornMonth\", \"BornDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"BornYear\", \"BornMonth\", \"BornDay\")))");
                    table.CheckConstraint("CK_People_BornDayHasMonth", "\"BornDay\" IS NULL OR \"BornMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_People_BornMonth", "\"BornMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_People_BornMonthHasYear", "\"BornMonth\" IS NULL OR \"BornYear\" IS NOT NULL");
                    table.CheckConstraint("CK_People_BornYear", "\"BornYear\" BETWEEN -3000 AND 9999 AND \"BornYear\" <> 0");
                    table.CheckConstraint("CK_People_DiedDay", "\"DiedDay\" IS NULL OR (\"DiedDay\" BETWEEN 1 AND 31 AND (\"DiedYear\" < 0 OR date(printf('%04d-%02d-%02d', \"DiedYear\", \"DiedMonth\", \"DiedDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"DiedYear\", \"DiedMonth\", \"DiedDay\")))");
                    table.CheckConstraint("CK_People_DiedDayHasMonth", "\"DiedDay\" IS NULL OR \"DiedMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_People_DiedMonth", "\"DiedMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_People_DiedMonthHasYear", "\"DiedMonth\" IS NULL OR \"DiedYear\" IS NOT NULL");
                    table.CheckConstraint("CK_People_DiedYear", "\"DiedYear\" BETWEEN -3000 AND 9999 AND \"DiedYear\" <> 0");
                    table.CheckConstraint("CK_People_Kind", "\"Kind\" = 'person'");
                    table.ForeignKey(
                        name: "FK_People_Subjects_SubjectId_Kind",
                        columns: x => new { x.SubjectId, x.Kind },
                        principalTable: "Subjects",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Titles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsRussian = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsOriginal = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Titles", x => x.Id);
                    table.CheckConstraint("CK_Titles_Position_Positive", "\"Position\" > 0");
                    table.CheckConstraint("CK_Titles_Text_NotBlank", "length(trim(\"Text\")) > 0");
                    table.ForeignKey(
                        name: "FK_Titles_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Works",
                columns: table => new
                {
                    SubjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", nullable: false),
                    IsWork = table.Column<bool>(type: "INTEGER", nullable: false),
                    WhyHere = table.Column<string>(type: "TEXT", nullable: true),
                    WishNote = table.Column<string>(type: "TEXT", nullable: true),
                    ReleaseDay = table.Column<int>(type: "INTEGER", nullable: true),
                    ReleaseMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Works", x => x.SubjectId);
                    table.CheckConstraint("CK_Works_IsWork", "\"IsWork\" = 1");
                    table.CheckConstraint("CK_Works_ReleaseDay", "\"ReleaseDay\" IS NULL OR (\"ReleaseDay\" BETWEEN 1 AND 31 AND (\"ReleaseYear\" < 0 OR date(printf('%04d-%02d-%02d', \"ReleaseYear\", \"ReleaseMonth\", \"ReleaseDay\"), '+0 days') IS printf('%04d-%02d-%02d', \"ReleaseYear\", \"ReleaseMonth\", \"ReleaseDay\")))");
                    table.CheckConstraint("CK_Works_ReleaseDayHasMonth", "\"ReleaseDay\" IS NULL OR \"ReleaseMonth\" IS NOT NULL");
                    table.CheckConstraint("CK_Works_ReleaseMonth", "\"ReleaseMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_Works_ReleaseMonthHasYear", "\"ReleaseMonth\" IS NULL OR \"ReleaseYear\" IS NOT NULL");
                    table.CheckConstraint("CK_Works_ReleaseYear", "\"ReleaseYear\" BETWEEN -3000 AND 9999 AND \"ReleaseYear\" <> 0");
                    table.ForeignKey(
                        name: "FK_Works_SubjectKinds_Kind_IsWork",
                        columns: x => new { x.Kind, x.IsWork },
                        principalTable: "SubjectKinds",
                        principalColumns: new[] { "Key", "IsWork" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Works_Subjects_SubjectId_Kind",
                        columns: x => new { x.SubjectId, x.Kind },
                        principalTable: "Subjects",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CastRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LinkId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LinkKind = table.Column<string>(type: "TEXT", nullable: false),
                    CharacterName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastRoles", x => x.Id);
                    table.CheckConstraint("CK_CastRoles_CharacterName_NotBlank", "length(trim(\"CharacterName\")) > 0");
                    table.CheckConstraint("CK_CastRoles_LinkKind", "\"LinkKind\" = 'actor'");
                    table.ForeignKey(
                        name: "FK_CastRoles_Links_LinkId_LinkKind",
                        columns: x => new { x.LinkId, x.LinkKind },
                        principalTable: "Links",
                        principalColumns: new[] { "Id", "Kind" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Copies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    WorkId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Class = table.Column<string>(type: "TEXT", nullable: true),
                    Edition = table.Column<string>(type: "TEXT", nullable: true),
                    PublisherId = table.Column<Guid>(type: "TEXT", nullable: true),
                    SourceText = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Copies", x => x.Id);
                    table.CheckConstraint("CK_Copies_Class", "\"Class\" IN ('MasterGrade','UltraFidelity','Standard')");
                    table.ForeignKey(
                        name: "FK_Copies_Subjects_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Copies_Works_WorkId",
                        column: x => x.WorkId,
                        principalTable: "Works",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CopyParts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CopyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    Layout = table.Column<string>(type: "TEXT", nullable: false),
                    EntryPath = table.Column<string>(type: "TEXT", nullable: true),
                    SizeBytes = table.Column<long>(type: "INTEGER", nullable: true),
                    Sha256 = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CopyParts", x => x.Id);
                    table.CheckConstraint("CK_CopyParts_EntryPath_NotBlank", "length(trim(\"EntryPath\")) > 0");
                    table.CheckConstraint("CK_CopyParts_EntryPath_Relative", "substr(\"EntryPath\", 2, 1) <> ':' AND substr(\"EntryPath\", 1, 1) NOT IN ('\\', '/')");
                    table.CheckConstraint("CK_CopyParts_EntryPathInFolder", "\"EntryPath\" IS NULL OR \"Layout\" = 'Folder'");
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
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CopyPartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DiskId = table.Column<Guid>(type: "TEXT", nullable: false),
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
                name: "PartContents",
                columns: table => new
                {
                    CopyPartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WorkId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartContents", x => new { x.CopyPartId, x.WorkId });
                    table.CheckConstraint("CK_PartContents_Position_Positive", "\"Position\" > 0");
                    table.ForeignKey(
                        name: "FK_PartContents_CopyParts_CopyPartId",
                        column: x => x.CopyPartId,
                        principalTable: "CopyParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartContents_Works_WorkId",
                        column: x => x.WorkId,
                        principalTable: "Works",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VideoParts",
                columns: table => new
                {
                    CopyPartId = table.Column<Guid>(type: "TEXT", nullable: false),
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
                name: "FileChecks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FileId = table.Column<Guid>(type: "TEXT", nullable: false),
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
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VideoPartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    LanguageCode = table.Column<string>(type: "TEXT", nullable: true),
                    Codec = table.Column<string>(type: "TEXT", nullable: false),
                    ObjectAudio = table.Column<string>(type: "TEXT", nullable: true),
                    Channels = table.Column<string>(type: "TEXT", nullable: false),
                    Translation = table.Column<string>(type: "TEXT", nullable: true),
                    TranslatorId = table.Column<Guid>(type: "TEXT", nullable: true),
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
                        name: "FK_AudioTracks_Subjects_TranslatorId",
                        column: x => x.TranslatorId,
                        principalTable: "Subjects",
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
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VideoPartId = table.Column<Guid>(type: "TEXT", nullable: false),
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
                columns: new[] { "Key", "IsCustom", "NameEn", "NameRu", "ReverseNameEn", "ReverseNameRu" },
                values: new object[,]
                {
                    { "actor", false, "Cast", "В ролях", "Appeared in", "Снимался в" },
                    { "atmosphere", false, "Atmosphere", "Атмосфера", "With this atmosphere", "С этой атмосферой" },
                    { "composer", false, "Music by", "Музыка", "Composed for", "Написал музыку" },
                    { "director", false, "Director", "Режиссёр", "Directed", "Поставил" },
                    { "genre", false, "Genre", "Жанр", "In this genre", "В этом жанре" },
                    { "includes", false, "Includes", "Включает", "Part of", "Входит в" },
                    { "inspired", false, "Inspired by", "Вдохновлено", "Inspired", "Вдохновило" },
                    { "member", false, "Member", "Участник", "Member of", "Состоит в" },
                    { "producer", false, "Producer", "Продюсер", "Produced", "Продюсировал" },
                    { "remake", false, "Remake of", "Ремейк", "Remade as", "Переснято" },
                    { "same_mood", false, "Same feeling", "То же чувство", null, null },
                    { "writer", false, "Written by", "Сценарий", "Wrote", "Написал сценарий" }
                });

            migrationBuilder.InsertData(
                table: "SubjectKinds",
                columns: new[] { "Key", "IsWork", "NameEn", "NameRu" },
                values: new object[,]
                {
                    { "atmosphere", false, "Atmosphere", "Атмосфера" },
                    { "company", false, "Company", "Компания" },
                    { "film", true, "Film", "Фильм" },
                    { "franchise", false, "Franchise", "Франшиза" },
                    { "genre", false, "Genre", "Жанр" },
                    { "group", false, "Group", "Группа" },
                    { "person", false, "Person", "Человек" }
                });

            migrationBuilder.InsertData(
                table: "LinkRules",
                columns: new[] { "FromKind", "LinkKind", "ToKind" },
                values: new object[,]
                {
                    { "film", "actor", "person" },
                    { "company", "atmosphere", "atmosphere" },
                    { "film", "atmosphere", "atmosphere" },
                    { "franchise", "atmosphere", "atmosphere" },
                    { "group", "atmosphere", "atmosphere" },
                    { "person", "atmosphere", "atmosphere" },
                    { "film", "composer", "group" },
                    { "film", "composer", "person" },
                    { "film", "director", "person" },
                    { "company", "genre", "genre" },
                    { "film", "genre", "genre" },
                    { "franchise", "genre", "genre" },
                    { "group", "genre", "genre" },
                    { "person", "genre", "genre" },
                    { "franchise", "includes", "film" },
                    { "franchise", "includes", "franchise" },
                    { "company", "inspired", "company" },
                    { "company", "inspired", "film" },
                    { "company", "inspired", "franchise" },
                    { "company", "inspired", "group" },
                    { "company", "inspired", "person" },
                    { "film", "inspired", "company" },
                    { "film", "inspired", "film" },
                    { "film", "inspired", "franchise" },
                    { "film", "inspired", "group" },
                    { "film", "inspired", "person" },
                    { "franchise", "inspired", "company" },
                    { "franchise", "inspired", "film" },
                    { "franchise", "inspired", "franchise" },
                    { "franchise", "inspired", "group" },
                    { "franchise", "inspired", "person" },
                    { "group", "inspired", "company" },
                    { "group", "inspired", "film" },
                    { "group", "inspired", "franchise" },
                    { "group", "inspired", "group" },
                    { "group", "inspired", "person" },
                    { "person", "inspired", "company" },
                    { "person", "inspired", "film" },
                    { "person", "inspired", "franchise" },
                    { "person", "inspired", "group" },
                    { "person", "inspired", "person" },
                    { "group", "member", "person" },
                    { "film", "producer", "person" },
                    { "film", "remake", "film" },
                    { "company", "same_mood", "company" },
                    { "company", "same_mood", "film" },
                    { "company", "same_mood", "franchise" },
                    { "company", "same_mood", "group" },
                    { "company", "same_mood", "person" },
                    { "film", "same_mood", "company" },
                    { "film", "same_mood", "film" },
                    { "film", "same_mood", "franchise" },
                    { "film", "same_mood", "group" },
                    { "film", "same_mood", "person" },
                    { "franchise", "same_mood", "company" },
                    { "franchise", "same_mood", "film" },
                    { "franchise", "same_mood", "franchise" },
                    { "franchise", "same_mood", "group" },
                    { "franchise", "same_mood", "person" },
                    { "group", "same_mood", "company" },
                    { "group", "same_mood", "film" },
                    { "group", "same_mood", "franchise" },
                    { "group", "same_mood", "group" },
                    { "group", "same_mood", "person" },
                    { "person", "same_mood", "company" },
                    { "person", "same_mood", "film" },
                    { "person", "same_mood", "franchise" },
                    { "person", "same_mood", "group" },
                    { "person", "same_mood", "person" },
                    { "film", "writer", "person" }
                });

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
                name: "IX_CastRoles_LinkId_CharacterName",
                table: "CastRoles",
                columns: new[] { "LinkId", "CharacterName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CastRoles_LinkId_LinkKind",
                table: "CastRoles",
                columns: new[] { "LinkId", "LinkKind" });

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ChangedAt",
                table: "Changes",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_OtherSubjectId_ChangedAt",
                table: "Changes",
                columns: new[] { "OtherSubjectId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Changes_SubjectId_ChangedAt",
                table: "Changes",
                columns: new[] { "SubjectId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Copies_PublisherId",
                table: "Copies",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_Copies_WorkId",
                table: "Copies",
                column: "WorkId");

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
                name: "IX_Disks_Name",
                table: "Disks",
                column: "Name",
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
                name: "IX_Images_RelativePath",
                table: "Images",
                column: "RelativePath",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Images_SubjectId",
                table: "Images",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_SubjectId_Main",
                table: "Images",
                column: "SubjectId",
                unique: true,
                filter: "\"IsMain\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Impressions_SubjectId",
                table: "Impressions",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkRules_FromKind",
                table: "LinkRules",
                column: "FromKind");

            migrationBuilder.CreateIndex(
                name: "IX_LinkRules_ToKind",
                table: "LinkRules",
                column: "ToKind");

            migrationBuilder.CreateIndex(
                name: "IX_Links_FromId_FromKind",
                table: "Links",
                columns: new[] { "FromId", "FromKind" });

            migrationBuilder.CreateIndex(
                name: "IX_Links_FromId_Kind_Position",
                table: "Links",
                columns: new[] { "FromId", "Kind", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Links_FromId_ToId_Kind",
                table: "Links",
                columns: new[] { "FromId", "ToId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Links_Kind_FromKind_ToKind",
                table: "Links",
                columns: new[] { "Kind", "FromKind", "ToKind" });

            migrationBuilder.CreateIndex(
                name: "IX_Links_ToId_ToKind",
                table: "Links",
                columns: new[] { "ToId", "ToKind" });

            migrationBuilder.CreateIndex(
                name: "IX_PartContents_CopyPartId_Position",
                table: "PartContents",
                columns: new[] { "CopyPartId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartContents_WorkId",
                table: "PartContents",
                column: "WorkId");

            migrationBuilder.CreateIndex(
                name: "IX_People_SubjectId_Kind",
                table: "People",
                columns: new[] { "SubjectId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_Kind",
                table: "Subjects",
                column: "Kind");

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
                name: "IX_Titles_SubjectId_Original",
                table: "Titles",
                column: "SubjectId",
                unique: true,
                filter: "\"IsOriginal\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Titles_SubjectId_Position",
                table: "Titles",
                columns: new[] { "SubjectId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Titles_SubjectId_Russian",
                table: "Titles",
                column: "SubjectId",
                unique: true,
                filter: "\"IsRussian\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Titles_SubjectId_Text",
                table: "Titles",
                columns: new[] { "SubjectId", "Text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Titles_Text",
                table: "Titles",
                column: "Text");

            migrationBuilder.CreateIndex(
                name: "IX_Works_Kind_IsWork",
                table: "Works",
                columns: new[] { "Kind", "IsWork" });

            migrationBuilder.CreateIndex(
                name: "IX_Works_SubjectId_Kind",
                table: "Works",
                columns: new[] { "SubjectId", "Kind" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudioTracks");

            migrationBuilder.DropTable(
                name: "CastRoles");

            migrationBuilder.DropTable(
                name: "ChangeFields");

            migrationBuilder.DropTable(
                name: "FileChecks");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Impressions");

            migrationBuilder.DropTable(
                name: "PartContents");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "SubtitleTracks");

            migrationBuilder.DropTable(
                name: "Titles");

            migrationBuilder.DropTable(
                name: "Links");

            migrationBuilder.DropTable(
                name: "Changes");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "VideoParts");

            migrationBuilder.DropTable(
                name: "LinkRules");

            migrationBuilder.DropTable(
                name: "Disks");

            migrationBuilder.DropTable(
                name: "CopyParts");

            migrationBuilder.DropTable(
                name: "LinkKinds");

            migrationBuilder.DropTable(
                name: "Copies");

            migrationBuilder.DropTable(
                name: "Works");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "SubjectKinds");
        }
    }
}
