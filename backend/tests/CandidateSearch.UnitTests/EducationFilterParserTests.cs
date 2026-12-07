using Application.Common.Normalization;
using FluentAssertions;

namespace CandidateSearch.UnitTests;

public sealed class EducationNormalizerTests
{
    [Fact]
    public void ParseList_NormalizesCommaSeparatedAndDeduplicates()
    {
        var result = EducationNormalizer.ParseList("BTech, MTech, MBA, b.tech,  ");

        result.Should().Equal("B.Tech", "M.Tech", "MBA");
    }

    [Fact]
    public void ParseList_ReturnsEmptyList_WhenInputIsNullOrWhitespace()
    {
        EducationNormalizer.ParseList(null).Should().BeEmpty();
        EducationNormalizer.ParseList("   ").Should().BeEmpty();
    }
}
