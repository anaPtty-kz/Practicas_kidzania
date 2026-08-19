using Kidzania.Day1.Application.Services;

namespace Kidzania.Day1.Api.Tests;

public class UnitTest1
{
    [Fact]
    public void CreateBooking_ReturnsCreated_WhenRequestIsValid()
    {
        var service = new WorkshopOperationsService();
        var attraction = service.GetAttractions().First();
        var request = new CreateBookingRequest(
            attraction.Id,
            "Ana",
            attraction.MinimumAge,
            DateTime.UtcNow.AddHours(3)
        );

        var result = service.CreateBooking(request);

        Assert.True(result.Success);
        Assert.NotNull(result.Booking);
        Assert.Equal(201, result.StatusCode);
    }

    [Fact]
    public void CreateBooking_ReturnsConflict_WhenCapacityIsReached()
    {
        var service = new WorkshopOperationsService();
        var attraction = service.GetAttractions().First();
        var slot = DateTime.UtcNow.AddHours(5);

        for (var i = 0; i < attraction.CapacityPerSlot; i++)
        {
            var fillResult = service.CreateBooking(new CreateBookingRequest(
                attraction.Id,
                $"Ninio-{i}",
                attraction.MinimumAge,
                slot
            ));

            Assert.True(fillResult.Success);
        }

        var overflowResult = service.CreateBooking(new CreateBookingRequest(
            attraction.Id,
            "Overflow",
            attraction.MinimumAge,
            slot
        ));

        Assert.False(overflowResult.Success);
        Assert.Equal(409, overflowResult.StatusCode);
    }
}