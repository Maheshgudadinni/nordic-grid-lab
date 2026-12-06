namespace NordicGrid.Api.Models;

public enum CommodityType
{
    Electricity,
    Gas,
    Water
}

public enum MeteringStatus
{
    Active,
    Disconnected,
    Pending
}

public enum MeteringUnit
{
    kWh,
    m3
}

public class MeteringPoint
{
    public int Id { get; set; }
    public string GsrnNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string GridArea { get; set; } = string.Empty;
    public CommodityType CommodityType { get; set; }
    public MeteringStatus Status { get; set; }
    public decimal MonthlyUsage { get; set; }
    public MeteringUnit Unit { get; set; }
}
