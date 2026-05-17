using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace store_system.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AlterDatabase()
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "delivery_person",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
            //        phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "payment_methods",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        name = table.Column<string>(type: "enum('cash','card','transfer')", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "roles",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "stores",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
            //        city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        subscription_plan = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
            //        subscription_start = table.Column<DateTime>(type: "date", nullable: true),
            //        subscription_end = table.Column<DateTime>(type: "date", nullable: true),
            //        is_active = table.Column<bool>(type: "tinyint(1)", nullable: true, defaultValueSql: "'1'"),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "invoice_payments",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        invoice_type = table.Column<string>(type: "enum('sale','purchase')", nullable: true),
            //        invoice_id = table.Column<long>(type: "bigint", nullable: true),
            //        payment_method_id = table.Column<long>(type: "bigint", nullable: true),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "invoice_payments_ibfk_1",
            //            column: x => x.payment_method_id,
            //            principalTable: "payment_methods",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "expense_categories",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "expense_categories_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "financial_summary",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        total_sales = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true),
            //        total_purchases = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true),
            //        total_expenses = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true),
            //        total_profit = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true),
            //        updated_at = table.Column<DateTime>(type: "datetime", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "financial_summary_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "owner_invoices",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: false),
            //        invoice_type = table.Column<string>(type: "enum('subscription','extra_feature','commission')", nullable: true),
            //        period_start = table.Column<DateTime>(type: "date", nullable: true),
            //        period_end = table.Column<DateTime>(type: "date", nullable: true),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: false),
            //        remaining_amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        status = table.Column<string>(type: "enum('unpaid','partially_paid','paid')", nullable: true, defaultValueSql: "'unpaid'"),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "owner_invoices_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "owner_store_balances",
            //    columns: table => new
            //    {
            //        store_id = table.Column<long>(type: "bigint", nullable: false),
            //        total_due = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true, defaultValueSql: "'0.00'"),
            //        total_paid = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true, defaultValueSql: "'0.00'"),
            //        balance = table.Column<decimal>(type: "decimal(14,2)", precision: 14, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.store_id);
            //        table.ForeignKey(
            //            name: "owner_store_balances_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "product_categories",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "product_categories_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "suppliers",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
            //        phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
            //        address = table.Column<string>(type: "text", nullable: true),
            //        balance = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'", comment: "موجب: له | سالب: عليه"),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "suppliers_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "users",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: false),
            //        role_id = table.Column<long>(type: "bigint", nullable: false),
            //        name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
            //        phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
            //        password_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
            //        city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        warehouse_id = table.Column<long>(type: "bigint", nullable: true),
            //        is_active = table.Column<bool>(type: "tinyint(1)", nullable: true, defaultValueSql: "'1'"),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "users_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "users_ibfk_2",
            //            column: x => x.role_id,
            //            principalTable: "roles",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "warehouses",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        city = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "warehouses_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "expenses",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        category_id = table.Column<long>(type: "bigint", nullable: true),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        expense_date = table.Column<DateTime>(type: "datetime", nullable: true),
            //        notes = table.Column<string>(type: "text", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "expenses_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "expenses_ibfk_2",
            //            column: x => x.category_id,
            //            principalTable: "expense_categories",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "owner_payments",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: false),
            //        owner_invoice_id = table.Column<long>(type: "bigint", nullable: true),
            //        payment_method = table.Column<string>(type: "enum('cash','transfer','card')", nullable: true),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: false),
            //        paid_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "owner_payments_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "owner_payments_ibfk_2",
            //            column: x => x.owner_invoice_id,
            //            principalTable: "owner_invoices",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "products",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        category_id = table.Column<long>(type: "bigint", nullable: true),
            //        name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
            //        barcode = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        image_url = table.Column<string>(type: "text", nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "products_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "products_ibfk_2",
            //            column: x => x.category_id,
            //            principalTable: "product_categories",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "cashier_shifts",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        cashier_id = table.Column<long>(type: "bigint", nullable: true),
            //        start_time = table.Column<DateTime>(type: "datetime", nullable: true),
            //        end_time = table.Column<DateTime>(type: "datetime", nullable: true),
            //        total_sales = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        total_cash = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        total_card = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        total_transfer = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        is_closed = table.Column<bool>(type: "tinyint(1)", nullable: true, defaultValueSql: "'0'")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "cashier_shifts_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "cashier_shifts_ibfk_2",
            //            column: x => x.cashier_id,
            //            principalTable: "users",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "custodies",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: false),
            //        user_id = table.Column<long>(type: "bigint", nullable: false),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: false),
            //        remaining_amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: false),
            //        status = table.Column<string>(type: "enum('open','closed')", nullable: true, defaultValueSql: "'open'"),
            //        notes = table.Column<string>(type: "text", nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
            //        closed_at = table.Column<DateTime>(type: "datetime", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "custodies_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "custodies_ibfk_2",
            //            column: x => x.user_id,
            //            principalTable: "users",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "system_logs",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        user_id = table.Column<long>(type: "bigint", nullable: true),
            //        action = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
            //        table_name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
            //        record_id = table.Column<long>(type: "bigint", nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "system_logs_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "system_logs_ibfk_2",
            //            column: x => x.user_id,
            //            principalTable: "users",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "purchase_invoices",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        supplier_id = table.Column<long>(type: "bigint", nullable: true),
            //        warehouse_id = table.Column<long>(type: "bigint", nullable: true),
            //        total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        tax_amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        tax_rate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, nullable: true, defaultValueSql: "'0.00'"),
            //        paid = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        remaining = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "purchase_invoices_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "purchase_invoices_ibfk_2",
            //            column: x => x.supplier_id,
            //            principalTable: "suppliers",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "purchase_invoices_ibfk_3",
            //            column: x => x.warehouse_id,
            //            principalTable: "warehouses",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "warehouse_products",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        warehouse_id = table.Column<long>(type: "bigint", nullable: true),
            //        product_id = table.Column<long>(type: "bigint", nullable: true),
            //        quantity = table.Column<int>(type: "int", nullable: true, defaultValueSql: "'0'"),
            //        min_quantity = table.Column<int>(type: "int", nullable: true, defaultValueSql: "'0'"),
            //        damaged_quantity = table.Column<int>(type: "int", nullable: true, defaultValueSql: "'0'"),
            //        production_date = table.Column<DateTime>(type: "date", nullable: true),
            //        expiry_date = table.Column<DateTime>(type: "date", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "warehouse_products_ibfk_1",
            //            column: x => x.warehouse_id,
            //            principalTable: "warehouses",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "warehouse_products_ibfk_2",
            //            column: x => x.product_id,
            //            principalTable: "products",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "sales_invoices",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        store_id = table.Column<long>(type: "bigint", nullable: true),
            //        warehouse_id = table.Column<long>(type: "bigint", nullable: true),
            //        cashier_id = table.Column<long>(type: "bigint", nullable: true),
            //        shift_id = table.Column<long>(type: "bigint", nullable: true),
            //        customer_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
            //        customer_phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
            //        total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        discount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        tax_amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true, defaultValueSql: "'0.00'"),
            //        tax_rate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, nullable: true, defaultValueSql: "'0.00'"),
            //        net_total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        order_type = table.Column<string>(type: "enum('in_store','delivery')", nullable: true),
            //        status = table.Column<string>(type: "enum('completed','pending','delivering')", nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "sales_invoices_ibfk_1",
            //            column: x => x.store_id,
            //            principalTable: "stores",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "sales_invoices_ibfk_2",
            //            column: x => x.warehouse_id,
            //            principalTable: "warehouses",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "sales_invoices_ibfk_3",
            //            column: x => x.cashier_id,
            //            principalTable: "users",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "sales_invoices_ibfk_4",
            //            column: x => x.shift_id,
            //            principalTable: "cashier_shifts",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "custody_transactions",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        custody_id = table.Column<long>(type: "bigint", nullable: false),
            //        transaction_type = table.Column<string>(type: "enum('issue','settlement','return')", nullable: true),
            //        amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: false),
            //        notes = table.Column<string>(type: "text", nullable: true),
            //        created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "custody_transactions_ibfk_1",
            //            column: x => x.custody_id,
            //            principalTable: "custodies",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "purchase_invoice_items",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        invoice_id = table.Column<long>(type: "bigint", nullable: true),
            //        product_id = table.Column<long>(type: "bigint", nullable: true),
            //        quantity = table.Column<int>(type: "int", nullable: true),
            //        cost_price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true),
            //        sale_price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "purchase_invoice_items_ibfk_1",
            //            column: x => x.invoice_id,
            //            principalTable: "purchase_invoices",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "purchase_invoice_items_ibfk_2",
            //            column: x => x.product_id,
            //            principalTable: "products",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "deliveries",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        invoice_id = table.Column<long>(type: "bigint", nullable: true),
            //        delivery_person_id = table.Column<long>(type: "bigint", nullable: true),
            //        pickup_time = table.Column<DateTime>(type: "datetime", nullable: true),
            //        delivered_time = table.Column<DateTime>(type: "datetime", nullable: true),
            //        is_settled = table.Column<bool>(type: "tinyint(1)", nullable: true, defaultValueSql: "'0'")
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "deliveries_ibfk_1",
            //            column: x => x.invoice_id,
            //            principalTable: "sales_invoices",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "deliveries_ibfk_2",
            //            column: x => x.delivery_person_id,
            //            principalTable: "delivery_person",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateTable(
            //    name: "sales_invoice_items",
            //    columns: table => new
            //    {
            //        id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            //        invoice_id = table.Column<long>(type: "bigint", nullable: true),
            //        product_id = table.Column<long>(type: "bigint", nullable: true),
            //        quantity = table.Column<int>(type: "int", nullable: true),
            //        price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PRIMARY", x => x.id);
            //        table.ForeignKey(
            //            name: "sales_invoice_items_ibfk_1",
            //            column: x => x.invoice_id,
            //            principalTable: "sales_invoices",
            //            principalColumn: "id");
            //        table.ForeignKey(
            //            name: "sales_invoice_items_ibfk_2",
            //            column: x => x.product_id,
            //            principalTable: "products",
            //            principalColumn: "id");
            //    })
            //    .Annotation("MySQL:Charset", "utf8mb4");

            //migrationBuilder.CreateIndex(
            //    name: "cashier_id",
            //    table: "cashier_shifts",
            //    column: "cashier_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id",
            //    table: "cashier_shifts",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id1",
            //    table: "custodies",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "user_id",
            //    table: "custodies",
            //    column: "user_id");

            //migrationBuilder.CreateIndex(
            //    name: "custody_id",
            //    table: "custody_transactions",
            //    column: "custody_id");

            //migrationBuilder.CreateIndex(
            //    name: "delivery_person_id",
            //    table: "deliveries",
            //    column: "delivery_person_id");

            //migrationBuilder.CreateIndex(
            //    name: "invoice_id",
            //    table: "deliveries",
            //    column: "invoice_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id3",
            //    table: "expense_categories",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "category_id",
            //    table: "expenses",
            //    column: "category_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id2",
            //    table: "expenses",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id4",
            //    table: "financial_summary",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "payment_method_id",
            //    table: "invoice_payments",
            //    column: "payment_method_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id5",
            //    table: "owner_invoices",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "owner_invoice_id",
            //    table: "owner_payments",
            //    column: "owner_invoice_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id6",
            //    table: "owner_payments",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id8",
            //    table: "product_categories",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "category_id1",
            //    table: "products",
            //    column: "category_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id7",
            //    table: "products",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "invoice_id1",
            //    table: "purchase_invoice_items",
            //    column: "invoice_id");

            //migrationBuilder.CreateIndex(
            //    name: "product_id",
            //    table: "purchase_invoice_items",
            //    column: "product_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id9",
            //    table: "purchase_invoices",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "supplier_id",
            //    table: "purchase_invoices",
            //    column: "supplier_id");

            //migrationBuilder.CreateIndex(
            //    name: "warehouse_id",
            //    table: "purchase_invoices",
            //    column: "warehouse_id");

            //migrationBuilder.CreateIndex(
            //    name: "name",
            //    table: "roles",
            //    column: "name",
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "invoice_id2",
            //    table: "sales_invoice_items",
            //    column: "invoice_id");

            //migrationBuilder.CreateIndex(
            //    name: "product_id1",
            //    table: "sales_invoice_items",
            //    column: "product_id");

            //migrationBuilder.CreateIndex(
            //    name: "cashier_id1",
            //    table: "sales_invoices",
            //    column: "cashier_id");

            //migrationBuilder.CreateIndex(
            //    name: "shift_id",
            //    table: "sales_invoices",
            //    column: "shift_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id10",
            //    table: "sales_invoices",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "warehouse_id1",
            //    table: "sales_invoices",
            //    column: "warehouse_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id11",
            //    table: "suppliers",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id12",
            //    table: "system_logs",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "user_id1",
            //    table: "system_logs",
            //    column: "user_id");

            //migrationBuilder.CreateIndex(
            //    name: "role_id",
            //    table: "users",
            //    column: "role_id");

            //migrationBuilder.CreateIndex(
            //    name: "store_id13",
            //    table: "users",
            //    column: "store_id");

            //migrationBuilder.CreateIndex(
            //    name: "product_id2",
            //    table: "warehouse_products",
            //    column: "product_id");

            //migrationBuilder.CreateIndex(
            //    name: "warehouse_id2",
            //    table: "warehouse_products",
            //    columns: new[] { "warehouse_id", "product_id", "expiry_date" },
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "store_id14",
            //    table: "warehouses",
            //    column: "store_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "custody_transactions");

            //migrationBuilder.DropTable(
            //    name: "deliveries");

            //migrationBuilder.DropTable(
            //    name: "expenses");

            //migrationBuilder.DropTable(
            //    name: "financial_summary");

            //migrationBuilder.DropTable(
            //    name: "invoice_payments");

            //migrationBuilder.DropTable(
            //    name: "owner_payments");

            //migrationBuilder.DropTable(
            //    name: "owner_store_balances");

            //migrationBuilder.DropTable(
            //    name: "purchase_invoice_items");

            //migrationBuilder.DropTable(
            //    name: "sales_invoice_items");

            //migrationBuilder.DropTable(
            //    name: "system_logs");

            //migrationBuilder.DropTable(
            //    name: "warehouse_products");

            //migrationBuilder.DropTable(
            //    name: "custodies");

            //migrationBuilder.DropTable(
            //    name: "delivery_person");

            //migrationBuilder.DropTable(
            //    name: "expense_categories");

            //migrationBuilder.DropTable(
            //    name: "payment_methods");

            //migrationBuilder.DropTable(
            //    name: "owner_invoices");

            //migrationBuilder.DropTable(
            //    name: "purchase_invoices");

            //migrationBuilder.DropTable(
            //    name: "sales_invoices");

            //migrationBuilder.DropTable(
            //    name: "products");

            //migrationBuilder.DropTable(
            //    name: "suppliers");

            //migrationBuilder.DropTable(
            //    name: "warehouses");

            //migrationBuilder.DropTable(
            //    name: "cashier_shifts");

            //migrationBuilder.DropTable(
            //    name: "product_categories");

            //migrationBuilder.DropTable(
            //    name: "users");

            //migrationBuilder.DropTable(
            //    name: "stores");

            //migrationBuilder.DropTable(
            //    name: "roles");
        }
    }
}
