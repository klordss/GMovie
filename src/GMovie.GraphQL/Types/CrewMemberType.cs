using GMovie.GraphQL.Data.Entities;
using HotChocolate.Types;

namespace GMovie.GraphQL.Types;

/// <summary>
/// GraphQL type definition for CrewMember entity
/// Represents a crew member's role in a movie (director, writer, producer, etc.)
/// </summary>
public class CrewMemberType : ObjectType<CrewMember>
{
    protected override void Configure(IObjectTypeDescriptor<CrewMember> descriptor)
    {
        descriptor
            .Description("Represents a crew member's role in a movie");

        descriptor
            .Field(c => c.Id)
            .Description("The unique identifier for this crew record");

        descriptor
            .Field(c => c.MovieId)
            .Description("The movie this crew member worked on");

        descriptor
            .Field(c => c.PersonId)
            .Description("The crew member/person ID");

        descriptor
            .Field(c => c.Job)
            .Description("The job title (e.g., 'Director', 'Writer', 'Producer')");

        descriptor
            .Field(c => c.Department)
            .Description("The department (e.g., 'Directing', 'Writing', 'Production')");

        descriptor
            .Field(c => c.Person)
            .Description("The crew member's details");
    }
}

