using GestionImmobiliereGroup3.Repositories;
using GestionImmobiliereGroup3.Repositories.Implementations;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Services.Implementations;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Active les contrôleurs et enregistre les composants d'ImmoGest.
builder.Services.AddControllers();
builder.Services.AddSingleton<IBienRepository, BienRepositoryImpl>();
builder.Services.AddSingleton<IProprietaireRepository, ProprietaireRepositoryImpl>();
builder.Services.AddSingleton<ILocataireRepository, LocataireRepositoryImpl>();
builder.Services.AddSingleton<IContratRepository, ContratRepositoryImpl>();
builder.Services.AddSingleton<IPaiementRepository, PaiementRepositoryImpl>();

builder.Services.AddScoped<IBienService, BienServiceImpl>();
builder.Services.AddScoped<IProprietaireService, ProprietaireServiceImpl>();
builder.Services.AddScoped<ILocataireService, LocataireServiceImpl>();
builder.Services.AddScoped<IContratService, ContratServiceImpl>();
builder.Services.AddScoped<IPaiementService, PaiementServiceImpl>();
builder.Services.AddScoped<IStatistiqueService, StatistiqueServiceImpl>();

WebApplication app = builder.Build();

// Rend disponibles les routes des contrôleurs.
app.MapControllers();

app.Run();

// Rend la classe Program accessible aux tests d'intégration.
public partial class Program
{
}
