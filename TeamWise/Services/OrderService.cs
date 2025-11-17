using Microsoft.Data.Sqlite;
using TeamWise.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System;

namespace TeamWise.Services;

public class OrderService
{
    private readonly DatabaseService _databaseService;

    public OrderService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public List<Order> GetAllOrders()
    {
        var orders = new List<Order>();

        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(@"
            SELECT o.Id, o.Title, o.Description, o.Amount, o.CreatedDate, o.DueDate, 
                   o.Status, o.Progress, o.IsUrgent, o.IsBilled, o.AssignedToId, 
                   o.CustomerName, o.CustomerEmail, tm.Name as AssignedToName
            FROM Orders o
            LEFT JOIN TeamMembers tm ON o.AssignedToId = tm.Id
            ORDER BY o.CreatedDate DESC", connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var order = new Order
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Amount = reader.GetDecimal(3),
                CreatedDate = DateTime.Parse(reader.GetString(4)),
                DueDate = DateTime.Parse(reader.GetString(5)),
                Status = (OrderStatus)reader.GetInt32(6),
                Progress = (OrderProgress)reader.GetInt32(7),
                IsUrgent = reader.GetBoolean(8),
                IsBilled = reader.GetBoolean(9),
                AssignedToId = reader.IsDBNull(10) ? 0 : reader.GetInt32(10),
                CustomerName = reader.GetString(11),
                CustomerEmail = reader.GetString(12),
                AssignedToName = reader.IsDBNull(13) ? "Unassigned" : reader.GetString(13)
            };

            // Load products and custom fields for this order
            order.Products = new System.Collections.ObjectModel.ObservableCollection<OrderProduct>(GetOrderProducts(order.Id));
            order.CustomFields = new System.Collections.ObjectModel.ObservableCollection<CustomField>(GetOrderCustomFields(order.Id));

            orders.Add(order);
        }

