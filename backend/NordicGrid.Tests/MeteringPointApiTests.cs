using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using NordicGrid.Api.Dtos;
using NordicGrid.Api.Models;

namespace NordicGrid.Tests;

public sealed class MeteringPointApiTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task GetAll_SeedsEightRealisticNordicMeteringPointsOnStartup()
    {
        await using var factory = new NordicGridApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/metering-points");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<List<MeteringPointDto>>(JsonOptions);
        Assert.NotNull(items);
        Assert.Equal(8, items.Count);
        Assert.Contains(items, m => m.GridArea == "NO1" && m.CommodityType == CommodityType.Electricity && m.Unit == MeteringUnit.kWh);
        Assert.Contains(items, m => m.GridArea == "SE3" && m.CommodityType == CommodityType.Water && m.Unit == MeteringUnit.m3);
        Assert.Contains(items, m => m.GridArea == "DK1" && m.CommodityType == CommodityType.Gas && m.Status == MeteringStatus.Disconnected);
    }

    [Fact]
    public async Task GetAll_FiltersByCommodityAndGridArea()
    {
        await using var factory = new NordicGridApiFactory();
        using var client = factory.CreateClient();

        var electricity = await client.GetFromJsonAsync<List<MeteringPointDto>>(
            "/api/metering-points?commodity=Electricity", JsonOptions);
        Assert.NotNull(electricity);
        Assert.NotEmpty(electricity);
        Assert.All(electricity, item => Assert.Equal(CommodityType.Electricity, item.CommodityType));

        var no1Gas = await client.GetFromJsonAsync<List<MeteringPointDto>>(
            "/api/metering-points?commodity=Gas&gridArea=no1", JsonOptions);
        Assert.NotNull(no1Gas);
        Assert.Single(no1Gas);
        Assert.Equal("NO1", no1Gas[0].GridArea);
        Assert.Equal(CommodityType.Gas, no1Gas[0].CommodityType);
    }

    [Fact]
    public async Task GetAll_WithInvalidCommodity_ReturnsValidationProblem()
    {
        await using var factory = new NordicGridApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/metering-points?commodity=Nuclear");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions);
        Assert.NotNull(problem);
        Assert.True(problem.Errors.ContainsKey("commodity"));
    }

    [Fact]
    public async Task CrudLifecycle_CreateUpdateDelete_WorksEndToEnd()
    {
        await using var factory = new NordicGridApiFactory();
        using var client = factory.CreateClient();

        var createRequest = new CreateMeteringPointRequest(
            GsrnNumber: "707057500099999999",
            CustomerName: "Bergen Kraftverk AS",
            Address: "Bryggen 5, 5003 Bergen",
            GridArea: "no5",
            CommodityType: CommodityType.Electricity,
            Status: MeteringStatus.Active,
            MonthlyUsage: 1750.25m,
            Unit: MeteringUnit.kWh);

        var createResponse = await client.PostAsJsonAsync("/api/metering-points", createRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<MeteringPointDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal("NO5", created.GridArea);
        Assert.Equal(1750.25m, created.MonthlyUsage);

        var updateRequest = new UpdateMeteringPointRequest(
            GsrnNumber: created.GsrnNumber,
            CustomerName: "Bergen Kraftverk ASA",
            Address: created.Address,
            GridArea: "NO5",
            CommodityType: CommodityType.Electricity,
            Status: MeteringStatus.Pending,
            MonthlyUsage: 1825.00m,
            Unit: MeteringUnit.kWh);

        var updateResponse = await client.PutAsJsonAsync($"/api/metering-points/{created.Id}", updateRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await updateResponse.Content.ReadFromJsonAsync<MeteringPointDto>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal("Bergen Kraftverk ASA", updated.CustomerName);
        Assert.Equal(MeteringStatus.Pending, updated.Status);
        Assert.Equal(1825.00m, updated.MonthlyUsage);

        var deleteResponse = await client.DeleteAsync($"/api/metering-points/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await client.GetAsync($"/api/metering-points/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }

    [Fact]
    public async Task Create_WithMismatchedUnitOrDuplicateGsrn_ReturnsProblemDetails()
    {
        await using var factory = new NordicGridApiFactory();
        using var client = factory.CreateClient();

        var invalidUnitRequest = new CreateMeteringPointRequest(
            GsrnNumber: "707057500088888888",
            CustomerName: "Oslo Test Kunde",
            Address: "Storgata 1, 0155 Oslo",
            GridArea: "NO1",
            CommodityType: CommodityType.Electricity,
            Status: MeteringStatus.Active,
            MonthlyUsage: 500m,
            Unit: MeteringUnit.m3);

        var badResponse = await client.PostAsJsonAsync("/api/metering-points", invalidUnitRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.BadRequest, badResponse.StatusCode);
        var validationProblem = await badResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions);
        Assert.NotNull(validationProblem);
        Assert.True(validationProblem.Errors.ContainsKey("Unit"));

        var duplicateGsrnRequest = new CreateMeteringPointRequest(
            GsrnNumber: "707057500010000001",
            CustomerName: "Duplicate GSRN Kunde",
            Address: "Storgata 2, 0155 Oslo",
            GridArea: "NO1",
            CommodityType: CommodityType.Electricity,
            Status: MeteringStatus.Active,
            MonthlyUsage: 500m,
            Unit: MeteringUnit.kWh);

        var conflictResponse = await client.PostAsJsonAsync("/api/metering-points", duplicateGsrnRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.Conflict, conflictResponse.StatusCode);
        var conflictProblem = await conflictResponse.Content.ReadFromJsonAsync<ProblemDetails>(JsonOptions);
        Assert.NotNull(conflictProblem);
        Assert.Equal(409, conflictProblem.Status);
    }
}
