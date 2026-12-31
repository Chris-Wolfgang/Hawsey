using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.UI.Shared.Settings;

namespace Wolfgang.Hawsey.UI.Blazor.Tests.Unit.Hosting;

/// <summary>
/// What <see cref="HawseyHost.Configure"/> puts into a host's collections.
/// </summary>
public sealed class HawseyHostTests
{
    [Fact]
    public void Configure_when_called_maps_the_app_to_its_element_and_the_head_outlet_after_head()
    {
        var rootComponents = new RootComponentMappingCollection();

        HawseyHost.Configure(rootComponents, new ServiceCollection());

        Assert.Equal
        (
            new[] { (typeof(App), "#app"), (typeof(HeadOutlet), "head::after") },
            rootComponents.Select(m => (m.ComponentType, m.Selector)).ToArray()
        );
    }



    [Fact]
    public void Configure_when_called_registers_one_game_session_per_scope()
    {
        var services = new ServiceCollection();

        HawseyHost.Configure(new RootComponentMappingCollection(), services);

        var registration = Assert.Single(services, d => d.ServiceType == typeof(GameSession));
        Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
    }



    [Fact]
    public void The_game_page_can_get_its_house_rules_store()
    {
        var services = new ServiceCollection();

        // The store's only dependency. The WebAssembly host builder registers the real
        // one; bunit's stands in for it here.
        services.AddSingleton<IJSRuntime>(new BunitJSInterop().JSRuntime);
        HawseyHost.Configure(new RootComponentMappingCollection(), services);

        // Resolved the way the page gets it: from a scope, with scope validation on.
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();

        Assert.IsType<HouseRulesStore>(scope.ServiceProvider.GetRequiredService<HouseRulesStore>());
    }
}
