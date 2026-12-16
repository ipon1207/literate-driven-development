using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMembersReservationsAndRepairs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "member_id",
                table: "loans",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "category_id",
                table: "equipment",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "members",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_members", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "repairs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    symptom = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    started_on = table.Column<DateOnly>(type: "date", nullable: false),
                    completed_on = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_repairs", x => x.id);
                    table.ForeignKey(
                        name: "FK_repairs_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reservations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reserved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservations", x => x.id);
                    table.ForeignKey(
                        name: "FK_reservations_equipment_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "equipment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reservations_members_member_id",
                        column: x => x.member_id,
                        principalTable: "members",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            // 借りた人の名前から利用者を作り、既存の貸出を結び付ける
            migrationBuilder.Sql(
                """
                INSERT INTO members (id, name)
                SELECT gen_random_uuid(), borrower FROM (SELECT DISTINCT borrower FROM loans) AS names;

                UPDATE loans SET member_id = members.id FROM members WHERE members.name = loans.borrower;
                """);
            migrationBuilder.DropColumn(
                name: "borrower",
                table: "loans");

            // 分類のない既存の備品は「未分類」に入れる。備品がなければ分類も作らない
            migrationBuilder.Sql(
                """
                INSERT INTO categories (id, name)
                SELECT gen_random_uuid(), '未分類' WHERE EXISTS (SELECT 1 FROM equipment);

                UPDATE equipment SET category_id = (SELECT id FROM categories);
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "member_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "category_id",
                table: "equipment",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_loans_member_id",
                table: "loans",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "IX_equipment_category_id",
                table: "equipment",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ux_repairs_open_equipment",
                table: "repairs",
                column: "equipment_id",
                unique: true,
                filter: "completed_on IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_reservations_member_id",
                table: "reservations",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ux_reservations_waiting_member",
                table: "reservations",
                columns: new[] { "equipment_id", "member_id" },
                unique: true,
                filter: "status = 'Waiting'");

            migrationBuilder.AddForeignKey(
                name: "FK_equipment_categories_category_id",
                table: "equipment",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_loans_members_member_id",
                table: "loans",
                column: "member_id",
                principalTable: "members",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "borrower",
                table: "loans",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
            migrationBuilder.Sql(
                "UPDATE loans SET borrower = members.name FROM members WHERE members.id = loans.member_id;");

            migrationBuilder.DropForeignKey(
                name: "FK_equipment_categories_category_id",
                table: "equipment");

            migrationBuilder.DropForeignKey(
                name: "FK_loans_members_member_id",
                table: "loans");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "repairs");

            migrationBuilder.DropTable(
                name: "reservations");

            migrationBuilder.DropTable(
                name: "members");

            migrationBuilder.DropIndex(
                name: "IX_loans_member_id",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_equipment_category_id",
                table: "equipment");

            migrationBuilder.DropColumn(
                name: "member_id",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "equipment");
        }
    }
}
