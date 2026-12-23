using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class setEmptyTokenfamilyIdToRealValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<bool>(
            //    name: "IsConsumed",
            //    schema: "User",
            //    table: "Tokens",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsRevoked",
            //    schema: "User",
            //    table: "Tokens",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<long>(
            //    name: "ReplacedByTokenId",
            //    schema: "User",
            //    table: "Tokens",
            //    type: "bigint",
            //    nullable: true);

            //migrationBuilder.AddColumn<byte[]>(
            //    name: "RowVersion",
            //    schema: "User",
            //    table: "Tokens",
            //    type: "rowversion",
            //    rowVersion: true,
            //    nullable: false,
            //    defaultValue: new byte[0]);

            //migrationBuilder.AddColumn<Guid>(
            //    name: "TokenFamilyId",
            //    schema: "User",
            //    table: "Tokens",
            //    type: "uniqueidentifier",
            //    nullable: false,
            //    defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Existing sessions predate token families. Give every existing token
            // its own family instead of leaving all rows in Guid.Empty; otherwise
            // replaying one legacy token could revoke every legacy session for a user.
            migrationBuilder.Sql(
                "UPDATE [User].[Tokens] SET [TokenFamilyId] = NEWID() " +
                "WHERE [TokenFamilyId] = '00000000-0000-0000-0000-000000000000'");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Tokens_TokenFamilyId",
            //    schema: "User",
            //    table: "Tokens",
            //    column: "TokenFamilyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropIndex(
            //    name: "IX_Tokens_TokenFamilyId",
            //    schema: "User",
            //    table: "Tokens");

            //migrationBuilder.DropColumn(
            //    name: "IsConsumed",
            //    schema: "User",
            //    table: "Tokens");

            //migrationBuilder.DropColumn(
            //    name: "IsRevoked",
            //    schema: "User",
            //    table: "Tokens");

            //migrationBuilder.DropColumn(
            //    name: "ReplacedByTokenId",
            //    schema: "User",
            //    table: "Tokens");

            //migrationBuilder.DropColumn(
            //    name: "RowVersion",
            //    schema: "User",
            //    table: "Tokens");

            //migrationBuilder.DropColumn(
            //    name: "TokenFamilyId",
            //    schema: "User",
            //    table: "Tokens");
        }
    }
}
