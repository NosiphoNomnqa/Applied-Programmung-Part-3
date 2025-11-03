using Xunit;
using System.ComponentModel.DataAnnotations;
using AAPRPOEPART2.Models;
using System.Collections.Generic;
using Assert = Xunit.Assert;

namespace AAPRPOEPART2.Tests.UnitTests
{
    public class DonationModelTests
    {
        private Donation _validDonation;

        public DonationModelTests()
        {
            _validDonation = new Donation
            {
                UserId = 1,
                DonationType = "Food",
                ItemDescription = "Canned goods and non-perishable food items",
                Quantity = 50.5m,
                Unit = "kilograms",
                TargetArea = "Flood affected region",
                SpecialInstructions = "Urgent delivery needed"
            };
        }

        [Fact]
        public void Donation_WithValidData_ShouldPassValidation()
        {
            // Arrange
            var validationContext = new ValidationContext(_validDonation);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(_validDonation, validationContext, validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }

        [Fact]
        public void Donation_WithMissingDonationType_ShouldFailValidation()
        {
            // Arrange
            _validDonation.DonationType = null;
            var validationContext = new ValidationContext(_validDonation);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(_validDonation, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Equal("Donation type is required", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Donation_WithZeroQuantity_ShouldFailValidation()
        {
            // Arrange
            _validDonation.Quantity = 0;
            var validationContext = new ValidationContext(_validDonation);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(_validDonation, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("must be greater than 0", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Donation_DefaultValues_ShouldBeSetCorrectly()
        {
            // Arrange & Act
            var donation = new Donation();

            // Assert
            Assert.Equal("Pending", donation.Status);
        }
    }
}