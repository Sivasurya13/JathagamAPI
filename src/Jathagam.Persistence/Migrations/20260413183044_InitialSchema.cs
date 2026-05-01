using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jathagam.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "birth_details",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    gender = table.Column<int>(type: "integer", nullable: false),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: false),
                    time_of_birth = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    is_unknown_time = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    birthplace_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    latitude = table.Column<decimal>(type: "numeric(10,7)", precision: 10, scale: 7, nullable: false),
                    longitude = table.Column<decimal>(type: "numeric(10,7)", precision: 10, scale: 7, nullable: false),
                    timezone_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    country_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    state = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    city = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    chart_style = table.Column<int>(type: "integer", nullable: false),
                    language_preference = table.Column<int>(type: "integer", nullable: false),
                    ayanamsa = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_birth_details", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "faq_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    answer_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_faq_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "prediction_rules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    condition_json = table.Column<string>(type: "text", nullable: false),
                    output_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>

                {
                    table.PrimaryKey("pk_prediction_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "remedies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dosha_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    remedy_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_remedies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_section_configs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    section_key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_visible = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    label_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_section_configs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "seo_pages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    slug = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    title_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    meta_description_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    content_json = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_seo_pages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "translation_labels",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    context = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_translation_labels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    role = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    last_login_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "chart_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    birth_detail_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ayanamsa = table.Column<int>(type: "integer", nullable: false),
                    ayanamsa_value = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: false),
                    julian_day = table.Column<decimal>(type: "numeric(15,6)", precision: 15, scale: 6, nullable: false),
                    lagna_longitude = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: false),
                    lagna_rasi = table.Column<int>(type: "integer", nullable: false),
                    moon_rasi = table.Column<int>(type: "integer", nullable: false),
                    sun_rasi = table.Column<int>(type: "integer", nullable: false),
                    calculated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_chart_results", x => x.id);
                    table.ForeignKey(
                        name: "fk_chart_results_birth_details_birth_detail_id",
                        column: x => x.birth_detail_id,
                        principalTable: "birth_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admin_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    entity_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    old_value_json = table.Column<string>(type: "text", nullable: true),
                    new_value_json = table.Column<string>(type: "text", nullable: true),
                    ip_address = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_admin_audit_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_admin_audit_logs_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dasha_periods",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    graha = table.Column<int>(type: "integer", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dasha_periods", x => x.id);
                    table.ForeignKey(
                        name: "fk_dasha_periods_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_dasha_periods_dasha_periods_parent_id",
                        column: x => x.parent_id,
                        principalTable: "dasha_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dosha_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dosha_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_present = table.Column<bool>(type: "boolean", nullable: false),
                    severity = table.Column<int>(type: "integer", nullable: false),
                    description_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dosha_results", x => x.id);
                    table.ForeignKey(
                        name: "fk_dosha_results_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "house_positions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    house_number = table.Column<int>(type: "integer", nullable: false),
                    rasi = table.Column<int>(type: "integer", nullable: false),
                    cusp_longitude = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_house_positions", x => x.id);
                    table.ForeignKey(
                        name: "fk_house_positions_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "panchangam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tithi = table.Column<int>(type: "integer", nullable: false),
                    tithi_name_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    yoga = table.Column<int>(type: "integer", nullable: false),
                    yoga_name_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    karana = table.Column<int>(type: "integer", nullable: false),
                    karana_name_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nakshatra = table.Column<int>(type: "integer", nullable: false),
                    vara = table.Column<int>(type: "integer", nullable: false),
                    vara_name_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sunrise_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    sunset_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_amavasai = table.Column<bool>(type: "boolean", nullable: false),
                    is_pournami = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_panchangam", x => x.id);
                    table.ForeignKey(
                        name: "fk_panchangam_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "planetary_positions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    graha = table.Column<int>(type: "integer", nullable: false),
                    longitude = table.Column<decimal>(type: "numeric(10,6)", precision: 10, scale: 6, nullable: false),
                    rasi = table.Column<int>(type: "integer", nullable: false),
                    degree_in_rasi = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    nakshatra = table.Column<int>(type: "integer", nullable: false),
                    pada = table.Column<int>(type: "integer", nullable: false),
                    house = table.Column<int>(type: "integer", nullable: false),
                    is_retrograde = table.Column<bool>(type: "boolean", nullable: false),
                    speed_per_day = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    navamsa_rasi = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_planetary_positions", x => x.id);
                    table.ForeignKey(
                        name: "fk_planetary_positions_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "saved_jathagams",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    birth_detail_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    share_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_saved_jathagams", x => x.id);
                    table.ForeignKey(
                        name: "fk_saved_jathagams_birth_details_birth_detail_id",
                        column: x => x.birth_detail_id,
                        principalTable: "birth_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_saved_jathagams_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_saved_jathagams_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "yoga_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    chart_result_id = table.Column<Guid>(type: "uuid", nullable: false),
                    yoga_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_present = table.Column<bool>(type: "boolean", nullable: false),
                    description_key = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    strength = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_yoga_results", x => x.id);
                    table.ForeignKey(
                        name: "fk_yoga_results_chart_results_chart_result_id",
                        column: x => x.chart_result_id,
                        principalTable: "chart_results",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_admin_audit_logs_entity_type",
                table: "admin_audit_logs",
                column: "entity_type");

            migrationBuilder.CreateIndex(
                name: "ix_admin_audit_logs_user_id_created_at",
                table: "admin_audit_logs",
                columns: new[] { "user_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_chart_results_birth_detail_id",
                table: "chart_results",
                column: "birth_detail_id");

            migrationBuilder.CreateIndex(
                name: "ix_dasha_periods_chart_result_id_level_start_date",
                table: "dasha_periods",
                columns: new[] { "chart_result_id", "level", "start_date" });

            migrationBuilder.CreateIndex(
                name: "ix_dasha_periods_parent_id",
                table: "dasha_periods",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_dosha_results_chart_result_id",
                table: "dosha_results",
                column: "chart_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_house_positions_chart_result_id",
                table: "house_positions",
                column: "chart_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_panchangam_chart_result_id",
                table: "panchangam",
                column: "chart_result_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_planetary_positions_chart_result_id",
                table: "planetary_positions",
                column: "chart_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_prediction_rules_category_is_active",
                table: "prediction_rules",
                columns: new[] { "category", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_prediction_rules_rule_key",
                table: "prediction_rules",
                column: "rule_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id_expires_at",
                table: "refresh_tokens",
                columns: new[] { "user_id", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "ix_remedies_dosha_name_is_active",
                table: "remedies",
                columns: new[] { "dosha_name", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_report_section_configs_section_key",
                table: "report_section_configs",
                column: "section_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_saved_jathagams_birth_detail_id",
                table: "saved_jathagams",
                column: "birth_detail_id");

            migrationBuilder.CreateIndex(
                name: "ix_saved_jathagams_chart_result_id",
                table: "saved_jathagams",
                column: "chart_result_id");

            migrationBuilder.CreateIndex(
                name: "ix_saved_jathagams_share_token",
                table: "saved_jathagams",
                column: "share_token",
                unique: true,
                filter: "share_token IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_saved_jathagams_user_id",
                table: "saved_jathagams",
                column: "user_id",
                filter: "user_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_seo_pages_slug",
                table: "seo_pages",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_translation_labels_key_language",
                table: "translation_labels",
                columns: new[] { "key", "language" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_translation_labels_language",
                table: "translation_labels",
                column: "language");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_yoga_results_chart_result_id",
                table: "yoga_results",
                column: "chart_result_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admin_audit_logs");

            migrationBuilder.DropTable(
                name: "dasha_periods");

            migrationBuilder.DropTable(
                name: "dosha_results");

            migrationBuilder.DropTable(
                name: "faq_items");

            migrationBuilder.DropTable(
                name: "house_positions");

            migrationBuilder.DropTable(
                name: "panchangam");

            migrationBuilder.DropTable(
                name: "planetary_positions");

            migrationBuilder.DropTable(
                name: "prediction_rules");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "remedies");

            migrationBuilder.DropTable(
                name: "report_section_configs");

            migrationBuilder.DropTable(
                name: "saved_jathagams");

            migrationBuilder.DropTable(
                name: "seo_pages");

            migrationBuilder.DropTable(
                name: "translation_labels");

            migrationBuilder.DropTable(
                name: "yoga_results");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "chart_results");

            migrationBuilder.DropTable(
                name: "birth_details");
        }
    }
}
