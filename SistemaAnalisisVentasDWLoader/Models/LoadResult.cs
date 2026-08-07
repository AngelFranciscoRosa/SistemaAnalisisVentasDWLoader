namespace SistemaAnalisisVentasDWLoader.Models;

public class LoadResult
{
    public string ProcessName { get; set; } = string.Empty;

    public int SourceRecords { get; set; }

    public int InsertedRecords { get; set; }

    public int SkippedRecords { get; set; }

    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;


}