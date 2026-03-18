using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fixt.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMilestoneAutoApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AutoApprovalDeadline",
                table: "Milestones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoApproved",
                table: "Milestones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Milestones_Status_AutoApprovalDeadline",
                table: "Milestones",
                columns: new[] { "Status", "AutoApprovalDeadline" },
                filter: "[Status] = 2 AND [AutoApprovalDeadline] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Milestones_Status_AutoApprovalDeadline",
                table: "Milestones");

            migrationBuilder.DropColumn(
                name: "AutoApprovalDeadline",
                table: "Milestones");

            migrationBuilder.DropColumn(
                name: "IsAutoApproved",
                table: "Milestones");
        }
    }
}
