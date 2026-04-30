using MyMCP.DTOs;
using Xunit;

namespace MyMCP.Tests;

public class UnitTest1
{
    [Fact]
    public void CopilotRequest_ShouldInitializeCollectionsAndStrings()
    {
        var request = new CopilotRequest();

        Assert.NotNull(request.RelatedFiles);
        Assert.Equal(string.Empty, request.CurrentCode);
        Assert.Equal(string.Empty, request.UserIntent);
        Assert.Equal(string.Empty, request.Language);
    }
}
