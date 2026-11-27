using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace safeusa.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updatedatabe1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YearFrom",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "YearTo",
                table: "recalls");

            migrationBuilder.RenameColumn(
                name: "Model",
                table: "recalls",
                newName: "RawJson");

            migrationBuilder.RenameColumn(
                name: "Brand",
                table: "recalls",
                newName: "Hazard");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "recalls",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SourceUrl",
                table: "recalls",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "RecallDate",
                table: "recalls",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalId",
                table: "recalls",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "recalls",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ConsumerAction",
                table: "recalls",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentHash",
                table: "recalls",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DistributionStates",
                table: "recalls",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstSeenAt",
                table: "recalls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "recalls",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncedAt",
                table: "recalls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ManufacturerName",
                table: "recalls",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                table: "recalls",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateOnly>(
                name: "PublishedDate",
                table: "recalls",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RiskLevel",
                table: "recalls",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "SourceUpdatedAt",
                table: "recalls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "recalls",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "MatchedAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "FixNote",
                table: "recallMatches",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FixedOn",
                table: "recallMatches",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsConfirmed",
                table: "recallMatches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MatchedBy",
                table: "recallMatches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotifiedAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                table: "recallMatches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "RecallProductId",
                table: "recallMatches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RemindAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResolutionStatus",
                table: "recallMatches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SeenAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vin",
                table: "items",
                type: "nchar(17)",
                fixedLength: true,
                maxLength: 17,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Upc",
                table: "items",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "items",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Brand",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "AddedAt",
                table: "items",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "BrandNormalized",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCheckedAt",
                table: "items",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ManufactureDate",
                table: "items",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelNormalized",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelNumber",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                table: "items",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "RemovedAt",
                table: "items",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SerialNumber",
                table: "items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RecallProduct",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecallId = table.Column<int>(type: "int", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BrandNormalized = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModelNormalized = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    YearFrom = table.Column<int>(type: "int", nullable: true),
                    YearTo = table.Column<int>(type: "int", nullable: true),
                    ModelNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Upc = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    ManufacturedFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ManufacturedTo = table.Column<DateOnly>(type: "date", nullable: true),
                    LotCodes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecallProduct", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecallProduct_recalls_RecallId",
                        column: x => x.RecallId,
                        principalTable: "recalls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_recalls_Category_RecallDate",
                table: "recalls",
                columns: new[] { "Category", "RecallDate" });

            migrationBuilder.CreateIndex(
                name: "IX_recalls_PublicId",
                table: "recalls",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recalls_RecallDate",
                table: "recalls",
                column: "RecallDate");

            migrationBuilder.CreateIndex(
                name: "IX_recalls_Source_ExternalId",
                table: "recalls",
                columns: new[] { "Source", "ExternalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_ItemId_RecallId",
                table: "recallMatches",
                columns: new[] { "ItemId", "RecallId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_PublicId",
                table: "recallMatches",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_RecallId",
                table: "recallMatches",
                column: "RecallId");

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_RecallProductId",
                table: "recallMatches",
                column: "RecallProductId");

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_RemindAt",
                table: "recallMatches",
                column: "RemindAt");

            migrationBuilder.CreateIndex(
                name: "IX_recallMatches_Status_NotifiedAt",
                table: "recallMatches",
                columns: new[] { "Status", "NotifiedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_items_BrandNormalized_ModelNormalized_Year",
                table: "items",
                columns: new[] { "BrandNormalized", "ModelNormalized", "Year" });

            migrationBuilder.CreateIndex(
                name: "IX_items_ModelNumber",
                table: "items",
                column: "ModelNumber");

            migrationBuilder.CreateIndex(
                name: "IX_items_PublicId",
                table: "items",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_items_Upc",
                table: "items",
                column: "Upc");

            migrationBuilder.CreateIndex(
                name: "IX_items_UserId",
                table: "items",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_items_Vin",
                table: "items",
                column: "Vin");

            migrationBuilder.CreateIndex(
                name: "IX_RecallProduct_BrandNormalized_ModelNormalized",
                table: "RecallProduct",
                columns: new[] { "BrandNormalized", "ModelNormalized" });

            migrationBuilder.CreateIndex(
                name: "IX_RecallProduct_ModelNumber",
                table: "RecallProduct",
                column: "ModelNumber");

            migrationBuilder.CreateIndex(
                name: "IX_RecallProduct_RecallId",
                table: "RecallProduct",
                column: "RecallId");

            migrationBuilder.CreateIndex(
                name: "IX_RecallProduct_Upc",
                table: "RecallProduct",
                column: "Upc");

            migrationBuilder.AddForeignKey(
                name: "FK_recallMatches_RecallProduct_RecallProductId",
                table: "recallMatches",
                column: "RecallProductId",
                principalTable: "RecallProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_recallMatches_items_ItemId",
                table: "recallMatches",
                column: "ItemId",
                principalTable: "items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_recallMatches_recalls_RecallId",
                table: "recallMatches",
                column: "RecallId",
                principalTable: "recalls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_recallMatches_RecallProduct_RecallProductId",
                table: "recallMatches");

            migrationBuilder.DropForeignKey(
                name: "FK_recallMatches_items_ItemId",
                table: "recallMatches");

            migrationBuilder.DropForeignKey(
                name: "FK_recallMatches_recalls_RecallId",
                table: "recallMatches");

            migrationBuilder.DropTable(
                name: "RecallProduct");

            migrationBuilder.DropIndex(
                name: "IX_recalls_Category_RecallDate",
                table: "recalls");

            migrationBuilder.DropIndex(
                name: "IX_recalls_PublicId",
                table: "recalls");

            migrationBuilder.DropIndex(
                name: "IX_recalls_RecallDate",
                table: "recalls");

            migrationBuilder.DropIndex(
                name: "IX_recalls_Source_ExternalId",
                table: "recalls");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_ItemId_RecallId",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_PublicId",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_RecallId",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_RecallProductId",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_RemindAt",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_recallMatches_Status_NotifiedAt",
                table: "recallMatches");

            migrationBuilder.DropIndex(
                name: "IX_items_BrandNormalized_ModelNormalized_Year",
                table: "items");

            migrationBuilder.DropIndex(
                name: "IX_items_ModelNumber",
                table: "items");

            migrationBuilder.DropIndex(
                name: "IX_items_PublicId",
                table: "items");

            migrationBuilder.DropIndex(
                name: "IX_items_Upc",
                table: "items");

            migrationBuilder.DropIndex(
                name: "IX_items_UserId",
                table: "items");

            migrationBuilder.DropIndex(
                name: "IX_items_Vin",
                table: "items");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "ConsumerAction",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "ContentHash",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "DistributionStates",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "FirstSeenAt",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "LastSyncedAt",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "ManufacturerName",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "PublishedDate",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "RiskLevel",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "SourceUpdatedAt",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "recalls");

            migrationBuilder.DropColumn(
                name: "FixNote",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "FixedOn",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "IsConfirmed",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "MatchedBy",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "NotifiedAt",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "RecallProductId",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "RemindAt",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "ResolutionStatus",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "ResolvedAt",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "SeenAt",
                table: "recallMatches");

            migrationBuilder.DropColumn(
                name: "BrandNormalized",
                table: "items");

            migrationBuilder.DropColumn(
                name: "LastCheckedAt",
                table: "items");

            migrationBuilder.DropColumn(
                name: "ManufactureDate",
                table: "items");

            migrationBuilder.DropColumn(
                name: "ModelNormalized",
                table: "items");

            migrationBuilder.DropColumn(
                name: "ModelNumber",
                table: "items");

            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "items");

            migrationBuilder.DropColumn(
                name: "RemovedAt",
                table: "items");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                table: "items");

            migrationBuilder.RenameColumn(
                name: "RawJson",
                table: "recalls",
                newName: "Model");

            migrationBuilder.RenameColumn(
                name: "Hazard",
                table: "recalls",
                newName: "Brand");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "recalls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "SourceUrl",
                table: "recalls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<DateTime>(
                name: "RecallDate",
                table: "recalls",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalId",
                table: "recalls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AddColumn<int>(
                name: "YearFrom",
                table: "recalls",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearTo",
                table: "recalls",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "MatchedAt",
                table: "recallMatches",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AlterColumn<string>(
                name: "Vin",
                table: "items",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nchar(17)",
                oldFixedLength: true,
                oldMaxLength: 17,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Upc",
                table: "items",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(14)",
                oldMaxLength: 14,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "items",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "items",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Brand",
                table: "items",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "AddedAt",
                table: "items",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");
        }
    }
}
