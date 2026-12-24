# Inventory Management System (C# Windows Forms & SQL Server)

A simple and practical desktop application for managing product inventory, built using **C# Windows Forms (.NET Framework 4.7.2)** and **Microsoft SQL Server**. It supports **User Authentication (Sign-Up & Sign-In with PBKDF2 Password Hashing)** alongside standard CRUD operations (Create, Read, Update, Delete), a clean user interface, and live search.

---

## Features

- **User Sign-Up & Sign-In**: Register new accounts with Full Name, Username, Role (`Staff`, `Manager`, `Admin`), and Password, then sign in to access the inventory dashboard.
- **PBKDF2 Password Hashing**: Passwords are salted with a random 128-bit salt and hashed using `Rfc2898DeriveBytes` (10,000 iterations) with constant-time verification—plaintext passwords are never stored.
- **Session & Logout**: Displays the currently signed-in user and role in the dashboard header, with a `Logout` button to return to the Sign-In screen.
- **View Products**: Displays all stored products with ID, name, category, quantity, unit price, supplier, and stock status in a DataGridView.
- **Add Product**: Fill out the form and save new products to the database.
- **Update Product**: Click any row in the table to load its data into the input fields, edit the details, and update the record.
- **Delete Product**: Delete unwanted or discontinued items with a confirmation prompt.
- **Live Search**: Filter items in real time by product name, category, or supplier as you type.
- **Input Validation**: Ensures valid numbers for quantity and price, validates registration/login inputs, and prevents empty required fields.
- **Clear Form**: One-click button to reset input fields and prepare for new entry.

---

## Screenshots

### 1. User Sign-Up (Create Account)
![Sign-Up Screen](docs/screenshots/signup.png)

### 2. User Sign-In
![Sign-In Screen](docs/screenshots/signin.png)

### 3. Main Application & Inventory Table
![Main Interface](docs/screenshots/dashboard_overview.png)

### 4. Updating an Existing Product
![Update Record](docs/screenshots/update_product.png)

### 5. Live Search by Keyword
![Search Filter](docs/screenshots/live_search_v2.png)

---

## Project Structure

The project separates authentication, database operations, and business logic across dedicated classes:

- **`Program.cs`**: Application entry point managing the Sign-In → Main Dashboard → Logout lifecycle.
- **`LoginForm.cs` / `LoginForm.Designer.cs`**: Sign-In window with username/password inputs and Show Password toggle.
- **`SignUpForm.cs` / `SignUpForm.Designer.cs`**: Registration window for creating new user accounts with role selection.
- **`Form1.cs` / `Form1.Designer.cs`**: Main inventory dashboard, CRUD button events, DataGridView setup, and Logout support.
- **`User.cs` / `Product.cs`**: Model classes representing user accounts and inventory products.
- **`PasswordHasher.cs`**: Generates random 128-bit salts and PBKDF2 password hashes (`Rfc2898DeriveBytes`) with constant-time verification.
- **`DbConfig.cs`**: Reads the SQL Server connection string from `App.config`.
- **`DatabaseContext.cs`**: Handles database connection opening, parameterized SQL execution, and data adapters.
- **`UserRepository.cs` / `ProductRepository.cs`**: Contains parameterized SQL queries for user accounts and product CRUD/search operations.
- **`AuthValidator.cs` / `InventoryValidator.cs`**: Validates authentication and inventory form inputs before sending data to the database.
- **`AuthService.cs` / `InventoryService.cs`**: Service classes connecting the UI actions with the repositories.
- **`database/schema.sql`**: SQL script to create `InventoryManagementDB`, `Users`, and `Products` tables with sample data.

---

## Database Setup

1. Open **SQL Server Management Studio (SSMS)**.
2. Connect to your SQL Server instance (e.g., `.\MSSQL` or `.\SQLEXPRESS`).
3. Open the file `database/schema.sql` and run it (or press **F5**).
   - This creates the `InventoryManagementDB` database.
   - Creates the `Users` and `Products` tables.
   - Inserts sample product records.

### Table Schemas:
```sql
CREATE TABLE Users (
    UserID       INT PRIMARY KEY IDENTITY(1,1),
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role         NVARCHAR(30) NOT NULL DEFAULT 'Staff',
    CreatedAt    DATETIME DEFAULT GETDATE()
);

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
