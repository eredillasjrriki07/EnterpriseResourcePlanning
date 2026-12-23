using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterData.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "master_data");

            migrationBuilder.CreateSequence(
                name: "BusinessPartnerCodes",
                schema: "master_data");

            migrationBuilder.CreateSequence(
                name: "ItemCategoryCodes",
                schema: "master_data");

            migrationBuilder.CreateSequence(
                name: "ItemCodes",
                schema: "master_data");

            migrationBuilder.CreateTable(
                name: "Attachments",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Checksum = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AttributeDefinitions",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Label = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DataType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ApplicableCategoryIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditEntries",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SubjectType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EventId = table.Column<Guid>(type: "uuid", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DetailsJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessPartners",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PartnerCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PartyType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    LegalName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ExternalReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessPartners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportBatches",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityKind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Checksum = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalRows = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CommittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FailureReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportBatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemCategories",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ParentCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCategories_ItemCategories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalSchema: "master_data",
                        principalTable: "ItemCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Payload = table.Column<string>(type: "jsonb", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    NextAttemptAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UomClasses",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DimensionType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UomClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AttributeLookupValues",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Label = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeLookupValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttributeLookupValues_AttributeDefinitions_AttributeDefinit~",
                        column: x => x.AttributeDefinitionId,
                        principalSchema: "master_data",
                        principalTable: "AttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartnerRoles",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ActivatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeactivatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartnerRoles_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyAddresses",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Addressee = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Line1 = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Line2 = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Line3 = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AdminArea = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CountryCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    DeliveryInstructions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyAddresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyAddresses_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyContactPoints",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Value = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Usage = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsPreferred = table.Column<bool>(type: "boolean", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyContactPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyContactPoints_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyIdentifiers",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IssuingCountry = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    NormalizedValue = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    DisplayValue = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyIdentifiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyIdentifiers_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyRelationships",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FromPartyId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToPartyId = table.Column<Guid>(type: "uuid", nullable: false),
                    RelationshipType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyRelationships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyRelationships_BusinessPartners_FromPartyId",
                        column: x => x.FromPartyId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartyRelationships_BusinessPartners_ToPartyId",
                        column: x => x.ToPartyId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImportRowResults",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowNumber = table.Column<int>(type: "integer", nullable: false),
                    Outcome = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NaturalKey = table.Column<string>(type: "text", nullable: true),
                    ErrorCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportRowResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportRowResults_ImportBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "master_data",
                        principalTable: "ImportBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnitsOfMeasure",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UomClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Symbol = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    ReferenceFactor = table.Column<decimal>(type: "numeric", nullable: false),
                    DecimalPrecision = table.Column<int>(type: "integer", nullable: false),
                    IsReferenceUnit = table.Column<bool>(type: "boolean", nullable: false),
                    IsStandard = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitsOfMeasure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitsOfMeasure_UomClasses_UomClassId",
                        column: x => x.UomClassId,
                        principalSchema: "master_data",
                        principalTable: "UomClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerProfiles",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    DefaultBillToAddressId = table.Column<Guid>(type: "uuid", nullable: true),
                    DefaultShipToAddressId = table.Column<Guid>(type: "uuid", nullable: true),
                    Segment = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerProfiles_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerProfiles_PartyAddresses_DefaultBillToAddressId",
                        column: x => x.DefaultBillToAddressId,
                        principalSchema: "master_data",
                        principalTable: "PartyAddresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerProfiles_PartyAddresses_DefaultShipToAddressId",
                        column: x => x.DefaultShipToAddressId,
                        principalSchema: "master_data",
                        principalTable: "PartyAddresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierProfiles",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    DefaultRemitToAddressId = table.Column<Guid>(type: "uuid", nullable: true),
                    DefaultOrderAddressId = table.Column<Guid>(type: "uuid", nullable: true),
                    Classification = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierProfiles_BusinessPartners_BusinessPartnerId",
                        column: x => x.BusinessPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SupplierProfiles_PartyAddresses_DefaultOrderAddressId",
                        column: x => x.DefaultOrderAddressId,
                        principalSchema: "master_data",
                        principalTable: "PartyAddresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierProfiles_PartyAddresses_DefaultRemitToAddressId",
                        column: x => x.DefaultRemitToAddressId,
                        principalSchema: "master_data",
                        principalTable: "PartyAddresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ItemType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PrimaryCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsSellable = table.Column<bool>(type: "boolean", nullable: false),
                    IsPurchasable = table.Column<bool>(type: "boolean", nullable: false),
                    IsStockTracked = table.Column<bool>(type: "boolean", nullable: false),
                    BaseUomId = table.Column<Guid>(type: "uuid", nullable: true),
                    SalesUomId = table.Column<Guid>(type: "uuid", nullable: true),
                    PurchaseUomId = table.Column<Guid>(type: "uuid", nullable: true),
                    AllowedUomIds = table.Column<Guid[]>(type: "uuid[]", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_ItemCategories_PrimaryCategoryId",
                        column: x => x.PrimaryCategoryId,
                        principalSchema: "master_data",
                        principalTable: "ItemCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_UnitsOfMeasure_BaseUomId",
                        column: x => x.BaseUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_UnitsOfMeasure_PurchaseUomId",
                        column: x => x.PurchaseUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_UnitsOfMeasure_SalesUomId",
                        column: x => x.SalesUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UomConversions",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FromUomId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToUomId = table.Column<Guid>(type: "uuid", nullable: false),
                    Numerator = table.Column<decimal>(type: "numeric", nullable: false),
                    Denominator = table.Column<decimal>(type: "numeric", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UomConversions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UomConversions_UnitsOfMeasure_FromUomId",
                        column: x => x.FromUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UomConversions_UnitsOfMeasure_ToUomId",
                        column: x => x.ToUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemAttributeValues",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BooleanValue = table.Column<bool>(type: "boolean", nullable: true),
                    DateValue = table.Column<DateOnly>(type: "date", nullable: true),
                    LookupCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NumberValue = table.Column<decimal>(type: "numeric", nullable: true),
                    TextValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemAttributeValues_AttributeDefinitions_AttributeDefinitio~",
                        column: x => x.AttributeDefinitionId,
                        principalSchema: "master_data",
                        principalTable: "AttributeDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemAttributeValues_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "master_data",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemIdentifiers",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Value = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Scope = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemIdentifiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemIdentifiers_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "master_data",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemUomConversions",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromUomId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToUomId = table.Column<Guid>(type: "uuid", nullable: false),
                    Numerator = table.Column<decimal>(type: "numeric", nullable: false),
                    Denominator = table.Column<decimal>(type: "numeric", nullable: false),
                    Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemUomConversions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemUomConversions_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "master_data",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemUomConversions_UnitsOfMeasure_FromUomId",
                        column: x => x.FromUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemUomConversions_UnitsOfMeasure_ToUomId",
                        column: x => x.ToUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierItemReferences",
                schema: "master_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierPartnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierItemCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    SupplierDescription = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    IsPreferred = table.Column<bool>(type: "boolean", nullable: false),
                    DefaultPurchaseUomId = table.Column<Guid>(type: "uuid", nullable: true),
                    LeadTimeDays = table.Column<int>(type: "integer", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierItemReferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierItemReferences_BusinessPartners_SupplierPartnerId",
                        column: x => x.SupplierPartnerId,
                        principalSchema: "master_data",
                        principalTable: "BusinessPartners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierItemReferences_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "master_data",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierItemReferences_UnitsOfMeasure_DefaultPurchaseUomId",
                        column: x => x.DefaultPurchaseUomId,
                        principalSchema: "master_data",
                        principalTable: "UnitsOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_OwnerType_OwnerId",
                schema: "master_data",
                table: "Attachments",
                columns: new[] { "OwnerType", "OwnerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_StorageKey",
                schema: "master_data",
                table: "Attachments",
                column: "StorageKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_AttributeDefinitions_Code",
                schema: "master_data",
                table: "AttributeDefinitions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttributeLookupValues_AttributeDefinitionId_Code",
                schema: "master_data",
                table: "AttributeLookupValues",
                columns: new[] { "AttributeDefinitionId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_Action",
                schema: "master_data",
                table: "AuditEntries",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_ActorId",
                schema: "master_data",
                table: "AuditEntries",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_OccurredAt",
                schema: "master_data",
                table: "AuditEntries",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_SubjectId",
                schema: "master_data",
                table: "AuditEntries",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPartners_DisplayName",
                schema: "master_data",
                table: "BusinessPartners",
                column: "DisplayName");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPartners_ExternalReference",
                schema: "master_data",
                table: "BusinessPartners",
                column: "ExternalReference");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPartners_LegalName",
                schema: "master_data",
                table: "BusinessPartners",
                column: "LegalName");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessPartners_UpdatedAt",
                schema: "master_data",
                table: "BusinessPartners",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "UX_BusinessPartners_PartnerCode",
                schema: "master_data",
                table: "BusinessPartners",
                column: "PartnerCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfiles_BusinessPartnerId",
                schema: "master_data",
                table: "CustomerProfiles",
                column: "BusinessPartnerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfiles_DefaultBillToAddressId",
                schema: "master_data",
                table: "CustomerProfiles",
                column: "DefaultBillToAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfiles_DefaultShipToAddressId",
                schema: "master_data",
                table: "CustomerProfiles",
                column: "DefaultShipToAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfiles_Segment",
                schema: "master_data",
                table: "CustomerProfiles",
                column: "Segment");

            migrationBuilder.CreateIndex(
                name: "IX_ImportBatches_CreatedAt",
                schema: "master_data",
                table: "ImportBatches",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "UX_ImportBatches_CreatedBy_IdempotencyKey",
                schema: "master_data",
                table: "ImportBatches",
                columns: new[] { "CreatedBy", "IdempotencyKey" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_ImportRowResults_BatchId_RowNumber",
                schema: "master_data",
                table: "ImportRowResults",
                columns: new[] { "BatchId", "RowNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_AttributeDefinitionId",
                schema: "master_data",
                table: "ItemAttributeValues",
                column: "AttributeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAttributeValues_ItemId_AttributeDefinitionId",
                schema: "master_data",
                table: "ItemAttributeValues",
                columns: new[] { "ItemId", "AttributeDefinitionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategories_ParentCategoryId",
                schema: "master_data",
                table: "ItemCategories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "UX_ItemCategories_CategoryCode",
                schema: "master_data",
                table: "ItemCategories",
                column: "CategoryCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemIdentifiers_ItemId",
                schema: "master_data",
                table: "ItemIdentifiers",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemIdentifiers_Value",
                schema: "master_data",
                table: "ItemIdentifiers",
                column: "Value");

            migrationBuilder.CreateIndex(
                name: "UX_ItemIdentifiers_Type_Value_Scope",
                schema: "master_data",
                table: "ItemIdentifiers",
                columns: new[] { "Type", "Value", "Scope" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_AllowedUomIds",
                schema: "master_data",
                table: "Items",
                column: "AllowedUomIds")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.CreateIndex(
                name: "IX_Items_BaseUomId",
                schema: "master_data",
                table: "Items",
                column: "BaseUomId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_Name",
                schema: "master_data",
                table: "Items",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Items_PrimaryCategoryId",
                schema: "master_data",
                table: "Items",
                column: "PrimaryCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_PurchaseUomId",
                schema: "master_data",
                table: "Items",
                column: "PurchaseUomId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SalesUomId",
                schema: "master_data",
                table: "Items",
                column: "SalesUomId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_UpdatedAt",
                schema: "master_data",
                table: "Items",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "UX_Items_ItemCode",
                schema: "master_data",
                table: "Items",
                column: "ItemCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemUomConversions_FromUomId",
                schema: "master_data",
                table: "ItemUomConversions",
                column: "FromUomId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUomConversions_ItemId",
                schema: "master_data",
                table: "ItemUomConversions",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemUomConversions_ToUomId",
                schema: "master_data",
                table: "ItemUomConversions",
                column: "ToUomId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_Pending",
                schema: "master_data",
                table: "OutboxMessages",
                column: "OccurredAt",
                filter: "\"ProcessedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PartnerRoles_Partner_RoleType",
                schema: "master_data",
                table: "PartnerRoles",
                columns: new[] { "BusinessPartnerId", "RoleType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyAddresses_BusinessPartnerId",
                schema: "master_data",
                table: "PartyAddresses",
                column: "BusinessPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_PartyAddresses_CountryCode",
                schema: "master_data",
                table: "PartyAddresses",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "IX_PartyContactPoints_BusinessPartnerId",
                schema: "master_data",
                table: "PartyContactPoints",
                column: "BusinessPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_PartyContactPoints_Value",
                schema: "master_data",
                table: "PartyContactPoints",
                column: "Value");

            migrationBuilder.CreateIndex(
                name: "IX_PartyIdentifiers_NormalizedValue",
                schema: "master_data",
                table: "PartyIdentifiers",
                column: "NormalizedValue");

            migrationBuilder.CreateIndex(
                name: "UX_PartyIdentifiers_Partner_Type_Country_Value",
                schema: "master_data",
                table: "PartyIdentifiers",
                columns: new[] { "BusinessPartnerId", "Type", "IssuingCountry", "NormalizedValue" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyRelationships_ToPartyId",
                schema: "master_data",
                table: "PartyRelationships",
                column: "ToPartyId");

            migrationBuilder.CreateIndex(
                name: "UX_PartyRelationships_From_To_Type",
                schema: "master_data",
                table: "PartyRelationships",
                columns: new[] { "FromPartyId", "ToPartyId", "RelationshipType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemReferences_DefaultPurchaseUomId",
                schema: "master_data",
                table: "SupplierItemReferences",
                column: "DefaultPurchaseUomId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierItemReferences_ItemId",
                schema: "master_data",
                table: "SupplierItemReferences",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "UX_SupplierItemReferences_Supplier_Code",
                schema: "master_data",
                table: "SupplierItemReferences",
                columns: new[] { "SupplierPartnerId", "SupplierItemCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_SupplierItemReferences_Supplier_Item",
                schema: "master_data",
                table: "SupplierItemReferences",
                columns: new[] { "SupplierPartnerId", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierProfiles_BusinessPartnerId",
                schema: "master_data",
                table: "SupplierProfiles",
                column: "BusinessPartnerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierProfiles_Classification",
                schema: "master_data",
                table: "SupplierProfiles",
                column: "Classification");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierProfiles_DefaultOrderAddressId",
                schema: "master_data",
                table: "SupplierProfiles",
                column: "DefaultOrderAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierProfiles_DefaultRemitToAddressId",
                schema: "master_data",
                table: "SupplierProfiles",
                column: "DefaultRemitToAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitsOfMeasure_UomClassId",
                schema: "master_data",
                table: "UnitsOfMeasure",
                column: "UomClassId");

            migrationBuilder.CreateIndex(
                name: "UX_UnitsOfMeasure_Code",
                schema: "master_data",
                table: "UnitsOfMeasure",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_UomClasses_ClassCode",
                schema: "master_data",
                table: "UomClasses",
                column: "ClassCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UomConversions_FromUomId_ToUomId_EffectiveFrom",
                schema: "master_data",
                table: "UomConversions",
                columns: new[] { "FromUomId", "ToUomId", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_UomConversions_ToUomId",
                schema: "master_data",
                table: "UomConversions",
                column: "ToUomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attachments",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "AttributeLookupValues",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "AuditEntries",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "CustomerProfiles",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ImportRowResults",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ItemAttributeValues",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ItemIdentifiers",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ItemUomConversions",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "PartnerRoles",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "PartyContactPoints",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "PartyIdentifiers",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "PartyRelationships",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "SupplierItemReferences",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "SupplierProfiles",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "UomConversions",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ImportBatches",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "AttributeDefinitions",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "Items",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "PartyAddresses",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "ItemCategories",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "UnitsOfMeasure",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "BusinessPartners",
                schema: "master_data");

            migrationBuilder.DropTable(
                name: "UomClasses",
                schema: "master_data");

            migrationBuilder.DropSequence(
                name: "BusinessPartnerCodes",
                schema: "master_data");

            migrationBuilder.DropSequence(
                name: "ItemCategoryCodes",
                schema: "master_data");

            migrationBuilder.DropSequence(
                name: "ItemCodes",
                schema: "master_data");
        }
    }
}
