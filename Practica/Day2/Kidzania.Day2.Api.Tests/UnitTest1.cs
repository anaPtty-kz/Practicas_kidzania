using Kidzania.Day2.Application.Services;
using Kidzania.Day2.Domain.Entities;

namespace Kidzania.Day2.Api.Tests;

public class UnitTest1
{
    [Fact]
    public void Create_ReturnsCreated_WhenPayloadIsValid()
    {
        var service = new IncidentService();

        var result = service.Create(new CreateIncidentRequest(
            Title: "Checkout timeout",
            Description: "Se detectan timeouts en checkout.",
            Severity: IncidentSeverity.High
        ));

        Assert.True(result.Success);
        Assert.NotNull(result.Incident);
        Assert.Equal(201, result.StatusCode);
    }

    [Fact]
    public void Resolve_ReturnsConflict_WhenIncidentAlreadyResolved()
    {
        var service = new IncidentService();
        var created = service.Create(new CreateIncidentRequest(
            Title: "Token expiro",
            Description: "Error de autenticacion intermitente",
            Severity: IncidentSeverity.Medium
        ));

        var firstResolve = service.Resolve(created.Incident!.Id);
        var secondResolve = service.Resolve(created.Incident!.Id);

        Assert.True(firstResolve.Success);
        Assert.False(secondResolve.Success);
        Assert.Equal(409, secondResolve.StatusCode);
    }
}