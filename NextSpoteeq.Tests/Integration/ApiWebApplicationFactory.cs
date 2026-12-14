using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NextSpoteeq.Server;

namespace NextSpoteeq.Tests.Integration;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    public Mock<ISender> SenderMock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ISender));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddScoped(_ => SenderMock.Object);
        });
    }
}
