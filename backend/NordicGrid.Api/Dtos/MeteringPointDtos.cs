using System.ComponentModel.DataAnnotations;
using NordicGrid.Api.Models;

namespace NordicGrid.Api.Dtos;

public record MeteringPointDto(
    int Id,
    string GsrnNumber,
    string CustomerName,
    string Address,
    string GridArea,
    CommodityType CommodityType,
    MeteringStatus Status,
    decimal MonthlyUsage,
    MeteringUnit Unit);

public record CreateMeteringPointRequest(
    [param: Required, StringLength(32, MinimumLength = 8), RegularExpression(@"^\d{8,32}$", ErrorMessage = "GSRN number must contain 8 to 32 digits.")]
    string GsrnNumber,
    [param: Required, StringLength(200, MinimumLength = 2)]
    string CustomerName,
    [param: Required, StringLength(300, MinimumLength = 4)]
    string Address,
    [param: Required, StringLength(16, MinimumLength = 2)]
    string GridArea,
    CommodityType CommodityType,
    MeteringStatus Status,
    [param: Range(0, 1_000_000_000)]
    decimal MonthlyUsage,
    MeteringUnit Unit);

public record UpdateMeteringPointRequest(
    [param: Required, StringLength(32, MinimumLength = 8), RegularExpression(@"^\d{8,32}$", ErrorMessage = "GSRN number must contain 8 to 32 digits.")]
    string GsrnNumber,
    [param: Required, StringLength(200, MinimumLength = 2)]
    string CustomerName,
    [param: Required, StringLength(300, MinimumLength = 4)]
    string Address,
    [param: Required, StringLength(16, MinimumLength = 2)]
    string GridArea,
    CommodityType CommodityType,
    MeteringStatus Status,
    [param: Range(0, 1_000_000_000)]
    decimal MonthlyUsage,
    MeteringUnit Unit);

public static class MeteringPointMappings
{
    public static MeteringPointDto ToDto(this MeteringPoint entity) =>
        new(
            entity.Id,
            entity.GsrnNumber,
            entity.CustomerName,
            entity.Address,
            entity.GridArea,
            entity.CommodityType,
            entity.Status,
            entity.MonthlyUsage,
            entity.Unit);
}
