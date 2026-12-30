using Configuration.Extensions;
using Microsoft.Extensions.Configuration;

namespace Configuration.UnitTests.Extensions.IConfigurationSectionExtensionsTests
{
    public class ValidateConfigurationPropertiesTests
    {
        [Fact]
        public void ValidateConfigurationProperties_WhenAllPropertiesHaveValidValues_DoesNotThrow()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:StringProp", "value" },
                    { "TestSection:IntProp", "42" }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<AllPropertiesOptionsValid>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.Null(exception);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidateConfigurationProperties_WhenStringPropertyIsBlank_ThrowsInvalidOperationException(string? value)
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:StringProp", value }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<StringPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            _ = Assert.IsType<InvalidOperationException>(exception);
            Assert.Contains("StringProp", exception.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidateConfigurationProperties_WhenNonNullableIntPropertyIsBlank_ThrowsInvalidOperationException(string? value)
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:IntProp", value }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<NonNullableIntPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            _ = Assert.IsType<InvalidOperationException>(exception);
            Assert.Contains("IntProp", exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenNullableIntPropertyIsNull_DoesNotThrow()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:NullableIntProp", null }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<NullableIntPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenMultiplePropertiesAreInvalid_ThrowsWithAllPropertyNames()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:StringProp1", null },
                    { "TestSection:StringProp2", "" },
                    { "TestSection:IntProp", null }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<MultiplePropertiesOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            _ = Assert.IsType<InvalidOperationException>(exception);
            Assert.Contains("StringProp1", exception.Message, StringComparison.Ordinal);
            Assert.Contains("StringProp2", exception.Message, StringComparison.Ordinal);
            Assert.Contains("IntProp", exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenPropertiesAreInvalid_ExceptionMessageContainsSectionKey()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:StringProp", null }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<StringPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            Assert.Contains("TestSection", exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenPropertyHasAnyAccessModifierAndIsInvalid_ThrowsInvalidOperationException()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection([])
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<AccessibilityPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            _ = Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenPropertiesHaveAnyAccessModifierAndAreInvalid_MessageListsEveryProperty()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection([])
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<AccessibilityPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            Assert.Contains("PublicProperty", exception.Message, StringComparison.Ordinal);
            Assert.Contains("InternalProperty", exception.Message, StringComparison.Ordinal);
            Assert.Contains("PrivateProperty", exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenNonNullableIntPropertyHasValidValue_DoesNotThrow()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:IntProp", "42" }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<NonNullableIntPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenNullableTypeHasValue_DoesNotThrow()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "TestSection:NullableIntProp", "42" }
                })
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<NullableIntPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenPropertyIsWriteOnly_DoesNotThrow()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection([])
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<WriteOnlyPropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void ValidateConfigurationProperties_WhenNonStringReferencePropertyIsMissing_ThrowsInvalidOperationException()
        {
            // Arrange
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection([])
                .Build();
            var section = configuration.GetSection("TestSection");

            Action action = section.ValidateConfigurationProperties<ReferencePropertyOptions>;

            // Act
            var exception = Record.Exception(action);

            // Assert
            Assert.NotNull(exception);
            _ = Assert.IsType<InvalidOperationException>(exception);
            Assert.Contains("UriProp", exception.Message, StringComparison.Ordinal);
        }
    }

    // Test Options Classes
    internal sealed class AllPropertiesOptionsValid
    {
        public string? StringProp { get; set; }
        public int IntProp { get; set; }
    }

    internal sealed class StringPropertyOptions
    {
        public string? StringProp { get; set; }
    }

    internal sealed class NonNullableIntPropertyOptions
    {
        public int IntProp { get; set; }
    }

    internal sealed class NullableIntPropertyOptions
    {
        public int? NullableIntProp { get; set; }
    }

    internal sealed class MultiplePropertiesOptions
    {
        public string? StringProp1 { get; set; }
        public string? StringProp2 { get; set; }
        public int IntProp { get; set; }
    }

    internal sealed class AccessibilityPropertyOptions
    {
        public string? PublicProperty { get; set; }
        internal string? InternalProperty { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Read via reflection by the validator, so it is intentionally unused in code.")]
        private string? PrivateProperty { get; set; }
    }

    internal sealed class WriteOnlyPropertyOptions
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Write-only instance property is required to exercise the validator's reflection path.")]
        public string? WriteOnlyProperty { set { } }
    }

    internal sealed class ReferencePropertyOptions
    {
        public Uri? UriProp { get; set; }
    }
}
