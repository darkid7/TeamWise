using System;
using System.IO;
using Microsoft.Data.Sqlite;
using TeamWise.Models;

namespace TeamWise.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var databasePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "teamwise.db");
        var databaseDirectory = Path.GetDirectoryName(databasePath);

        if (!Directory.Exists(databaseDirectory))
        {
            Directory.CreateDirectory(databaseDirectory!);
        }

        _connectionString = $"Data Source={databasePath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // First, check if we need to migrate from old schema
        CheckAndMigrateSchema(connection);

        // Create Roles table
        var createRolesTable = @"
        CREATE TABLE IF NOT EXISTS Roles (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL UNIQUE,
            Description TEXT
        );";

        // Create TeamMembers table with Role as foreign key
        var createTeamMembersTable = @"
        CREATE TABLE IF NOT EXISTS TeamMembers (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Email TEXT NOT NULL UNIQUE,
            RoleId INTEGER NOT NULL,
            IsActive INTEGER DEFAULT 1,
            FOREIGN KEY(RoleId) REFERENCES Roles(Id)
        );";

        // Create Orders table - ENHANCED VERSION
        var createOrdersTable = @"
        CREATE TABLE IF NOT EXISTS Orders (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL,
            Description TEXT,
            Amount REAL NOT NULL,
            CreatedDate TEXT NOT NULL,
            DueDate TEXT NOT NULL,
            Status INTEGER NOT NULL DEFAULT 0,
            Progress INTEGER NOT NULL DEFAULT 0,
            IsUrgent INTEGER DEFAULT 0,
            IsBilled INTEGER DEFAULT 0,
            AssignedToId INTEGER,
            CustomerName TEXT NOT NULL,
            CustomerEmail TEXT NOT NULL,
            FOREIGN KEY(AssignedToId) REFERENCES TeamMembers(Id)
        );";

        // Create OrderProducts table
        var createOrderProductsTable = @"
        CREATE TABLE IF NOT EXISTS OrderProducts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderId INTEGER NOT NULL,
            ProductName TEXT NOT NULL,
            ProductDetails TEXT,
            FOREIGN KEY(OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
        );";

        // Create CustomFields table
        var createCustomFieldsTable = @"
        CREATE TABLE IF NOT EXISTS CustomFields (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderId INTEGER NOT NULL,
            Name TEXT NOT NULL,
            FieldType INTEGER NOT NULL,
            StringValue TEXT,
            DropdownOptions TEXT,
            SelectedOption TEXT,
            FOREIGN KEY(OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
        );";

        using (var command = new SqliteCommand(createRolesTable, connection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createTeamMembersTable, connection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createOrdersTable, connection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createOrderProductsTable, connection))
        {
            command.ExecuteNonQuery();
        }

        using (var command = new SqliteCommand(createCustomFieldsTable, connection))
        {
            command.ExecuteNonQuery();
        }

        // Insert default roles
        InsertDefaultRoles(connection);
    }

    private void CheckAndMigrateSchema(SqliteConnection connection)
    {
        // Check if old TeamMembers table exists with Role column instead of RoleId
        var checkTeamMembersTable = new SqliteCommand(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='TeamMembers'",
            connection);

        var teamMembersResult = checkTeamMembersTable.ExecuteScalar();
        var teamMembersTableExists = teamMembersResult != null && teamMembersResult != DBNull.Value && (long)teamMembersResult > 0;

        if (teamMembersTableExists)
        {
            // Check if old Role column exists
            var checkOldRoleColumn = new SqliteCommand(
                "PRAGMA table_info(TeamMembers)",
                connection);

            using var reader = checkOldRoleColumn.ExecuteReader();
            bool hasOldRoleColumn = false;
            bool hasRoleIdColumn = false;

            while (reader.Read())
            {
                var columnName = reader.GetString(1);
                if (columnName == "Role") hasOldRoleColumn = true;
                if (columnName == "RoleId") hasRoleIdColumn = true;
            }

            // If we have old Role column but no RoleId column, migrate the data
            if (hasOldRoleColumn && !hasRoleIdColumn)
            {
                MigrateTeamMembersSchema(connection);
            }
        }

        // Check if old Orders table exists with old schema
        var checkOrdersTable = new SqliteCommand(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Orders'",
            connection);

        var ordersResult = checkOrdersTable.ExecuteScalar();
        var ordersTableExists = ordersResult != null && ordersResult != DBNull.Value && (long)ordersResult > 0;

        if (ordersTableExists)
        {
            // Check if old Orders table has the new columns
            var checkOrdersColumns = new SqliteCommand(
                "PRAGMA table_info(Orders)",
                connection);

            using var ordersReader = checkOrdersColumns.ExecuteReader();
            bool hasProgress = false;
            bool hasIsUrgent = false;
            bool hasIsBilled = false;
            bool hasCustomerName = false;
            bool hasCustomerEmail = false;

            while (ordersReader.Read())
            {
                var columnName = ordersReader.GetString(1);
                if (columnName == "Progress") hasProgress = true;
                if (columnName == "IsUrgent") hasIsUrgent = true;
                if (columnName == "IsBilled") hasIsBilled = true;
                if (columnName == "CustomerName") hasCustomerName = true;
                if (columnName == "CustomerEmail") hasCustomerEmail = true;
            }

            // If we're missing any of the new columns, migrate the Orders table
            if (!hasProgress || !hasIsUrgent || !hasIsBilled || !hasCustomerName || !hasCustomerEmail)
            {
                MigrateOrdersSchema(connection);
            }
        }

        // Check if OrderProducts table exists
        var checkOrderProductsTable = new SqliteCommand(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='OrderProducts'",
            connection);

        var orderProductsResult = checkOrderProductsTable.ExecuteScalar();
        var orderProductsTableExists = orderProductsResult != null && orderProductsResult != DBNull.Value && (long)orderProductsResult > 0;

        if (!orderProductsTableExists)
        {
            var createOrderProductsTable = @"
                CREATE TABLE OrderProducts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    ProductDetails TEXT,
                    FOREIGN KEY(OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
                );";

            using var command = new SqliteCommand(createOrderProductsTable, connection);
            command.ExecuteNonQuery();
        }

        // Check if CustomFields table exists
        var checkCustomFieldsTable = new SqliteCommand(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='CustomFields'",
            connection);

        var customFieldsResult = checkCustomFieldsTable.ExecuteScalar();
        var customFieldsTableExists = customFieldsResult != null && customFieldsResult != DBNull.Value && (long)customFieldsResult > 0;

        if (!customFieldsTableExists)
        {
            var createCustomFieldsTable = @"
                CREATE TABLE CustomFields (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderId INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    FieldType INTEGER NOT NULL,
                    StringValue TEXT,
                    DropdownOptions TEXT,
                    SelectedOption TEXT,
                    FOREIGN KEY(OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
                );";

            using var command = new SqliteCommand(createCustomFieldsTable, connection);
            command.ExecuteNonQuery();
        }
    }

    private void MigrateTeamMembersSchema(SqliteConnection connection)
    {
        // Create a backup of old data
        var backupCommand = new SqliteCommand(
            "CREATE TABLE TeamMembers_Backup AS SELECT * FROM TeamMembers",
            connection);
        backupCommand.ExecuteNonQuery();

        // Create new table structure
        var createNewTable = @"
            CREATE TABLE TeamMembers_New (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                RoleId INTEGER NOT NULL,
                IsActive INTEGER DEFAULT 1,
                FOREIGN KEY(RoleId) REFERENCES Roles(Id)
            )";

        var createNewTableCmd = new SqliteCommand(createNewTable, connection);
        createNewTableCmd.ExecuteNonQuery();

        // Copy data from old table to new table, converting Role to RoleId
        var migrateData = @"
            INSERT INTO TeamMembers_New (Id, Name, Email, RoleId, IsActive)
            SELECT 
                Id, 
                Name, 
                Email, 
                CASE 
                    WHEN Role = 'Manager' THEN 1
                    WHEN Role = 'Admin' THEN 3
                    ELSE 2  -- Default to Member
                END as RoleId,
                IsActive
            FROM TeamMembers_Backup";

        var migrateCmd = new SqliteCommand(migrateData, connection);
        migrateCmd.ExecuteNonQuery();

        // Drop old table and rename new table
        var dropOldTable = new SqliteCommand("DROP TABLE TeamMembers", connection);
        dropOldTable.ExecuteNonQuery();

        var renameTable = new SqliteCommand("ALTER TABLE TeamMembers_New RENAME TO TeamMembers", connection);
        renameTable.ExecuteNonQuery();

        var dropBackup = new SqliteCommand("DROP TABLE TeamMembers_Backup", connection);
        dropBackup.ExecuteNonQuery();
    }

    private void MigrateOrdersSchema(SqliteConnection connection)
    {
        // Create a backup of old data
        var backupCommand = new SqliteCommand(
            "CREATE TABLE Orders_Backup AS SELECT * FROM Orders",
            connection);
        backupCommand.ExecuteNonQuery();

        // Create new table structure with ALL required columns
        var createNewTable = @"
            CREATE TABLE Orders_New (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                Amount REAL NOT NULL,
                CreatedDate TEXT NOT NULL,
                DueDate TEXT NOT NULL,
                Status INTEGER NOT NULL DEFAULT 0,
                Progress INTEGER NOT NULL DEFAULT 0,
                IsUrgent INTEGER DEFAULT 0,
                IsBilled INTEGER DEFAULT 0,
                AssignedToId INTEGER,
                CustomerName TEXT NOT NULL DEFAULT 'Customer',
                CustomerEmail TEXT NOT NULL DEFAULT 'customer@example.com',
                FOREIGN KEY(AssignedToId) REFERENCES TeamMembers(Id)
            )";

        var createNewTableCmd = new SqliteCommand(createNewTable, connection);
        createNewTableCmd.ExecuteNonQuery();

        // Copy data from old table to new table with default values for new columns
        var migrateData = @"
            INSERT INTO Orders_New (Id, Title, Description, Amount, CreatedDate, DueDate, Status, Progress, IsUrgent, IsBilled, AssignedToId, CustomerName, CustomerEmail)
            SELECT 
                Id, 
                Title, 
                COALESCE(Description, '') as Description, 
                COALESCE(Amount, 0) as Amount, 
                COALESCE(CreatedDate, datetime('now')) as CreatedDate, 
                COALESCE(DueDate, datetime('now', '+7 days')) as DueDate, 
                COALESCE(Status, 0) as Status,
                0 as Progress, -- Default to NewOrder
                0 as IsUrgent, -- Default to false
                0 as IsBilled, -- Default to false
                AssignedToId,
                'Customer' as CustomerName,
                'customer@example.com' as CustomerEmail
            FROM Orders_Backup";

        var migrateCmd = new SqliteCommand(migrateData, connection);
        migrateCmd.ExecuteNonQuery();

        // Drop old table and rename new table
        var dropOldTable = new SqliteCommand("DROP TABLE Orders", connection);
        dropOldTable.ExecuteNonQuery();

        var renameTable = new SqliteCommand("ALTER TABLE Orders_New RENAME TO Orders", connection);
        renameTable.ExecuteNonQuery();

        var dropBackup = new SqliteCommand("DROP TABLE Orders_Backup", connection);
        dropBackup.ExecuteNonQuery();
    }

    private void InsertDefaultRoles(SqliteConnection connection)
    {
        var defaultRoles = new[]
        {
            ("Manager", "Team manager with full access"),
            ("Member", "Regular team member"),
            ("Admin", "System administrator")
        };

        foreach (var (name, description) in defaultRoles)
        {
            var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Roles WHERE Name = @Name", connection);
            checkCommand.Parameters.AddWithValue("@Name", name);
            var result = checkCommand.ExecuteScalar();
            var exists = result != null && result != DBNull.Value && (long)result > 0;

            if (!exists)
            {
                var insertCommand = new SqliteCommand("INSERT INTO Roles (Name, Description) VALUES (@Name, @Description)", connection);
                insertCommand.Parameters.AddWithValue("@Name", name);
                insertCommand.Parameters.AddWithValue("@Description", description);
                insertCommand.ExecuteNonQuery();
            }
        }
    }

    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(_connectionString);
    }
}