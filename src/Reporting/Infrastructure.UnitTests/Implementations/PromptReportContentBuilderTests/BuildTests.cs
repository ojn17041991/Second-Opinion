using Contracts.Ai;
using Contracts.Ai.Enums;
using Sut = Infrastructure.Implementations.PromptReportContentBuilder;

namespace Infrastructure.UnitTests.Implementations.PromptReportContentBuilderTests;

public class BuildTests
{
    private const string Prompt = "What is the weather like today in London?";

    [Fact]
    public void Build_Report_BodyContainsPrompt()
    {
        // Arrange
        var sut = new Sut();

        // Act
        var content = sut.Build(BuildReport());

        // Assert
        Assert.Contains(Prompt, content.PlainTextBody, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_Report_BodyContainsEachAgentModelAndResponse()
    {
        // Arrange
        var sut = new Sut();
        var report = new PromptReport(
            Prompt,
            new PromptResponse(
            [
                new AgentResponse(AiModel.Claude, true, "claude reply"),
                new AgentResponse(AiModel.Gpt, true, "gpt reply")
            ]),
            null);

        // Act
        var content = sut.Build(report);

        // Assert
        Assert.Contains($"{AiModel.Claude}:", content.PlainTextBody, StringComparison.Ordinal);
        Assert.Contains("claude reply", content.PlainTextBody, StringComparison.Ordinal);
        Assert.Contains($"{AiModel.Gpt}:", content.PlainTextBody, StringComparison.Ordinal);
        Assert.Contains("gpt reply", content.PlainTextBody, StringComparison.Ordinal);
    }

    private static PromptReport BuildReport() =>
        new(Prompt, new PromptResponse([new AgentResponse(AiModel.Claude, true, "claude reply")]), null);
}
