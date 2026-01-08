using GMovie.GraphQL.Data.Repositories;
using GMovie.GraphQL.Queries;
using GMovie.GraphQL.Types;

var builder = WebApplication.CreateBuilder(args);

// Get connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("GMovieDb")
    ?? throw new InvalidOperationException("Connection string 'GMovieDb' not found.");

// Register repositories
builder.Services.AddScoped<IMovieRepository>(sp => new MovieRepository(connectionString));
builder.Services.AddScoped<IGenreRepository>(sp => new GenreRepository(connectionString));
builder.Services.AddScoped<IPersonRepository>(sp => new PersonRepository(connectionString));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddType<MovieType>()
    .AddType<GenreType>()
    .AddType<PersonType>()
    .AddType<CastMemberType>()
    .AddType<CrewMemberType>()
    .AddFiltering()
    .AddSorting()
    .AddProjections();

var app = builder.Build();

// Enable CORS
app.UseCors();

// Map GraphQL endpoint
app.MapGraphQL();

// Redirect root to GraphQL IDE
app.MapGet("/", () => Results.Redirect("/graphql"));

Console.WriteLine("🎬 GMovie GraphQL Server");
Console.WriteLine("GraphQL IDE: http://localhost:5000/graphql");
Console.WriteLine();

app.Run();
