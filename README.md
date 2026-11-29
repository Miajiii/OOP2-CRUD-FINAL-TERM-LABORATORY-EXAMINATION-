# Inventory Management System (C# Windows Forms & SQL Server)

A simple and practical desktop application for managing product inventory, built using **C# Windows Forms (.NET Framework 4.7.2)** and **Microsoft SQL Server**. It supports standard CRUD operations (Create, Read, Update, Delete) with a clean user interface and live search.

---

## Features

- **View Products**: Displays all stored products with ID, name, category, quantity, unit price, supplier, and stock status in a DataGridView.
- **Add Product**: Fill out the form and save new products to the database.
- **Update Product**: Click any row in the table to load its data into the input fields, edit the details, and update the record.
- **Delete Product**: Delete unwanted or discontinued items with a confirmation prompt.
- **Live Search**: Filter items in real time by product name, category, or supplier as you type.
- **Input Validation**: Ensures valid numbers for quantity and price, and prevents empty required fields.
- **Clear Form**: One-click button to reset input fields and prepare for new entry.

---

## Screenshots

### 1. Main Application & Inventory Table
![Main Interface](docs/screenshots/dashboard_overview.png)

### 2. Updating an Existing Product
![Update Record](docs/screenshots/update_product.png)

### 3. Live Search by Keyword
![Search Filter](docs/screenshots/live_search.png)

---

## Project Structure

The project separates database operations and business logic across dedicated classes:

- **`Form1.cs` / `Form1.Designer.cs`**: Main user interface, button click events, and DataGridView setup.
- **`Product.cs`**: Model class representing a product item.
- **`DbConfig.cs`**: Reads the SQL Server connection string from `App.config`.
- **`DatabaseContext.cs`**: Handles database connection opening, SQL execution, and data adapters.
- **`ProductRepository.cs`**: Contains SQL queries for insert, select, update, delete, and search.
- **`InventoryValidator.cs`**: Validates form inputs before sending data to the database.
- **`InventoryService.cs`**: Service class connecting the UI actions with the data repository.
- **`database/schema.sql`**: SQL script to create the database and `Products` table with sample data.

---

## Database Setup

1. Open **SQL Server Management Studio (SSMS)**.
2. Connect to your SQL Server instance (e.g., `.\MSSQL` or `.\SQLEXPRESS`).
3. Open the file `database/schema.sql` and run it (or press **F5**).
   - This creates the `InventoryManagementDB` database.
   - Creates the `Products` table.
   - Inserts sample records.

### Table Schema:
```sql
CREATE TABLE Products (
    ProductID   INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(50) NOT NULL,
    Quantity    INT NOT NULL DEFAULT 0,
    UnitPrice   DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    Supplier    NVARCHAR(100),
    Status      NVARCHAR(20) NOT NULL DEFAULT 'In Stock',
    CreatedAt   DATETIME DEFAULT GETDATE()
);
```

---

## How to Run the Project

1. Open `InventoryManagement.sln` in **Visual Studio**.
2. If your SQL Server instance name is not `.\MSSQL`, update the connection string in `App.config`:
   ```xml
   <connectionStrings>
     <add name="InventoryDB"
          connectionString="Data Source=.\MSSQL;Initial Catalog=InventoryManagementDB;Integrated Security=True;TrustServerCertificate=True;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
3. Press **F5** (or click **Start**) to build and run the application.

---

## Built With

- **Language**: C#
- **Framework**: .NET Framework 4.7.2 (Windows Forms)
- **Database**: Microsoft SQL Server
- **Data Access**: ADO.NET (SqlClient)
- **IDE**: Microsoft Visual Studio
