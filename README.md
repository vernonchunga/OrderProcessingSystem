# Order Processing System

## 1. Project Overview

The Order Processing System is a C# console application built using .NET 10. It processes customer orders stored in JSON files, calculates order totals, applies pricing rules, generates sales reports using LINQ, and exports the reports to JSON files.

The application demonstrates object-oriented programming, file handling, JSON serialization and deserialization, LINQ operations, exception handling, and automated testing.

## 2. Features

- Reads customer orders from JSON files.
- Deserializes JSON data into C# objects.
- Validates incoming order information.
- Handles missing files and malformed JSON safely.
- Calculates individual product totals and order subtotals.
- Applies bulk and large-order discounts.
- Generates sales reports using LINQ.
- Identifies the top five customers by spending.
- Calculates sales grouped by date.
- Exports generated reports to JSON files.
- Includes automated unit tests using xUnit.

## 3. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET 10 | Application framework |
| System.Text.Json | JSON processing |
| LINQ | Data querying and reporting |
| xUnit | Automated testing |
| Git | Version control |
| GitHub | Source code hosting |

## 4. Project Structure

```text
OrderProcessingSystem/
│
├── OrderProcessingSystem/
│   ├── Models/
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   └── OrderReport.cs
│   │
│   ├── Services/
│   │   ├── JsonFileService.cs
│   │   ├── PricingService.cs
│   │   └── ReportService.cs
│   │
│   ├── Data/
│   │   └── orders.json
│   │
│   └── Program.cs
│
├── OrderProcessingSystem.Tests/
│   └── Services/
│       ├── PricingServiceTests.cs
│       ├── ReportServiceTests.cs
│       └── JsonFileServiceTests.cs
│
├── reports/
│   └── sales-report.json
│
├── OrderProcessingSystem.sln
└── README.md
```

## 5. Architecture and Design

The application follows a simple layered architecture.

### Models

The Models folder contains the application's data structures.

- Customer: Stores customer information.
- Order: Represents a customer order.
- OrderItem: Represents individual products within an order.
- OrderReport: Stores generated sales reports.

### Services

The Services folder contains the application's business logic.

- JsonFileService: Reads, validates and writes JSON files.
- PricingService: Calculates order totals and applies discounts.
- ReportService: Generates sales reports using LINQ.

### Program.cs

The entry point of the application. It coordinates the services and executes the order-processing workflow.

### Testing

The test project uses xUnit to verify pricing calculations, report generation, JSON processing and error handling.

## 6. Pricing Rules

The application implements the following pricing rules:

| Rule | Condition | Discount |
|---|---|---|
| Standard pricing | No discount condition met | 0% |
| Bulk discount | 10 or more units in an order | 10% |
| Large-order discount | Subtotal of K1,000 or more | 15% |

The large-order discount takes priority over the bulk discount. Discounts are not combined.

All monetary calculations use the C# decimal data type.

## 7. LINQ Reporting

The application generates the following reports:

- Total sales.
- Total number of orders.
- Total number of unique customers.
- Top five customers ranked by total spending.
- Sales grouped by calendar date.

LINQ operations include:

- GroupBy()
- Select()
- Distinct()
- Sum()
- OrderBy()
- OrderByDescending()
- Take()
- Count()

## 8. Installation and Setup

### Prerequisites

- .NET 10 SDK
- Visual Studio 2022 or later with .NET 10 support.
- Git

### Clone the repository

```bash
git clone https://github.com/vernonchunga/OrderProcessingSystem.git
```

### Navigate to the project

```bash
cd OrderProcessingSystem
```

### Restore dependencies

```bash
dotnet restore
```

### Build the application

```bash
dotnet build
```

### Run the application

```bash
dotnet run --project OrderProcessingSystem
```

The application reads orders from the Data/orders.json file and generates a sales report.

## 9. Running Automated Tests

The project uses xUnit for automated testing.

Run all tests using:

```bash
dotnet test
```

The tests cover:

- Subtotal calculations.
- Bulk discount calculations.
- Large-order discounts.
- Discount priority.
- Final order totals.
- Total sales calculations.
- Unique customer counting.
- Top customer rankings.
- Daily sales grouping.
- JSON file reading.
- Invalid JSON handling.
- Missing file handling.
- Invalid order items.
- Report exporting.

Current test coverage includes 16 automated test cases.

## 10. Sample Output

Using the provided sample orders, the expected sales summary is:

| Metric | Result |
|---|---:|
| Total Orders | 5 |
| Unique Customers | 3 |
| Total Sales | K3,627.50 |

The generated report is saved as:

```text
reports/sales-report.json
```

## 11. Assumptions

The following assumptions were made during development:

1. Each order must have a valid customer, order ID, order date and at least one valid product.
2. Orders containing invalid products are rejected entirely.
3. Product prices must be greater than zero.
4. Product quantities must be positive integers.
5. Customer IDs uniquely identify customers.
6. An order qualifies for a bulk discount when its total quantity reaches 10 units.
7. An order qualifies for a large-order discount when its subtotal reaches K1,000.
8. Large-order discounts take priority over bulk discounts.
9. Discounts are mutually exclusive and are not combined.
10. All monetary calculations are performed using decimal values in Zambian Kwacha.

## 12. Known Limitations

- The application uses JSON files rather than a database.
- There is no graphical user interface.
- Pricing rules are currently hardcoded.
- The application processes orders from a single input file.
- Invalid orders are skipped rather than stored for later correction.
- The application does not provide persistent transaction history.
- Automated tests focus on core business logic and file-processing scenarios.

## 13. Future Improvements

Potential improvements include:

- Database integration using Entity Framework Core.
- Configurable pricing rules.
- Improved logging and error reporting.
- A graphical user interface.
- Support for multiple input files.
- More comprehensive integration testing.

## Git Branching Strategy

This project uses the following Git branching strategy:

- **main:** Contains the stable version of the application.
- **develop:** Used to integrate completed features before merging into main.
- **feature/order-processing:** Used to implement the order processing functionality.

Completed features are merged into develop, and the tested develop branch is subsequently merged into main.

## 14. Author

Developed as a C# order-processing application demonstrating JSON processing, business-rule implementation, LINQ reporting, file management and automated testing.