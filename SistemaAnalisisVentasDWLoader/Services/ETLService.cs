using Microsoft.Data.SqlClient;
using SistemaAnalisisVentasDWLoader.Database;
using SistemaAnalisisVentasDWLoader.Models;

namespace SistemaAnalisisVentasDWLoader.Services;

public class ETLService
{

    public void ClearDataWarehouse()
    {
        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        string sql = @"
        DELETE FROM FactSales;
        DELETE FROM DimCustomer;
        DELETE FROM DimProduct;
        DELETE FROM DimDate;
    ";

        SqlCommand command = new(sql, connection);

        command.ExecuteNonQuery();
    }

    public LoadResult LoadCustomers()
    {
  
        LoadResult result = new();

        result.ProcessName = "DimCustomer";

        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        // Cantidad de registros origen

        SqlCommand countCommand = new(
            "SELECT COUNT(*) FROM Customers",
            connection);

        result.SourceRecords = (int)countCommand.ExecuteScalar();

        //vaciar dimension por si acaso

        SqlCommand clearCommand = new(
    "DELETE FROM DimCustomer",
    connection);

        clearCommand.ExecuteNonQuery();

        // Carga de la dimensión

        SqlCommand insertCommand = new(
        @"
    INSERT INTO DimCustomer
    (
        CustomerID,
        FirstName,
        LastName,
        Email,
        City,
        Country
    )
    SELECT
        CustomerID,
        FirstName,
        LastName,
        Email,
        City,
        Country
    FROM Customers;
    ",
        connection);

        result.InsertedRecords = insertCommand.ExecuteNonQuery();

        result.Success = true;

        result.Message = "Dimensión cargada correctamente.";

        return result;
    }

    public LoadResult LoadProducts()
    {
        LoadResult result = new();

        result.ProcessName = "DimProduct";

        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        // Cantidad de registros origen
        SqlCommand countCommand = new(
            "SELECT COUNT(*) FROM Products",
            connection);

        result.SourceRecords = (int)countCommand.ExecuteScalar();

        // Cargar la dimensión
        SqlCommand insertCommand = new(
        @"
    INSERT INTO DimProduct
    (
        ProductID,
        ProductName,
        Category,
        CurrentPrice
    )
    SELECT
        ProductID,
        ProductName,
        Category,
        Price
    FROM Products;
    ",
        connection);

        result.InsertedRecords = insertCommand.ExecuteNonQuery();

        result.Success = true;

        result.Message = "Dimensión cargada correctamente.";

        return result;
    }

    public LoadResult LoadDates()
    {
        LoadResult result = new();

        result.ProcessName = "DimDate";

        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        SqlCommand countCommand = new(
            "SELECT COUNT(DISTINCT OrderDate) FROM Orders",
            connection);

        result.SourceRecords = (int)countCommand.ExecuteScalar();

        SqlCommand insertCommand = new(
        @"
    INSERT INTO DimDate
    (
        DateKey,
        FullDate,
        Day,
        Month,
        MonthName,
        Quarter,
        Year
    )
    SELECT DISTINCT
        YEAR(OrderDate) * 10000 + MONTH(OrderDate) * 100 + DAY(OrderDate),
        OrderDate,
        DAY(OrderDate),
        MONTH(OrderDate),
        DATENAME(MONTH, OrderDate),
        DATEPART(QUARTER, OrderDate),
        YEAR(OrderDate)
    FROM Orders;",
        connection);

        result.InsertedRecords = insertCommand.ExecuteNonQuery();

        result.Success = true;
        result.Message = "Dimensión cargada correctamente.";

        return result;
    }

    //limpiar tabla de hechos

    public void ClearFactTables()
    {
        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        string sql = @"
        DELETE FROM FactSales;
    ";

        SqlCommand command = new(sql, connection);

        command.ExecuteNonQuery();
    }

    //load factsales

    public LoadResult LoadFactSales()
    {
        LoadResult result = new();

        result.ProcessName = "FactSales";

        using SqlConnection connection = SqlConnectionFactory.Create();

        connection.Open();

        SqlCommand countCommand = new(
            "SELECT COUNT(*) FROM OrderDetails",
            connection);

        result.SourceRecords = (int)countCommand.ExecuteScalar();

        SqlCommand insertCommand = new(
        @"
    INSERT INTO FactSales
    (
        CustomerKey,
        ProductKey,
        DateKey,
        Quantity,
        UnitPrice,
        TotalSale
    )

    SELECT

        dc.CustomerKey,

        dp.ProductKey,

        dd.DateKey,

        od.Quantity,

        p.Price,

        od.TotalPrice

    FROM Orders o

    INNER JOIN OrderDetails od
        ON o.OrderID = od.OrderID

    INNER JOIN Products p
        ON od.ProductID = p.ProductID

    INNER JOIN DimCustomer dc
        ON o.CustomerID = dc.CustomerID

    INNER JOIN DimProduct dp
        ON od.ProductID = dp.ProductID

    INNER JOIN DimDate dd
        ON dd.FullDate = o.OrderDate;
    ",
        connection);

        result.InsertedRecords = insertCommand.ExecuteNonQuery();

        result.Success = true;

        result.Message = "Tabla de hechos cargada correctamente.";

        return result;
    }

}