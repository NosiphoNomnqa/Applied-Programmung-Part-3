using System.ComponentModel.DataAnnotations;
using AAPRPOEPART2.Models;

namespace AAPRPOEPART2.Tests.UnitTests.Models
{
    public class ModelValidationTests
    {
        [Fact]
        public void DonationViewModel_ValidModel_PassesValidation()
        {
            // Arrange
            var model = new DonationViewModel
            {
                DonationType = "Food",
                ItemDescription = "Canned goods",
                Quantity = 10,
                Unit = "cans",
                TargetArea = "Flood victims"
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Xunit.Assert.True(isValid);
            Xunit.Assert.Empty(results);
        }

        [Fact]
        public void DonationViewModel_InvalidModel_FailsValidation()
        {
            // Arrange
            var model = new DonationViewModel
            {
                DonationType = "", // Required
                ItemDescription = "", // Required
                Quantity = 0, // Must be greater than 0
                Unit = "", // Required
                TargetArea = "" // Required
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Xunit.Assert.False(isValid);
            Xunit.Assert.NotEmpty(results);
        }

        [Fact]
        public void RegisterViewModel_ValidModel_PassesValidation()
        {
            // Arrange
            var model = new RegisterViewModel
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Password123",
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "1234567890"
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Xunit.Assert.True(isValid);
            Xunit.Assert.Empty(results);
        }
    }
}