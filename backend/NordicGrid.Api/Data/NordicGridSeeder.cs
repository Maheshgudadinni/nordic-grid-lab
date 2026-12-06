using Microsoft.EntityFrameworkCore;
using NordicGrid.Api.Models;

namespace NordicGrid.Api.Data;

public static class NordicGridSeeder
{
    public static IReadOnlyList<MeteringPoint> GetSeedMeteringPoints() =>
    [
        new()
        {
            GsrnNumber = "707057500010000001",
            CustomerName = "Fjordkraft Energi AS",
            Address = "Karl Johans gate 22, 0159 Oslo",
            GridArea = "NO1",
            CommodityType = CommodityType.Electricity,
            Status = MeteringStatus.Active,
            MonthlyUsage = 1420.50m,
            Unit = MeteringUnit.kWh
        },
        new()
        {
            GsrnNumber = "707057500010000002",
            CustomerName = "Nordlys Bakeri AS",
            Address = "Torggata 14, 0181 Oslo",
            GridArea = "NO1",
            CommodityType = CommodityType.Gas,
            Status = MeteringStatus.Active,
            MonthlyUsage = 315.80m,
            Unit = MeteringUnit.m3
        },
        new()
        {
            GsrnNumber = "735999100020000003",
            CustomerName = "Vattenfall Kundservice AB",
            Address = "Kungsgatan 44, 111 35 Stockholm",
            GridArea = "SE3",
            CommodityType = CommodityType.Electricity,
            Status = MeteringStatus.Active,
            MonthlyUsage = 2890.00m,
            Unit = MeteringUnit.kWh
        },
        new()
        {
            GsrnNumber = "735999100020000004",
            CustomerName = "Stockholm Vatten & Avfall",
            Address = "Vasagatan 18, 111 20 Stockholm",
            GridArea = "SE3",
            CommodityType = CommodityType.Water,
            Status = MeteringStatus.Pending,
            MonthlyUsage = 48.25m,
            Unit = MeteringUnit.m3
        },
        new()
        {
            GsrnNumber = "571313100030000005",
            CustomerName = "Aarhus Havn Logistik A/S",
            Address = "Mindet 2, 8000 Aarhus C",
            GridArea = "DK1",
            CommodityType = CommodityType.Electricity,
            Status = MeteringStatus.Active,
            MonthlyUsage = 4125.75m,
            Unit = MeteringUnit.kWh
        },
        new()
        {
            GsrnNumber = "571313100030000006",
            CustomerName = "Jysk Varme & Gas ApS",
            Address = "Søndergade 60, 8000 Aarhus C",
            GridArea = "DK1",
            CommodityType = CommodityType.Gas,
            Status = MeteringStatus.Disconnected,
            MonthlyUsage = 0.00m,
            Unit = MeteringUnit.m3
        },
        new()
        {
            GsrnNumber = "640999900040000007",
            CustomerName = "Helsingin Energia Oy",
            Address = "Mannerheimintie 10, 00100 Helsinki",
            GridArea = "FI",
            CommodityType = CommodityType.Electricity,
            Status = MeteringStatus.Active,
            MonthlyUsage = 1980.40m,
            Unit = MeteringUnit.kWh
        },
        new()
        {
            GsrnNumber = "640999900040000008",
            CustomerName = "Turku Vesilaitos Oy",
            Address = "Yliopistonkatu 27, 20100 Turku",
            GridArea = "FI",
            CommodityType = CommodityType.Water,
            Status = MeteringStatus.Active,
            MonthlyUsage = 62.10m,
            Unit = MeteringUnit.m3
        }
    ];

    public static async Task SeedAsync(NordicGridDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.MeteringPoints.AnyAsync(cancellationToken))
        {
            return;
        }

        await dbContext.MeteringPoints.AddRangeAsync(GetSeedMeteringPoints(), cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
