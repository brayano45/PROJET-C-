using GestionImmobiliereGroup3.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Active les contrôleurs et enregistre les composants d'ImmoGest.
builder.Services.AddControllers();
builder.Services.AddImmoGest();

WebApplication app = builder.Build();

// Rend disponibles les routes des contrôleurs.
app.MapControllers();

app.Run();

// Rend la classe Program accessible aux tests d'intégration.
public partial class Program
{
}