        return orders;
    }

    public void AddOrder(Order order)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        // Insert the main order
        var command = new SqliteCommand(
            @"INSERT INTO Orders (Title, Description, Amount, CreatedDate, DueDate, Status, Progress, IsUrgent, IsBilled, AssignedToId, CustomerName, CustomerEmail) 
              VALUES (@Title, @Description, @Amount, @CreatedDate, @DueDate, @Status, @Progress, @IsUrgent, @IsBilled, @AssignedToId, @CustomerName, @CustomerEmail);
              SELECT last_insert_rowid();",
            connection);

        command.Parameters.AddWithValue("@Title", order.Title);
        command.Parameters.AddWithValue("@Description", order.Description ?? string.Empty);
        command.Parameters.AddWithValue("@Amount", order.Amount);
        command.Parameters.AddWithValue("@CreatedDate", order.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("@DueDate", order.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("@Status", (int)order.Status);
        command.Parameters.AddWithValue("@Progress", (int)order.Progress);
        command.Parameters.AddWithValue("@IsUrgent", order.IsUrgent);
        command.Parameters.AddWithValue("@IsBilled", order.IsBilled);
        command.Parameters.AddWithValue("@AssignedToId", order.AssignedToId > 0 ? (object)order.AssignedToId : DBNull.Value);
        command.Parameters.AddWithValue("@CustomerName", order.CustomerName);
        command.Parameters.AddWithValue("@CustomerEmail", order.CustomerEmail);

        var result = command.ExecuteScalar();
        if (result == null) throw new InvalidOperationException("Failed to insert order");
        var orderId = (long)result;

        // Insert products
        foreach (var product in order.Products)
        {
            AddOrderProduct((int)orderId, product);
        }

        // Insert custom fields
        foreach (var field in order.CustomFields)
        {
            AddCustomField((int)orderId, field);
        }
    }

    public void UpdateOrder(Order order)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        // Update the main order
        var command = new SqliteCommand(
            @"UPDATE Orders SET Title = @Title, Description = @Description, Amount = @Amount, 
                     DueDate = @DueDate, Status = @Status, Progress = @Progress, 
                     IsUrgent = @IsUrgent, IsBilled = @IsBilled, AssignedToId = @AssignedToId,
                     CustomerName = @CustomerName, CustomerEmail = @CustomerEmail
              WHERE Id = @Id",
            connection);

        command.Parameters.AddWithValue("@Id", order.Id);
        command.Parameters.AddWithValue("@Title", order.Title);
        command.Parameters.AddWithValue("@Description", order.Description ?? string.Empty);
        command.Parameters.AddWithValue("@Amount", order.Amount);
        command.Parameters.AddWithValue("@DueDate", order.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("@Status", (int)order.Status);
        command.Parameters.AddWithValue("@Progress", (int)order.Progress);
        command.Parameters.AddWithValue("@IsUrgent", order.IsUrgent);
        command.Parameters.AddWithValue("@IsBilled", order.IsBilled);
        command.Parameters.AddWithValue("@AssignedToId", order.AssignedToId > 0 ? (object)order.AssignedToId : DBNull.Value);
        command.Parameters.AddWithValue("@CustomerName", order.CustomerName);
        command.Parameters.AddWithValue("@CustomerEmail", order.CustomerEmail);

        command.ExecuteNonQuery();

        // Update products and custom fields (delete and reinsert for simplicity)
        DeleteOrderProducts(order.Id);
        DeleteCustomFields(order.Id);

        foreach (var product in order.Products)
        {
            AddOrderProduct(order.Id, product);
        }

        foreach (var field in order.CustomFields)
        {
            AddCustomField(order.Id, field);
        }
    }

    public void DeleteOrder(int id)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand("DELETE FROM Orders WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private List<OrderProduct> GetOrderProducts(int orderId)
    {
        var products = new List<OrderProduct>();

        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "SELECT ProductName, ProductDetails FROM OrderProducts WHERE OrderId = @OrderId",
            connection);
        command.Parameters.AddWithValue("@OrderId", orderId);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new OrderProduct
            {
                ProductName = reader.GetString(0),
                ProductDetails = reader.IsDBNull(1) ? string.Empty : reader.GetString(1)
            });
        }

        return products;
    }

    private List<CustomField> GetOrderCustomFields(int orderId)
    {
        var fields = new List<CustomField>();

        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "SELECT Name, FieldType, StringValue, DropdownOptions, SelectedOption FROM CustomFields WHERE OrderId = @OrderId",
            connection);
        command.Parameters.AddWithValue("@OrderId", orderId);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var field = new CustomField
            {
                Name = reader.GetString(0),
                FieldType = (CustomFieldType)reader.GetInt32(1),
                StringValue = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                SelectedOption = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
            };

            // Deserialize dropdown options from JSON
            if (!reader.IsDBNull(3))
            {
                var optionsJson = reader.GetString(3);
                field.DropdownOptions = JsonSerializer.Deserialize<List<string>>(optionsJson) ?? new List<string>();
            }

            fields.Add(field);
        }

        return fields;
    }

    private void AddOrderProduct(int orderId, OrderProduct product)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "INSERT INTO OrderProducts (OrderId, ProductName, ProductDetails) VALUES (@OrderId, @ProductName, @ProductDetails)",
            connection);

        command.Parameters.AddWithValue("@OrderId", orderId);
        command.Parameters.AddWithValue("@ProductName", product.ProductName);
        command.Parameters.AddWithValue("@ProductDetails", product.ProductDetails);

        command.ExecuteNonQuery();
    }

    private void AddCustomField(int orderId, CustomField field)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "INSERT INTO CustomFields (OrderId, Name, FieldType, StringValue, DropdownOptions, SelectedOption) VALUES (@OrderId, @Name, @FieldType, @StringValue, @DropdownOptions, @SelectedOption)",
            connection);

        command.Parameters.AddWithValue("@OrderId", orderId);
        command.Parameters.AddWithValue("@Name", field.Name);
        command.Parameters.AddWithValue("@FieldType", (int)field.FieldType);
        command.Parameters.AddWithValue("@StringValue", field.StringValue ?? string.Empty);
        command.Parameters.AddWithValue("@DropdownOptions", JsonSerializer.Serialize(field.DropdownOptions));
        command.Parameters.AddWithValue("@SelectedOption", field.SelectedOption ?? string.Empty);

        command.ExecuteNonQuery();
    }

    private void DeleteOrderProducts(int orderId)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand("DELETE FROM OrderProducts WHERE OrderId = @OrderId", connection);
        command.Parameters.AddWithValue("@OrderId", orderId);
        command.ExecuteNonQuery();
    }

    private void DeleteCustomFields(int orderId)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand("DELETE FROM CustomFields WHERE OrderId = @OrderId", connection);
        command.Parameters.AddWithValue("@OrderId", orderId);
        command.ExecuteNonQuery();
    }
}