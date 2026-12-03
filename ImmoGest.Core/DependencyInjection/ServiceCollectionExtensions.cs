using GestionImmobiliereGroup3.Repositories;
using GestionImmobiliereGroup3.Repositories.Implementations;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace GestionImmobiliereGroup3.DependencyInjection
{
    // Enregistre les repositories et les services utilisés par ImmoGest.
    public static class ServiceCollectionExtensions
    {
        // Ajoute les dépendances d'ImmoGest à l'application.
        public static IServiceCollection AddImmoGest(this IServiceCollection services)
        {
            services.AddSingleton<IBienRepository, BienRepositoryImpl>();
            services.AddSingleton<IProprietaireRepository, ProprietaireRepositoryImpl>();
            services.AddSingleton<ILocataireRepository, LocataireRepositoryImpl>();
            services.AddSingleton<IContratRepository, ContratRepositoryImpl>();
            services.AddSingleton<IPaiementRepository, PaiementRepositoryImpl>();

            services.AddScoped<IBienService, BienServiceImpl>();
            services.AddScoped<IProprietaireService, ProprietaireServiceImpl>();
            services.AddScoped<ILocataireService, LocataireServiceImpl>();
            services.AddScoped<IContratService, ContratServiceImpl>();
            services.AddScoped<IPaiementService, PaiementServiceImpl>();
            services.AddScoped<IStatistiqueService, StatistiqueServiceImpl>();

            return services;
        }
    }
}
