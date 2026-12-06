using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using NordicGrid.Api.Data;
using NordicGrid.Api.Dtos;
using NordicGrid.Api.Models;

namespace NordicGrid.Api.Endpoints;

public static class MeteringPointEndpoints
{
    public static IEndpointRouteBuilder MapMeteringPointEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/metering-points")
            .WithTags("MeteringPoints");

        group.MapGet("/", GetMeteringPointsAsync)
            .WithName("GetMeteringPoints");

        group.MapGet("/{id:int}", GetMeteringPointByIdAsync)
            .WithName("GetMeteringPointById");

        group.MapPost("/", CreateMeteringPointAsync)
            .WithName("CreateMeteringPoint");

        group.MapPut("/{id:int}", UpdateMeteringPointAsync)
            .WithName("UpdateMeteringPoint");

        group.MapDelete("/{id:int}", DeleteMeteringPointAsync)
            .WithName("DeleteMeteringPoint");

        return app;
    }

    private static async Task<IResult> GetMeteringPointsAsync(
        NordicGridDbContext db,
        string? commodity,
        string? gridArea,
        CancellationToken cancellationToken)
    {
        IQueryable<MeteringPoint> query = db.MeteringPoints.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(commodity))
        {
            if (!Enum.TryParse<CommodityType>(commodity.Trim(), ignoreCase: true, out var parsedCommodity)
                || !Enum.IsDefined(parsedCommodity))
            {
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["commodity"] = [$"Invalid commodity type '{commodity}'. Allowed values: Electricity, Gas, Water."]
                });
            }

            query = query.Where(m => m.CommodityType == parsedCommodity);
        }

        if (!string.IsNullOrWhiteSpace(gridArea))
        {
            var normalizedGridArea = gridArea.Trim().ToUpperInvariant();
            query = query.Where(m => m.GridArea == normalizedGridArea);
        }

        var items = await query
            .OrderBy(m => m.Id)
            .Select(m => m.ToDto())
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(items);
    }

    private static async Task<IResult> GetMeteringPointByIdAsync(
        int id,
        NordicGridDbContext db,
        CancellationToken cancellationToken)
    {
        var entity = await db.MeteringPoints
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        return entity is null
            ? NotFoundProblem(id)
            : TypedResults.Ok(entity.ToDto());
    }

    private static async Task<IResult> CreateMeteringPointAsync(
        CreateMeteringPointRequest request,
        NordicGridDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = ValidateMeteringPointInput(
            request,
            request.CommodityType,
            request.Unit);

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var normalizedGsrn = request.GsrnNumber.Trim();
        var duplicateExists = await db.MeteringPoints
            .AnyAsync(m => m.GsrnNumber == normalizedGsrn, cancellationToken);

        if (duplicateExists)
        {
            return DuplicateGsrnProblem(normalizedGsrn);
        }

        var entity = new MeteringPoint
        {
            GsrnNumber = normalizedGsrn,
            CustomerName = request.CustomerName.Trim(),
            Address = request.Address.Trim(),
            GridArea = request.GridArea.Trim().ToUpperInvariant(),
            CommodityType = request.CommodityType,
            Status = request.Status,
            MonthlyUsage = request.MonthlyUsage,
            Unit = request.Unit
        };

        db.MeteringPoints.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        var dto = entity.ToDto();
        return TypedResults.Created($"/api/metering-points/{entity.Id}", dto);
    }

    private static async Task<IResult> UpdateMeteringPointAsync(
        int id,
        UpdateMeteringPointRequest request,
        NordicGridDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = ValidateMeteringPointInput(
            request,
            request.CommodityType,
            request.Unit);

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var entity = await db.MeteringPoints
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFoundProblem(id);
        }

        var normalizedGsrn = request.GsrnNumber.Trim();
        var duplicateExists = await db.MeteringPoints
            .AnyAsync(m => m.GsrnNumber == normalizedGsrn && m.Id != id, cancellationToken);

        if (duplicateExists)
        {
            return DuplicateGsrnProblem(normalizedGsrn);
        }

        entity.GsrnNumber = normalizedGsrn;
        entity.CustomerName = request.CustomerName.Trim();
        entity.Address = request.Address.Trim();
        entity.GridArea = request.GridArea.Trim().ToUpperInvariant();
        entity.CommodityType = request.CommodityType;
        entity.Status = request.Status;
        entity.MonthlyUsage = request.MonthlyUsage;
        entity.Unit = request.Unit;

        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(entity.ToDto());
    }

    private static async Task<IResult> DeleteMeteringPointAsync(
        int id,
        NordicGridDbContext db,
        CancellationToken cancellationToken)
    {
        var entity = await db.MeteringPoints
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (entity is null)
        {
            return NotFoundProblem(id);
        }

        db.MeteringPoints.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }

    private static Dictionary<string, string[]> ValidateMeteringPointInput(
        object model,
        CommodityType commodityType,
        MeteringUnit unit)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);

        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var result in results)
        {
            var members = result.MemberNames.Any() ? result.MemberNames : ["Request"];
            var message = result.ErrorMessage ?? "Invalid value.";
            foreach (var member in members)
            {
                if (!errors.TryGetValue(member, out var list))
                {
                    list = [];
                    errors[member] = list;
                }
                list.Add(message);
            }
        }

        var expectedUnit = commodityType == CommodityType.Electricity ? MeteringUnit.kWh : MeteringUnit.m3;
        if (unit != expectedUnit)
        {
            if (!errors.TryGetValue(nameof(MeteringPoint.Unit), out var list))
            {
                list = [];
                errors[nameof(MeteringPoint.Unit)] = list;
            }
            list.Add($"Commodity '{commodityType}' must use unit '{expectedUnit}'.");
        }

        return errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray());
    }

    private static IResult NotFoundProblem(int id) =>
        TypedResults.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Metering point not found",
            detail: $"Metering point with ID {id} was not found.");

    private static IResult DuplicateGsrnProblem(string gsrnNumber) =>
        TypedResults.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Duplicate GSRN number",
            detail: $"A metering point with GSRN number '{gsrnNumber}' already exists.");
}
