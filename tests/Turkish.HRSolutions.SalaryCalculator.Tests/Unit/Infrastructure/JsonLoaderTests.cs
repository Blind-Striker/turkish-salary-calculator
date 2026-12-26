using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure;

public sealed partial class JsonLoaderTests
{
    private sealed record TestObject(string Name, int Value);

    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(TestObject))]
    private sealed partial class TestJsonContext : JsonSerializerContext;

    [Test]
    public async Task Deserialize_Should_ReturnSuccess_When_JsonIsValid()
    {
        // Arrange
        const string json = """
                   {
                     "Name": "Test",
                     "Value": 123
                   }
                   """;

        // Act
        var result = JsonLoader.Deserialize(json, TestJsonContext.Default.TestObject, "Test Source");

        // Assert
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value).IsNotNull();
        await Assert.That(result.Value.Name).IsEqualTo("Test");
        await Assert.That(result.Value.Value).IsEqualTo(123);
    }

    [Test]
    [Arguments("{ Invalid Json }")]
    [Arguments("")]
    public async Task Deserialize_Should_ReturnFailure_When_JsonIsInvalid(string json)
    {
        // Act
        var result = JsonLoader.Deserialize(json, TestJsonContext.Default.TestObject, "Test Source");

        // Assert
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors).Count().IsEqualTo(1);
        await Assert.That(result.Errors[0].Code).IsEqualTo(ErrorCode.JsonDeserializationFailed);
        await Assert.That(result.Errors[0].Message).Contains("Failed to deserialize 'Test Source'");
    }
}
