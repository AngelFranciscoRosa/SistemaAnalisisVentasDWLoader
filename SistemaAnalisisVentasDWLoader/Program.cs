using SistemaAnalisisVentasDWLoader.Services;

Console.WriteLine("=================================");
Console.WriteLine("DATA WAREHOUSE LOADER");
Console.WriteLine("=================================");

ETLService etl = new();

Console.WriteLine("Limpiando Data Warehouse...");

etl.ClearDataWarehouse();

Console.WriteLine("Data Warehouse limpio.\n");

//cargar dimcustomers

var result = etl.LoadCustomers();

Console.WriteLine($"Proceso     : {result.ProcessName}");
Console.WriteLine($"Origen      : {result.SourceRecords}");
Console.WriteLine($"Insertados  : {result.InsertedRecords}");
Console.WriteLine($"Estado      : {(result.Success ? "OK" : "ERROR")}");
Console.WriteLine(result.Message);
Console.WriteLine();

//cargar dimproducts

var productResult = etl.LoadProducts();

Console.WriteLine($"Proceso     : {productResult.ProcessName}");
Console.WriteLine($"Origen      : {productResult.SourceRecords}");
Console.WriteLine($"Insertados  : {productResult.InsertedRecords}");
Console.WriteLine($"Estado      : {(productResult.Success ? "OK" : "ERROR")}");
Console.WriteLine(productResult.Message);

//cargar dimdates

Console.WriteLine();

var dateResult = etl.LoadDates();

Console.WriteLine($"Proceso     : {dateResult.ProcessName}");
Console.WriteLine($"Origen      : {dateResult.SourceRecords}");
Console.WriteLine($"Insertados  : {dateResult.InsertedRecords}");
Console.WriteLine($"Estado      : {(dateResult.Success ? "OK" : "ERROR")}");
Console.WriteLine(dateResult.Message);

//cargar factsales

Console.WriteLine();

Console.WriteLine("Limpiando tabla FactSales...");

etl.ClearFactTables();

Console.WriteLine("FactSales limpiada correctamente.");

Console.WriteLine();

var factResult = etl.LoadFactSales();

Console.WriteLine($"Proceso     : {factResult.ProcessName}");
Console.WriteLine($"Origen      : {factResult.SourceRecords}");
Console.WriteLine($"Insertados  : {factResult.InsertedRecords}");
Console.WriteLine($"Estado      : {(factResult.Success ? "OK" : "ERROR")}");
Console.WriteLine(factResult.Message);

Console.ReadKey();