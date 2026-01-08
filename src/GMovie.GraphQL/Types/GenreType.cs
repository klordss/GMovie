using GMovie.GraphQL.Data.Entities;
using HotChocolate.Types;

namespace GMovie.GraphQL.Types;

/// <summary>
/// GraphQL type definition for Genre entity
/// </summary>
public class GenreType : ObjectType<Genre>
{
    protected override void Configure(IObjectTypeDescriptor<Genre> descriptor)
    {
        descriptor
            .Description("Represents a movie genre (e.g., Action, Comedy, Drama)");

        descriptor
            .Field(g => g.Id)
            .Description("The unique database identifier");

        descriptor
            .Field(g => g.TmdbId)
            .Description("The Movie Database (TMDB) genre identifier");

        descriptor
            .Field(g => g.Name)
            .Description("Genre name");
    }
}

