using GMovie.GraphQL.Data.Entities;
using HotChocolate.Types;

namespace GMovie.GraphQL.Types;

/// <summary>
/// GraphQL type definition for CastMember entity
/// Represents an actor's role in a movie
/// </summary>
public class CastMemberType : ObjectType<CastMember>
{
    protected override void Configure(IObjectTypeDescriptor<CastMember> descriptor)
    {
        descriptor
            .Description("Represents an actor's role in a movie");

        descriptor
            .Field(c => c.Id)
            .Description("The unique identifier for this cast record");

        descriptor
            .Field(c => c.MovieId)
            .Description("The movie this cast member appears in");

        descriptor
            .Field(c => c.PersonId)
            .Description("The actor/person ID");

        descriptor
            .Field(c => c.Character)
            .Description("The character name/role played");

        descriptor
            .Field(c => c.CastOrder)
            .Description("Billing order (0 = top billing)");

        descriptor
            .Field(c => c.Person)
            .Description("The actor's details");
    }
}

