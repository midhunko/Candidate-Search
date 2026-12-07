using Application.Candidates.Queries.SearchCandidates;
using FluentAssertions;

namespace CandidateSearch.UnitTests;

public sealed class EducationFilterParserTests
{
    [Fact]
    public void Parse_NormalizesCommaSeparatedAndDeduplicates()
    {
        var result = EducationFilterParser.Parse("BTech, MTech, MBA, b.tech,  ");

        result.Should().Equal("B.Tech", "M.Tech", "MBA");
    }

    [Fact]
    public void Parse_ReturnsEmptyList_WhenInputIsNullOrWhitespace()
    {
        EducationFilterParser.Parse(null).Should().BeEmpty();
        EducationFilterParser.Parse("   ").Should().BeEmpty();
    }
}
