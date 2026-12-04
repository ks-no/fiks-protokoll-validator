using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KS.FiksProtokollValidator.WebAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "fiks_request_payload",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    filename = table.Column<string>(type: "text", nullable: true),
                    payload = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_request_payload", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "test_cases",
                columns: table => new
                {
                    test_id = table.Column<string>(type: "text", nullable: false),
                    test_name = table.Column<string>(type: "text", nullable: true),
                    message_type = table.Column<string>(type: "text", nullable: false),
                    payload_file_name = table.Column<string>(type: "text", nullable: true),
                    sample_path = table.Column<string>(type: "text", nullable: true),
                    payload_attachment_file_names = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: false),
                    test_step = table.Column<string>(type: "text", nullable: false),
                    operation = table.Column<string>(type: "text", nullable: false),
                    situation = table.Column<string>(type: "text", nullable: false),
                    expected_result = table.Column<string>(type: "text", nullable: false),
                    supported = table.Column<bool>(type: "boolean", nullable: false),
                    protocol = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_cases", x => x.test_id);
                });

            migrationBuilder.CreateTable(
                name: "test_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    recipient_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_test_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fiks_expected_response_message_type",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    expected_response_message_type = table.Column<string>(type: "text", nullable: false),
                    test_case_test_id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_expected_response_message_type", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiks_expected_response_message_type_test_cases_test_case_te",
                        column: x => x.test_case_test_id,
                        principalTable: "test_cases",
                        principalColumn: "test_id");
                });

            migrationBuilder.CreateTable(
                name: "fiks_response_test",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    payload_query = table.Column<string>(type: "text", nullable: false),
                    expected_value = table.Column<string>(type: "text", nullable: false),
                    value_type = table.Column<int>(type: "integer", nullable: false),
                    test_case_test_id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_response_test", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiks_response_test_test_cases_test_case_test_id",
                        column: x => x.test_case_test_id,
                        principalTable: "test_cases",
                        principalColumn: "test_id");
                });

            migrationBuilder.CreateTable(
                name: "fiks_request",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_guid = table.Column<Guid>(type: "uuid", nullable: false),
                    sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    test_case_test_id = table.Column<string>(type: "text", nullable: true),
                    custom_payload_file_id = table.Column<int>(type: "integer", nullable: true),
                    test_session_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_request", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiks_request_fiks_request_payload_custom_payload_file_id",
                        column: x => x.custom_payload_file_id,
                        principalTable: "fiks_request_payload",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_fiks_request_test_cases_test_case_test_id",
                        column: x => x.test_case_test_id,
                        principalTable: "test_cases",
                        principalColumn: "test_id");
                    table.ForeignKey(
                        name: "fk_fiks_request_test_sessions_test_session_id",
                        column: x => x.test_session_id,
                        principalTable: "test_sessions",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fiks_response",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    received_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    is_asice_verified = table.Column<bool>(type: "boolean", nullable: false),
                    payload_errors = table.Column<string>(type: "text", nullable: false),
                    fiks_request_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_response", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiks_response_fiks_request_fiks_request_id",
                        column: x => x.fiks_request_id,
                        principalTable: "fiks_request",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fiks_payload",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    filename = table.Column<string>(type: "text", nullable: true),
                    payload = table.Column<byte[]>(type: "bytea", nullable: true),
                    fiks_response_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fiks_payload", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiks_payload_fiks_response_fiks_response_id",
                        column: x => x.fiks_response_id,
                        principalTable: "fiks_response",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_fiks_expected_response_message_type_test_case_test_id",
                table: "fiks_expected_response_message_type",
                column: "test_case_test_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_payload_fiks_response_id",
                table: "fiks_payload",
                column: "fiks_response_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_request_custom_payload_file_id",
                table: "fiks_request",
                column: "custom_payload_file_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_request_test_case_test_id",
                table: "fiks_request",
                column: "test_case_test_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_request_test_session_id",
                table: "fiks_request",
                column: "test_session_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_response_fiks_request_id",
                table: "fiks_response",
                column: "fiks_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_fiks_response_test_test_case_test_id",
                table: "fiks_response_test",
                column: "test_case_test_id");

            migrationBuilder.CreateIndex(
                name: "ix_test_cases_test_id",
                table: "test_cases",
                column: "test_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fiks_expected_response_message_type");

            migrationBuilder.DropTable(
                name: "fiks_payload");

            migrationBuilder.DropTable(
                name: "fiks_response_test");

            migrationBuilder.DropTable(
                name: "fiks_response");

            migrationBuilder.DropTable(
                name: "fiks_request");

            migrationBuilder.DropTable(
                name: "fiks_request_payload");

            migrationBuilder.DropTable(
                name: "test_cases");

            migrationBuilder.DropTable(
                name: "test_sessions");
        }
    }
}
