using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NpgsqlTypes;

#nullable disable

namespace Odyssey.Infrastructure.Common.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddHostRequests_Owners_OwnerUserName",
                table: "AddHostRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_HostImages_AddHostRequests_AddHostRequestId",
                table: "HostImages");

            migrationBuilder.DropIndex(
                name: "IX_HostImages_AddHostRequestId",
                table: "HostImages");

            migrationBuilder.DropIndex(
                name: "IX_AddHostRequests_OwnerUserName",
                table: "AddHostRequests");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "HashedPassword",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "role",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "AddHostRequests");

            migrationBuilder.DropColumn(
                name: "OwnerUserName",
                table: "AddHostRequests");

            migrationBuilder.RenameColumn(
                name: "decimal(10, 1)",
                table: "Reservations",
                newName: "TotalPrice");

            migrationBuilder.RenameColumn(
                name: "decimal(8, 1)",
                table: "Hosts",
                newName: "PricePerNight");

            migrationBuilder.RenameColumn(
                name: "PropertyArea",
                table: "Hosts",
                newName: "PropertyAreaSize");

            migrationBuilder.RenameColumn(
                name: "MainImageKey",
                table: "Hosts",
                newName: "MainImage");

            migrationBuilder.RenameIndex(
                name: "IX_Hosts_decimal(8, 1)",
                table: "Hosts",
                newName: "IX_Hosts_PricePerNight");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "CreateAdminRequests",
                newName: "RequestedDate");

            migrationBuilder.RenameColumn(
                name: "ApprovedWithCode",
                table: "CreateAdminRequests",
                newName: "DecideWithUser");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerUserName",
                table: "Reservations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "Reservations",
                type: "numeric(10,1)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<byte>(
                name: "RequestLimet",
                table: "Owners",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<decimal>(
                name: "PricePerNight",
                table: "Hosts",
                type: "numeric(8,1)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<string>(
                name: "PropertyLocation",
                table: "Hosts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "AddHostRequestId",
                table: "HostImages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResponsedDate",
                table: "CreateAdminRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestedDate",
                table: "AddHostRequests",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ResponsedDate",
                table: "AddHostRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<NpgsqlTsVector>(
                name: "SearchVector",
                table: "Hosts",
                type: "tsvector",
                nullable: false,
                computedColumnSql: "to_tsvector('english', coalesce(\"Description\", '') || ' ' || coalesce(\"PropertyLocation\", ''))",
                stored: true);

            migrationBuilder.CreateTable(
                name: "SuperUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UserName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    HashedPassword = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    role = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuperUser", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SuperUser",
                columns: new[] { "Id", "CreatedAt", "Email", "HashedPassword", "Name", "UserName", "role" },
                values: new object[] { new Guid("43caf35f-b2c9-4426-a156-910c0620aac6"), new DateTime(2026, 12, 14, 12, 40, 0, 175, DateTimeKind.Utc).AddTicks(5552), "someone1@someemail.com", "600000.M5RPs9SmtBu1G0dGbBgb7Q==.Boc4Jn+vFZVEm+F8L/uCRLRPsBMQ8sI5oaSl7983p1M=", "some one 1", "someone1", 0 });

            migrationBuilder.CreateIndex(
                name: "IX_Hosts_PropertyAreaSize",
                table: "Hosts",
                column: "PropertyAreaSize");

            migrationBuilder.CreateIndex(
                name: "IX_Hosts_SearchVector",
                table: "Hosts",
                column: "SearchVector")
                .Annotation("Npgsql:IndexMethod", "GIN");

            migrationBuilder.CreateIndex(
                name: "IX_CreateAdminRequests_DecideWithUser",
                table: "CreateAdminRequests",
                column: "DecideWithUser");

            migrationBuilder.CreateIndex(
                name: "IX_SuperUser_UserName",
                table: "SuperUser",
                column: "UserName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AddHostRequests_Hosts_Id",
                table: "AddHostRequests",
                column: "Id",
                principalTable: "Hosts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CreateAdminRequests_Admins_Id",
                table: "CreateAdminRequests",
                column: "Id",
                principalTable: "Admins",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddHostRequests_Hosts_Id",
                table: "AddHostRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_CreateAdminRequests_Admins_Id",
                table: "CreateAdminRequests");

            migrationBuilder.DropTable(
                name: "SuperUser");

            migrationBuilder.DropIndex(
                name: "IX_Hosts_PropertyAreaSize",
                table: "Hosts");

            migrationBuilder.DropIndex(
                name: "IX_Hosts_SearchVector",
                table: "Hosts");

            migrationBuilder.DropIndex(
                name: "IX_CreateAdminRequests_DecideWithUser",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "SearchVector",
                table: "Hosts");

            migrationBuilder.DropColumn(
                name: "RequestLimet",
                table: "Owners");

            migrationBuilder.DropColumn(
                name: "PropertyLocation",
                table: "Hosts");

            migrationBuilder.DropColumn(
                name: "ResponsedDate",
                table: "CreateAdminRequests");

            migrationBuilder.DropColumn(
                name: "RequestedDate",
                table: "AddHostRequests");

            migrationBuilder.DropColumn(
                name: "ResponsedDate",
                table: "AddHostRequests");

            migrationBuilder.RenameColumn(
                name: "TotalPrice",
                table: "Reservations",
                newName: "decimal(10, 1)");

            migrationBuilder.RenameColumn(
                name: "PricePerNight",
                table: "Hosts",
                newName: "decimal(8, 1)");

            migrationBuilder.RenameColumn(
                name: "PropertyAreaSize",
                table: "Hosts",
                newName: "PropertyArea");

            migrationBuilder.RenameColumn(
                name: "MainImage",
                table: "Hosts",
                newName: "MainImageKey");

            migrationBuilder.RenameIndex(
                name: "IX_Hosts_PricePerNight",
                table: "Hosts",
                newName: "IX_Hosts_decimal(8, 1)");

            migrationBuilder.RenameColumn(
                name: "RequestedDate",
                table: "CreateAdminRequests",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "DecideWithUser",
                table: "CreateAdminRequests",
                newName: "ApprovedWithCode");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerUserName",
                table: "Reservations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "decimal(10, 1)",
                table: "Reservations",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,1)");

            migrationBuilder.AlterColumn<decimal>(
                name: "decimal(8, 1)",
                table: "Hosts",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(8,1)");

            migrationBuilder.AlterColumn<Guid>(
                name: "AddHostRequestId",
                table: "HostImages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "CreateAdminRequests",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HashedPassword",
                table: "CreateAdminRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "CreateAdminRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "CreateAdminRequests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "role",
                table: "CreateAdminRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "AddHostRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OwnerUserName",
                table: "AddHostRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_HostImages_AddHostRequestId",
                table: "HostImages",
                column: "AddHostRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AddHostRequests_OwnerUserName",
                table: "AddHostRequests",
                column: "OwnerUserName");

            migrationBuilder.AddForeignKey(
                name: "FK_AddHostRequests_Owners_OwnerUserName",
                table: "AddHostRequests",
                column: "OwnerUserName",
                principalTable: "Owners",
                principalColumn: "UserName",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HostImages_AddHostRequests_AddHostRequestId",
                table: "HostImages",
                column: "AddHostRequestId",
                principalTable: "AddHostRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
