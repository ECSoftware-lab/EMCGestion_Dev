using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EMC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "company",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_number = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    delete_by = table.Column<string>(type: "text", nullable: true),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "email",
                columns: table => new
                {
                    IdEmail = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    domain = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    enailName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email", x => x.IdEmail);
                });

            migrationBuilder.CreateTable(
                name: "person",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dni = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "person_audit",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PersonId = table.Column<int>(type: "integer", nullable: false),
                    AuxTableName = table.Column<string>(type: "text", nullable: false),
                    AuxTableId = table.Column<int>(type: "integer", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AuditOld = table.Column<string>(type: "text", nullable: false),
                    AuditNew = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person_audit", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "person_type",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person_type", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "phone",
                columns: table => new
                {
                    idPhone = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    prefix = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_phone", x => x.idPhone);
                });

            migrationBuilder.CreateTable(
                name: "retry_queue_user",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    json_data = table.Column<string>(type: "text", nullable: false),
                    CreateBy = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifieBy = table.Column<int>(type: "integer", nullable: true),
                    ModifieDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_retry_queue_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "storage_name",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifieBy = table.Column<int>(type: "integer", nullable: true),
                    ModifieDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_storage_name", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    PIN = table.Column<int>(type: "integer", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_role",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_role", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "company_configuration",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clave = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    companyId = table.Column<Guid>(type: "uuid", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_configuration", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_company_configuration",
                        column: x => x.companyId,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_person_attribute",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyId = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "text", nullable: false),
                    label = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_person_attribute", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_company_person_attribute",
                        column: x => x.companyId,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "subsidiary",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AddressId = table.Column<int>(type: "integer", nullable: true),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subsidiary", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_subsidiary",
                        column: x => x.company_id,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_person",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyId = table.Column<Guid>(type: "uuid", nullable: false),
                    personId = table.Column<Guid>(type: "uuid", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_person", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_person_company",
                        column: x => x.companyId,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_person_person",
                        column: x => x.personId,
                        principalTable: "person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_person_type",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    person_type_id = table.Column<int>(type: "integer", nullable: false),
                    companyId = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_person_type", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_person_type_company",
                        column: x => x.companyId,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_company_person_type_person_type",
                        column: x => x.person_type_id,
                        principalTable: "person_type",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "company_user",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyId = table.Column<Guid>(type: "uuid", nullable: false),
                    userId = table.Column<Guid>(type: "uuid", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    email_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_user", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_user_company",
                        column: x => x.companyId,
                        principalTable: "company",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_company_user_user",
                        column: x => x.userId,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "storage",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    subsidiary_id = table.Column<Guid>(type: "uuid", nullable: false),
                    storage_name_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_locked = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifieBy = table.Column<int>(type: "integer", nullable: true),
                    ModifieDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_storage", x => x.id);
                    table.ForeignKey(
                        name: "fk_storage_storage_name",
                        column: x => x.storage_name_id,
                        principalTable: "storage_name",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_storage_subsidiary",
                        column: x => x.subsidiary_id,
                        principalTable: "subsidiary",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subsidiary_email",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    subsidiary_Id = table.Column<Guid>(type: "uuid", nullable: false),
                    email_Id = table.Column<int>(type: "integer", nullable: false),
                    favorite = table.Column<bool>(type: "boolean", nullable: false),
                    is_valid = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subsidiary_email", x => x.id);
                    table.ForeignKey(
                        name: "fk_subsidiary_email_email",
                        column: x => x.email_Id,
                        principalTable: "email",
                        principalColumn: "IdEmail",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_subsidiary_email_subsidiary",
                        column: x => x.subsidiary_Id,
                        principalTable: "subsidiary",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subsidiary_phone",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubsidiaryId = table.Column<Guid>(type: "uuid", nullable: false),
                    PhoneId = table.Column<int>(type: "integer", nullable: false),
                    favorite = table.Column<bool>(type: "boolean", nullable: false),
                    is_valid = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subsidiary_phone", x => x.id);
                    table.ForeignKey(
                        name: "fk_subsidiary_phone_phone",
                        column: x => x.PhoneId,
                        principalTable: "phone",
                        principalColumn: "idPhone",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_subsidiary_phone_subsidiary",
                        column: x => x.SubsidiaryId,
                        principalTable: "subsidiary",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "company_person_address",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyPersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    address_id = table.Column<Guid>(type: "uuid", nullable: false),
                    favorite = table.Column<bool>(type: "boolean", nullable: false),
                    is_register = table.Column<bool>(type: "boolean", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_person_address", x => x.id);
                    table.ForeignKey(
                        name: "fk_person_address_person",
                        column: x => x.companyPersonId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_person_attribute_value",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    companyPersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    attributeDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_person_attribute_value", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_person_attribute_value_CompanyPersonAttribute",
                        column: x => x.attributeDefinitionId,
                        principalTable: "company_person_attribute",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_person_attribute_value_company_person",
                        column: x => x.companyPersonId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "person_email",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    personId = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    favorite = table.Column<bool>(type: "boolean", nullable: false),
                    is_valid = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<bool>(type: "boolean", nullable: false),
                    is_register = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person_email", x => x.id);
                    table.ForeignKey(
                        name: "fk_person_email_emails",
                        column: x => x.status,
                        principalTable: "email",
                        principalColumn: "IdEmail",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_person_email_person",
                        column: x => x.personId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "person_phone",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    personId = table.Column<Guid>(type: "uuid", nullable: false),
                    phone_id = table.Column<int>(type: "integer", nullable: false),
                    favorite = table.Column<bool>(type: "boolean", nullable: false),
                    is_valid = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<bool>(type: "boolean", nullable: false),
                    is_register = table.Column<bool>(type: "boolean", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person_phone", x => x.id);
                    table.ForeignKey(
                        name: "fk_person_phone_persons",
                        column: x => x.phone_id,
                        principalTable: "phone",
                        principalColumn: "idPhone",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_person_phone_phones",
                        column: x => x.personId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "person_kinds",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    personId = table.Column<Guid>(type: "uuid", nullable: false),
                    company_person_type_Id = table.Column<int>(type: "integer", nullable: false),
                    PIN = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person_kinds", x => x.id);
                    table.ForeignKey(
                        name: "fk_person_kinds_company_person_type",
                        column: x => x.company_person_type_Id,
                        principalTable: "company_person_type",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_person_kinds_person",
                        column: x => x.personId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_user_role",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    roleId = table.Column<Guid>(type: "uuid", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_user_role", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_user_role_company_user",
                        column: x => x.companyUserId,
                        principalTable: "company_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_company_user_user",
                        column: x => x.roleId,
                        principalTable: "user_role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "email_confirmation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TOKEN = table.Column<string>(type: "text", nullable: false),
                    expiration = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    is_used = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_confirmation", x => x.id);
                    table.ForeignKey(
                        name: "fk_email_confirmation_company_user",
                        column: x => x.companyUserId,
                        principalTable: "company_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refresh_token",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TOKEN = table.Column<string>(type: "text", nullable: false),
                    expires = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    revoked = table.Column<bool>(type: "boolean", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_token", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_token",
                        column: x => x.companyUserId,
                        principalTable: "company_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_password_reset",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TOKEN = table.Column<string>(type: "text", nullable: false),
                    expiration = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    used = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_password_reset", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_password_reset",
                        column: x => x.companyUserId,
                        principalTable: "company_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_person_link",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    companyUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    companyPersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    create_By = table.Column<int>(type: "integer", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    modifie_By = table.Column<int>(type: "integer", nullable: true),
                    modifie_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_person_link", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_person_link_company_person",
                        column: x => x.companyPersonId,
                        principalTable: "company_person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_person_link_company_user",
                        column: x => x.companyUserId,
                        principalTable: "company_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "storage_product",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    storage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    total_entered = table.Column<decimal>(type: "numeric(30,6)", nullable: false),
                    total_used = table.Column<decimal>(type: "numeric(30,6)", nullable: false),
                    reserved = table.Column<decimal>(type: "numeric(30,6)", nullable: false),
                    current_Stock = table.Column<decimal>(type: "numeric(30,6)", nullable: false),
                    is_locked = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    CreateBy = table.Column<int>(type: "integer", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifieBy = table.Column<int>(type: "integer", nullable: true),
                    ModifieDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_storage_product", x => x.id);
                    table.ForeignKey(
                        name: "fk_storage_product_storage",
                        column: x => x.storage_id,
                        principalTable: "storage",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_company_configuration",
                table: "company_configuration",
                columns: new[] { "companyId", "clave" });

            migrationBuilder.CreateIndex(
                name: "idx_companyId_personId",
                table: "company_person",
                columns: new[] { "companyId", "personId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_person_personId",
                table: "company_person",
                column: "personId");

            migrationBuilder.CreateIndex(
                name: "idx_company_person_address",
                table: "company_person_address",
                column: "companyPersonId");

            migrationBuilder.CreateIndex(
                name: "idx_company_person_attribute",
                table: "company_person_attribute",
                column: "companyId");

            migrationBuilder.CreateIndex(
                name: "idx_company_person_attribute_value",
                table: "company_person_attribute_value",
                columns: new[] { "companyPersonId", "attributeDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_company_person_attribute_value_attributeDefinitionId",
                table: "company_person_attribute_value",
                column: "attributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "Idx_company_person_type_unique",
                table: "company_person_type",
                columns: new[] { "companyId", "person_type_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_person_type_person_type_id",
                table: "company_person_type",
                column: "person_type_id");

            migrationBuilder.CreateIndex(
                name: "Idx_company_user_user_unique",
                table: "company_user",
                columns: new[] { "companyId", "userId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_user_userId",
                table: "company_user",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "Idx_ccompany_user_role_company_user",
                table: "company_user_role",
                columns: new[] { "companyUserId", "roleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_user_role_roleId",
                table: "company_user_role",
                column: "roleId");

            migrationBuilder.CreateIndex(
                name: "IX_email_domain",
                table: "email",
                column: "domain");

            migrationBuilder.CreateIndex(
                name: "IX_email_domain_enailName",
                table: "email",
                columns: new[] { "domain", "enailName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_email_enailName",
                table: "email",
                column: "enailName");

            migrationBuilder.CreateIndex(
                name: "idx_email_confirmation",
                table: "email_confirmation",
                column: "companyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_person_dni",
                table: "person",
                column: "dni");

            migrationBuilder.CreateIndex(
                name: "idx_personid_emailid",
                table: "person_email",
                columns: new[] { "personId", "status" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_person_email_status",
                table: "person_email",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_person_kinds_company_unique",
                table: "person_kinds",
                columns: new[] { "personId", "company_person_type_Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_person_kinds_company_person_type_Id",
                table: "person_kinds",
                column: "company_person_type_Id");

            migrationBuilder.CreateIndex(
                name: "idx_personid_phoneid",
                table: "person_phone",
                columns: new[] { "personId", "phone_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_person_phone_phone_id",
                table: "person_phone",
                column: "phone_id");

            migrationBuilder.CreateIndex(
                name: "idx_phone_number",
                table: "phone",
                column: "number");

            migrationBuilder.CreateIndex(
                name: "idx_phone_prefix",
                table: "phone",
                column: "prefix");

            migrationBuilder.CreateIndex(
                name: "idx_prefix_number",
                table: "phone",
                columns: new[] { "prefix", "number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_token_companyUserId",
                table: "refresh_token",
                column: "companyUserId");

            migrationBuilder.CreateIndex(
                name: "idx_retry_queue_user_companyid",
                table: "retry_queue_user",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "idx_sn_subsidiaryId_name",
                table: "storage",
                columns: new[] { "subsidiary_id", "storage_name_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_storage_storage_name_id",
                table: "storage",
                column: "storage_name_id");

            migrationBuilder.CreateIndex(
                name: "idx_storage_name_name",
                table: "storage_name",
                columns: new[] { "company_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_storage_product_product_id",
                table: "storage_product",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "idx_storage_product_storage_id",
                table: "storage_product",
                column: "storage_id");

            migrationBuilder.CreateIndex(
                name: "idx_storage_product_unique",
                table: "storage_product",
                columns: new[] { "storage_id", "product_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_subsidiary_name",
                table: "subsidiary",
                columns: new[] { "name", "company_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subsidiary_company_id",
                table: "subsidiary",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "idx_se_subsidiaryId_emailId",
                table: "subsidiary_email",
                columns: new[] { "subsidiary_Id", "email_Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subsidiary_email_email_Id",
                table: "subsidiary_email",
                column: "email_Id");

            migrationBuilder.CreateIndex(
                name: "idx_sp_subsidiaryId_phoneId",
                table: "subsidiary_phone",
                columns: new[] { "SubsidiaryId", "PhoneId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subsidiary_phone_PhoneId",
                table: "subsidiary_phone",
                column: "PhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_user_password_reset_companyUserId",
                table: "user_password_reset",
                column: "companyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_person_link_companyPersonId",
                table: "user_person_link",
                column: "companyPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_user_person_link_companyUserId",
                table: "user_person_link",
                column: "companyUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company_configuration");

            migrationBuilder.DropTable(
                name: "company_person_address");

            migrationBuilder.DropTable(
                name: "company_person_attribute_value");

            migrationBuilder.DropTable(
                name: "company_user_role");

            migrationBuilder.DropTable(
                name: "email_confirmation");

            migrationBuilder.DropTable(
                name: "person_audit");

            migrationBuilder.DropTable(
                name: "person_email");

            migrationBuilder.DropTable(
                name: "person_kinds");

            migrationBuilder.DropTable(
                name: "person_phone");

            migrationBuilder.DropTable(
                name: "refresh_token");

            migrationBuilder.DropTable(
                name: "retry_queue_user");

            migrationBuilder.DropTable(
                name: "storage_product");

            migrationBuilder.DropTable(
                name: "subsidiary_email");

            migrationBuilder.DropTable(
                name: "subsidiary_phone");

            migrationBuilder.DropTable(
                name: "user_password_reset");

            migrationBuilder.DropTable(
                name: "user_person_link");

            migrationBuilder.DropTable(
                name: "company_person_attribute");

            migrationBuilder.DropTable(
                name: "user_role");

            migrationBuilder.DropTable(
                name: "company_person_type");

            migrationBuilder.DropTable(
                name: "storage");

            migrationBuilder.DropTable(
                name: "email");

            migrationBuilder.DropTable(
                name: "phone");

            migrationBuilder.DropTable(
                name: "company_person");

            migrationBuilder.DropTable(
                name: "company_user");

            migrationBuilder.DropTable(
                name: "person_type");

            migrationBuilder.DropTable(
                name: "storage_name");

            migrationBuilder.DropTable(
                name: "subsidiary");

            migrationBuilder.DropTable(
                name: "person");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "company");
        }
    }
}
