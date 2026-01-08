using GMovie.GraphQL.Data.Entities;
using GMovie.GraphQL.Data.Repositories;
using HotChocolate.Types;

namespace GMovie.GraphQL.Types;

/// <summary>
/// GraphQL type definition for Movie entity
/// Defines how movies are exposed in the GraphQL schema
/// </summary>
public class MovieType : ObjectType<Movie>
{
    protected override void Configure(IObjectTypeDescriptor<Movie> descriptor)
    {
        descriptor
            .Description("Represents a movie from the TMDB dataset");

        // Primary fields - automatically mapped from Movie entity
        descriptor
            .Field(m => m.Id)
            .Description("The unique database identifier");

        descriptor
            .Field(m => m.TmdbId)
            .Description("The Movie Database (TMDB) identifier");

        descriptor
            .Field(m => m.Title)
            .Description("The movie title");

        descriptor
            .Field(m => m.OriginalTitle)
            .Description("The original title in the original language");

        descriptor
            .Field(m => m.Overview)
            .Description("Plot summary/synopsis");

        descriptor
            .Field(m => m.Tagline)
            .Description("Short promotional tagline");

        descriptor
            .Field(m => m.ReleaseDate)
            .Description("Release date");

        descriptor
            .Field(m => m.Runtime)
            .Description("Duration in minutes");

        descriptor
            .Field(m => m.Budget)
            .Description("Production budget in dollars");

        descriptor
            .Field(m => m.Revenue)
            .Description("Box office revenue in dollars");

        descriptor
            .Field(m => m.OriginalLanguage)
            .Description("ISO 639-1 language code (e.g., 'en', 'es')");

        descriptor
            .Field(m => m.Status)
            .Description("Release status (e.g., 'Released', 'Post Production')");

        descriptor
            .Field(m => m.Homepage)
            .Description("Official movie website URL");

        descriptor
            .Field(m => m.PosterPath)
            .Description("TMDB poster image path");

        descriptor
            .Field(m => m.BackdropPath)
            .Description("TMDB backdrop image path");

        descriptor
            .Field(m => m.Popularity)
            .Description("TMDB popularity score");

        descriptor
            .Field(m => m.VoteAverage)
            .Description("Average rating (0-10)");

        descriptor
            .Field(m => m.VoteCount)
            .Description("Number of votes");

        descriptor
            .Field(m => m.Adult)
            .Description("Is this an adult film?");

        descriptor
            .Field(m => m.Video)
            .Description("Is this a video/TV movie?");

        descriptor
            .Field(m => m.CreatedAt)
            .Description("When this record was imported");

        // Navigation properties - need custom resolvers
        descriptor
            .Field(m => m.Genres)
            .Description("Genres associated with this movie")
            .ResolveWith<MovieResolvers>(r => r.GetGenresAsync(default!, default!));

        descriptor
            .Field(m => m.Cast)
            .Description("Cast members (actors) in this movie")
            .Argument("take", a => a.Type<IntType>().Description("Maximum number of cast members to return"))
            .ResolveWith<MovieResolvers>(r => r.GetCastAsync(default!, default!, default!));

        descriptor
            .Field(m => m.Crew)
            .Description("Crew members (directors, writers, etc.) for this movie")
            .Argument("take", a => a.Type<IntType>().Description("Maximum number of crew members to return"))
            .ResolveWith<MovieResolvers>(r => r.GetCrewAsync(default!, default!, default!));
    }

    /// <summary>
    /// Resolver methods for Movie navigation properties
    /// </summary>
    private class MovieResolvers
    {
        public async Task<IEnumerable<Genre>> GetGenresAsync(
            [Parent] Movie movie,
            [Service] IMovieRepository repository)
        {
            return await repository.GetMovieGenresAsync(movie.Id);
        }

        public async Task<IEnumerable<CastMember>> GetCastAsync(
            [Parent] Movie movie,
            [Service] IMovieRepository repository,
            int? take)
        {
            var cast = await repository.GetMovieCastAsync(movie.Id);
            return take.HasValue ? cast.Take(take.Value) : cast;
        }

        public async Task<IEnumerable<CrewMember>> GetCrewAsync(
            [Parent] Movie movie,
            [Service] IMovieRepository repository,
            int? take)
        {
            var crew = await repository.GetMovieCrewAsync(movie.Id);
            return take.HasValue ? crew.Take(take.Value) : crew;
        }
    }
}

