namespace BRS_API.Data;

public class OrderGridRow
{
    public int Id { get; set; }
    public string? ConfirmationNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public string? ProgramName { get; set; }
    public string? ProgramNumber { get; set; }
    public string? PurchaseOrder { get; set; }
    public string? SalesOrderNumber { get; set; }
    public string? Status { get; set; }
    public int? UnitsOrdered { get; set; }
}
