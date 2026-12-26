using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PriceTags.Migrations;

/// <inheritdoc />
public partial class _20261225214304_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Category",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Category", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Certificate",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                issued_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Орган, що видав сертифікат"),
                valid_until = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Certificate", x => x.id);
            },
            comment: "Сертифікати якості, безпеки від виробників");

        migrationBuilder.CreateTable(
            name: "Country",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Country", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Discount",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                discount_percent = table.Column<float>(type: "real", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Discount", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Label",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                color_hex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true, comment: "Колір мітки у форматі #RRGGBB")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Label", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Market",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Market", x => x.id);
            },
            comment: "Ринки збуту країн");

        migrationBuilder.CreateTable(
            name: "Ordering",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                order_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                price_EUR = table.Column<decimal>(type: "money", nullable: true),
                packing_unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                min_order_quantity = table.Column<short>(type: "smallint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ordering", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Producer",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Producer", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Service",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Service", x => x.id);
            },
            comment: "Послуги, які надають постачальники");

        migrationBuilder.CreateTable(
            name: "Standard",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true, comment: "Повна назва стандарту")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Standard", x => x.id);
            },
            comment: "Стандарти, що застосовуються до категорій товарів");

        migrationBuilder.CreateTable(
            name: "Supplier",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Supplier", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Region",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                id_country = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Region", x => x.id);
                table.ForeignKey(
                    name: "FK_Region_Country",
                    column: x => x.id_country,
                    principalTable: "Country",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CountryMarket",
            columns: table => new
            {
                CountriesId = table.Column<int>(type: "int", nullable: false),
                MarketsId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CountryMarket", x => new { x.CountriesId, x.MarketsId });
                table.ForeignKey(
                    name: "FK_CountryMarket_Country_CountriesId",
                    column: x => x.CountriesId,
                    principalTable: "Country",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CountryMarket_Market_MarketsId",
                    column: x => x.MarketsId,
                    principalTable: "Market",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProducerCertificate",
            columns: table => new
            {
                CertificatesId = table.Column<int>(type: "int", nullable: false),
                ProducersId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProducerCertificate", x => new { x.CertificatesId, x.ProducersId });
                table.ForeignKey(
                    name: "FK_ProducerCertificate_Certificate_CertificatesId",
                    column: x => x.CertificatesId,
                    principalTable: "Certificate",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProducerCertificate_Producer_ProducersId",
                    column: x => x.ProducersId,
                    principalTable: "Producer",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Product",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                product_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                id_category = table.Column<int>(type: "int", nullable: false),
                price_EUR = table.Column<decimal>(type: "money", nullable: true),
                quantity = table.Column<int>(type: "int", nullable: true),
                id_producer = table.Column<int>(type: "int", nullable: false),
                id_ordering = table.Column<int>(type: "int", nullable: true),
                id_discount = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Product", x => x.id);
                table.ForeignKey(
                    name: "FK_Product_Category",
                    column: x => x.id_category,
                    principalTable: "Category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Product_Discount",
                    column: x => x.id_discount,
                    principalTable: "Discount",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Product_Ordering",
                    column: x => x.id_ordering,
                    principalTable: "Ordering",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Product_Producer",
                    column: x => x.id_producer,
                    principalTable: "Producer",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            },
            comment: "Основна таблиця товарів");

        migrationBuilder.CreateTable(
            name: "CategoryStandard",
            columns: table => new
            {
                CategoriesId = table.Column<int>(type: "int", nullable: false),
                StandardsId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategoryStandard", x => new { x.CategoriesId, x.StandardsId });
                table.ForeignKey(
                    name: "FK_CategoryStandard_Category_CategoriesId",
                    column: x => x.CategoriesId,
                    principalTable: "Category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CategoryStandard_Standard_StandardsId",
                    column: x => x.StandardsId,
                    principalTable: "Standard",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SupplierService",
            columns: table => new
            {
                ServicesId = table.Column<int>(type: "int", nullable: false),
                SuppliersId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupplierService", x => new { x.ServicesId, x.SuppliersId });
                table.ForeignKey(
                    name: "FK_SupplierService_Service_ServicesId",
                    column: x => x.ServicesId,
                    principalTable: "Service",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SupplierService_Supplier_SuppliersId",
                    column: x => x.SuppliersId,
                    principalTable: "Supplier",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "City",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                id_region = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_City", x => x.id);
                table.ForeignKey(
                    name: "FK_City_Region",
                    column: x => x.id_region,
                    principalTable: "Region",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Delivery",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                id_product = table.Column<int>(type: "int", nullable: false),
                id_supplier = table.Column<int>(type: "int", nullable: false),
                price_EUR = table.Column<decimal>(type: "money", nullable: true),
                quantity = table.Column<int>(type: "int", nullable: true),
                date_of_delivery = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Delivery", x => x.id);
                table.ForeignKey(
                    name: "FK_Delivery_Product",
                    column: x => x.id_product,
                    principalTable: "Product",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Delivery_Supplier",
                    column: x => x.id_supplier,
                    principalTable: "Supplier",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProductLabel",
            columns: table => new
            {
                LabelsId = table.Column<int>(type: "int", nullable: false),
                ProductsId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductLabel", x => new { x.LabelsId, x.ProductsId });
                table.ForeignKey(
                    name: "FK_ProductLabel_Label_LabelsId",
                    column: x => x.LabelsId,
                    principalTable: "Label",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProductLabel_Product_ProductsId",
                    column: x => x.ProductsId,
                    principalTable: "Product",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Warranty",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                id_product = table.Column<int>(type: "int", nullable: false),
                price_EUR = table.Column<decimal>(type: "money", nullable: true),
                quantity = table.Column<int>(type: "int", nullable: true),
                warranty_end_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Warranty", x => x.id);
                table.ForeignKey(
                    name: "FK_Warranty_Product",
                    column: x => x.id_product,
                    principalTable: "Product",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Address",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                street = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                id_city = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Address", x => x.id);
                table.ForeignKey(
                    name: "FK_Address_City",
                    column: x => x.id_city,
                    principalTable: "City",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProducerAddress",
            columns: table => new
            {
                AddressesId = table.Column<int>(type: "int", nullable: false),
                ProducersId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProducerAddress", x => new { x.AddressesId, x.ProducersId });
                table.ForeignKey(
                    name: "FK_ProducerAddress_Address_AddressesId",
                    column: x => x.AddressesId,
                    principalTable: "Address",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProducerAddress_Producer_ProducersId",
                    column: x => x.ProducersId,
                    principalTable: "Producer",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SupplierAddress",
            columns: table => new
            {
                AddressesId = table.Column<int>(type: "int", nullable: false),
                SuppliersId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupplierAddress", x => new { x.AddressesId, x.SuppliersId });
                table.ForeignKey(
                    name: "FK_SupplierAddress_Address_AddressesId",
                    column: x => x.AddressesId,
                    principalTable: "Address",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SupplierAddress_Supplier_SuppliersId",
                    column: x => x.SuppliersId,
                    principalTable: "Supplier",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Address_id_city",
            table: "Address",
            column: "id_city");

        migrationBuilder.CreateIndex(
            name: "IX_CategoryStandard_StandardsId",
            table: "CategoryStandard",
            column: "StandardsId");

        migrationBuilder.CreateIndex(
            name: "IX_City_id_region",
            table: "City",
            column: "id_region");

        migrationBuilder.CreateIndex(
            name: "IX_CountryMarket_MarketsId",
            table: "CountryMarket",
            column: "MarketsId");

        migrationBuilder.CreateIndex(
            name: "IX_Delivery_id_product",
            table: "Delivery",
            column: "id_product");

        migrationBuilder.CreateIndex(
            name: "IX_Delivery_id_supplier",
            table: "Delivery",
            column: "id_supplier");

        migrationBuilder.CreateIndex(
            name: "IX_ProducerAddress_ProducersId",
            table: "ProducerAddress",
            column: "ProducersId");

        migrationBuilder.CreateIndex(
            name: "IX_ProducerCertificate_ProducersId",
            table: "ProducerCertificate",
            column: "ProducersId");

        migrationBuilder.CreateIndex(
            name: "IX_Product_id_category",
            table: "Product",
            column: "id_category");

        migrationBuilder.CreateIndex(
            name: "IX_Product_id_discount",
            table: "Product",
            column: "id_discount");

        migrationBuilder.CreateIndex(
            name: "IX_Product_id_ordering",
            table: "Product",
            column: "id_ordering");

        migrationBuilder.CreateIndex(
            name: "IX_Product_id_producer",
            table: "Product",
            column: "id_producer");

        migrationBuilder.CreateIndex(
            name: "IX_ProductLabel_ProductsId",
            table: "ProductLabel",
            column: "ProductsId");

        migrationBuilder.CreateIndex(
            name: "IX_Region_id_country",
            table: "Region",
            column: "id_country");

        migrationBuilder.CreateIndex(
            name: "IX_SupplierAddress_SuppliersId",
            table: "SupplierAddress",
            column: "SuppliersId");

        migrationBuilder.CreateIndex(
            name: "IX_SupplierService_SuppliersId",
            table: "SupplierService",
            column: "SuppliersId");

        migrationBuilder.CreateIndex(
            name: "IX_Warranty_id_product",
            table: "Warranty",
            column: "id_product");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CategoryStandard");

        migrationBuilder.DropTable(
            name: "CountryMarket");

        migrationBuilder.DropTable(
            name: "Delivery");

        migrationBuilder.DropTable(
            name: "ProducerAddress");

        migrationBuilder.DropTable(
            name: "ProducerCertificate");

        migrationBuilder.DropTable(
            name: "ProductLabel");

        migrationBuilder.DropTable(
            name: "SupplierAddress");

        migrationBuilder.DropTable(
            name: "SupplierService");

        migrationBuilder.DropTable(
            name: "Warranty");

        migrationBuilder.DropTable(
            name: "Standard");

        migrationBuilder.DropTable(
            name: "Market");

        migrationBuilder.DropTable(
            name: "Certificate");

        migrationBuilder.DropTable(
            name: "Label");

        migrationBuilder.DropTable(
            name: "Address");

        migrationBuilder.DropTable(
            name: "Service");

        migrationBuilder.DropTable(
            name: "Supplier");

        migrationBuilder.DropTable(
            name: "Product");

        migrationBuilder.DropTable(
            name: "City");

        migrationBuilder.DropTable(
            name: "Category");

        migrationBuilder.DropTable(
            name: "Discount");

        migrationBuilder.DropTable(
            name: "Ordering");

        migrationBuilder.DropTable(
            name: "Producer");

        migrationBuilder.DropTable(
            name: "Region");

        migrationBuilder.DropTable(
            name: "Country");
    }
}
