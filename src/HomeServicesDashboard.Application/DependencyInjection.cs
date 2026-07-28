using FluentValidation;
using HomeServicesDashboard.Application.Features.Categories.GetCategories;
using HomeServicesDashboard.Application.Features.Categories.ManageCategories;
using HomeServicesDashboard.Application.Features.Services.CreateService;
using HomeServicesDashboard.Application.Features.Services.DeleteService;
using HomeServicesDashboard.Application.Features.Services.GetServices;
using HomeServicesDashboard.Application.Features.Services.ToggleServiceActivity;
using HomeServicesDashboard.Application.Features.Services.UpdateService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HomeServicesDashboard.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateServiceValidator>();
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<GetServicesHandler>();
        services.AddScoped<CreateServiceHandler>();
        services.AddScoped<UpdateServiceHandler>();
        services.AddScoped<DeleteServiceHandler>();
        services.AddScoped<ToggleServiceActivityHandler>();
        services.AddScoped<GetCategoriesHandler>();
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<UpdateCategoryHandler>();
        services.AddScoped<DeleteCategoryHandler>();

        return services;
    }
}
