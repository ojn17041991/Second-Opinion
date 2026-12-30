using Contracts.Ai.Enums;
using System.ComponentModel.DataAnnotations;
using Request = Contracts.Ai.PromptRequest;

namespace Contracts.UnitTests.Ai.PromptRequest
{
    public class ValidateTests
    {
        private const string ValidPrompt = "This prompt is long enough.";
        private const string PromptLengthMessage = "Prompt must be at least 20 characters long.";
        private const string MaxPromptLengthMessage = "Prompt must be at most 500 characters long.";
        private const string ModelsMessage = "At least one AI model must be selected.";

        [Fact]
        public void Validate_ValidRequest_ReturnsNoErrors()
        {
            // Arrange
            var request = CreateRequest(ValidPrompt, AiModel.Claude);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Empty(results);
        }

        [Theory]
        [InlineData(20)]
        [InlineData(500)]
        public void Validate_PromptLengthAtBoundary_ReturnsNoErrors(int length)
        {
            // Arrange
            var request = CreateRequest(new string('a', length), AiModel.Gpt);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Empty(results);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(19)]
        public void Validate_PromptTooShort_ReturnsPromptLengthError(int length)
        {
            // Arrange
            var request = CreateRequest(new string('a', length), AiModel.Gemini);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Contains(results, r => r.ErrorMessage == PromptLengthMessage);
        }

        [Fact]
        public void Validate_PromptTooLong_ReturnsMaxPromptLengthError()
        {
            // Arrange
            var request = CreateRequest(new string('a', 501), AiModel.Claude);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Contains(results, r => r.ErrorMessage == MaxPromptLengthMessage);
        }

        [Fact]
        public void Validate_NoModelsSelected_ReturnsModelSelectionError()
        {
            // Arrange
            var request = CreateRequest(ValidPrompt);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Contains(results, r => r.ErrorMessage == ModelsMessage);
        }

        [Theory]
        [InlineData(AiModel.Claude)]
        [InlineData(AiModel.Gemini)]
        [InlineData(AiModel.Gpt)]
        public void Validate_SingleModelSelected_ReturnsNoErrors(AiModel model)
        {
            // Arrange
            var request = CreateRequest(ValidPrompt, model);

            // Act
            var results = Validate(request);

            // Assert
            Assert.Empty(results);
        }

        private static Request CreateRequest(string prompt, params AiModel[] models)
        {
            return new Request
            {
                Prompt = prompt,
                Models = new HashSet<AiModel>(models)
            };
        }

        private static List<ValidationResult> Validate(Request request)
        {
            var results = new List<ValidationResult>();
            _ = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
            return results;
        }
    }
}
