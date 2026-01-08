using GMovie.GraphQL.Data.Entities;
using GMovie.GraphQL.Data.Repositories;
using HotChocolate.Types;

namespace GMovie.GraphQL.Types;

/// <summary>
/// GraphQL type definition for Person entity
/// Represents actors and crew members
/// </summary>
public class PersonType : ObjectType<Person>
{
    protected override void Configure(IObjectTypeDescriptor<Person> descriptor)
    {
        descriptor
            .Description("Represents a person (actor or crew member)");

        descriptor
            .Field(p => p.Id)
            .Description("The unique database identifier");

        descriptor
            .Field(p => p.TmdbId)
            .Description("The Movie Database (TMDB) person identifier");

        descriptor
            .Field(p => p.Name)
            .Description("Person's name");

        descriptor
            .Field(p => p.Gender)
            .Description("Gender (0=Unknown, 1=Female, 2=Male)");

        descriptor
            .Field(p => p.ProfilePath)
            .Description("TMDB profile photo path");

        // Custom fields with resolvers
        descriptor
            .Field("moviesActedIn")
            .Description("Movies this person acted in")
            .ResolveWith<PersonResolvers>(r => r.GetMoviesActedInAsync(default!, default!));

        descriptor
            .Field("moviesWorkedOn")
            .Description("Movies this person worked on as crew")
            .ResolveWith<PersonResolvers>(r => r.GetMoviesWorkedOnAsync(default!, default!));
    }

    /// <summary>
    /// Resolver methods for Person custom fields
    /// </summary>
    private class PersonResolvers
    {
        public async Task<IEnumerable<Movie>> GetMoviesActedInAsync(
            [Parent] Person person,
            [Service] IPersonRepository repository)
        {
            return await repository.GetMoviesByCastPersonAsync(person.Id);
        }

        public async Task<IEnumerable<Movie>> GetMoviesWorkedOnAsync(
            [Parent] Person person,
            [Service] IPersonRepository repository)
        {
            return await repository.GetMoviesByCrewPersonAsync(person.Id);
        }
    }
}

