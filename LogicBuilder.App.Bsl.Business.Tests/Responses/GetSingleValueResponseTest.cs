using LogicBuilder.App.Bsl.Business.Responses;
using LogicBuilder.Domain;
using System.Text.Json;

namespace LogicBuilder.App.Bsl.Business.Tests.Responses
{
    public class GetSingleValueResponseTest
    {
        [Fact]
        public void CanSerializeAndDeserializeGetSingleValueResponse()
        {
            // Arrange
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new Utils.Json.ObjectConverter(typeof(TestModel).Assembly));

            var response = new GetSingleValueResponse
            {
                Success = true,
                ErrorMessages = ["Warning1"],
                Value = new TestModel { Id = 42, Name = "Test Entity" }
            };

            // Act
            string json = JsonSerializer.Serialize(response, options);
            var deserializedResponse = JsonSerializer.Deserialize<GetSingleValueResponse>(json, options);

            // Assert
            Assert.NotNull(deserializedResponse);
            Assert.True(deserializedResponse.Success);
            Assert.Single(deserializedResponse.ErrorMessages);
            Assert.NotNull(deserializedResponse.Value);
            var entity = Assert.IsType<TestModel>(deserializedResponse.Value);
            Assert.Equal(42, entity.Id);
            Assert.Equal("Test Entity", entity.Name);
        }

        [Fact]
        public void CanSerializeGetSingleValueResponseWithNullEntity()
        {
            // Arrange
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var response = new GetSingleValueResponse
            {
                Success = false,
                ErrorMessages = ["Entity not found"],
                Value = null
            };

            // Act
            string json = JsonSerializer.Serialize(response, options);
            var deserializedResponse = JsonSerializer.Deserialize<GetSingleValueResponse>(json, options);

            // Assert
            Assert.NotNull(deserializedResponse);
            Assert.False(deserializedResponse.Success);
            Assert.Single(deserializedResponse.ErrorMessages);
            Assert.Null(deserializedResponse.Value);
        }

        [Fact]
        public void CanSerializeGetSingleValueResponseWithIntegerValue()
        {
            // Arrange
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new Utils.Json.ObjectConverter());

            var response = new GetSingleValueResponse
            {
                Success = false,
                ErrorMessages = ["Entity not found"],
                Value = 7
            };

            // Act
            string json = JsonSerializer.Serialize(response, options);
            var deserializedResponse = JsonSerializer.Deserialize<GetSingleValueResponse>(json, options);

            // Assert
            Assert.NotNull(deserializedResponse);
            Assert.False(deserializedResponse.Success);
            Assert.Single(deserializedResponse.ErrorMessages);
            Assert.Equal(7, deserializedResponse.Value);
        }

        private class TestModel : BaseModel
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }
    }
}
