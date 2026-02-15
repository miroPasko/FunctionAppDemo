using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Adapters;
using Repositories.Adapters.Interfaces;
using Repositories.Generators;
using Repositories.Generators.Interfaces;
using Repositories.Repositories;
using Repositories.Repositories.Interfaces;
using Repositories.Services;
using Repositories.Services.Interfaces;
using Repositories.SimpleFactories;
using Repositories.SimpleFactories.Interfaces;

namespace FunctionApp.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<ISoftwareAppDataService, SoftwareAppDataService>();
        }

        public static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<IDatabaseRepository, DatabaseRepository>()
                .AddSingleton<IFakerDataRepository, FakerDataRepository>();
        }

        public static IServiceCollection AddSimpleFactories(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<IFakeSoftwareAppFactory, FakeSoftwareAppFactory>();
        }

        public static IServiceCollection AddGenerators(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<IFakerGenerator, FakerGenerator>();
        }

        public static IServiceCollection AddAdapters(this IServiceCollection serviceCollection)
        {
            return serviceCollection
                .AddSingleton<ISoftwareAppsForHomeRepo, FakerRepoAdapter>();
                //.AddSingleton<ISoftwareAppsForHomeRepo, DatabaseRepoAdapter>();
        }
    }
}
