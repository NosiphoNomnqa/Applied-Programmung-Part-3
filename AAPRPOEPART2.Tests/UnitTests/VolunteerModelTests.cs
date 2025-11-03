using System.ComponentModel.DataAnnotations;
using AAPRPOEPART2.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace AAPRPOEPART2.Tests.UnitTests.Models
{
    public class VolunteerModelTests
    {
        [Fact]
        public void Volunteer_ValidModel_PassesValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid, Construction, Medical Assistance",
                Availability = "Weekends and Evenings",
                HasTransportation = true,
                PreferredLocation = "Any disaster area within 50km radius",
                EmergencyContact = "John Doe - 123-456-7890",
                RegisteredAt = DateTime.UtcNow,
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }

        [Theory]
        [InlineData("")] // Empty
        [InlineData(null)] // Null
        [InlineData("   ")] // Whitespace
        public void Volunteer_MissingSkills_FailsValidation(string skills)
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = skills,
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Skills are required", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_SkillsExceeds500Characters_FailsValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = new string('A', 501), // 501 characters
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Skills cannot exceed 500 characters", validationResults[0].ErrorMessage);
        }

        [Theory]
        [InlineData("")] // Empty
        [InlineData(null)] // Null
        [InlineData("   ")] // Whitespace
        public void Volunteer_MissingAvailability_FailsValidation(string availability)
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = availability,
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Availability is required", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_AvailabilityExceeds50Characters_FailsValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = new string('A', 51), // 51 characters
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Availability cannot exceed 50 characters", validationResults[0].ErrorMessage);
        }

        [Theory]
        [InlineData("")] // Empty
        [InlineData(null)] // Null
        [InlineData("   ")] // Whitespace
        public void Volunteer_MissingPreferredLocation_FailsValidation(string preferredLocation)
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = preferredLocation,
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Preferred location is required", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_PreferredLocationExceeds100Characters_FailsValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = new string('A', 101), // 101 characters
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Preferred location cannot exceed 100 characters", validationResults[0].ErrorMessage);
        }

        [Theory]
        [InlineData("")] // Empty
        [InlineData(null)] // Null
        [InlineData("   ")] // Whitespace
        public void Volunteer_MissingEmergencyContact_FailsValidation(string emergencyContact)
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = emergencyContact,
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Emergency contact is required", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_EmergencyContactExceeds200Characters_FailsValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = new string('A', 201), // 201 characters
                Status = "Active"
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("Emergency contact cannot exceed 200 characters", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_HasTransportation_DefaultValueIsFalse()
        {
            // Arrange & Act
            var volunteer = new Volunteer();

            // Assert
            Assert.False(volunteer.HasTransportation);
        }

        [Fact]
        public void Volunteer_RegisteredAt_DefaultValueIsCurrentTime()
        {
            // Arrange & Act
            var volunteer = new Volunteer();
            var currentTime = DateTime.UtcNow;

            // Assert
            Assert.True((currentTime - volunteer.RegisteredAt).TotalSeconds < 5);
        }

        [Fact]
        public void Volunteer_Status_DefaultValueIsActive()
        {
            // Arrange & Act
            var volunteer = new Volunteer();

            // Assert
            Assert.Equal("Active", volunteer.Status);
        }

        [Fact]
        public void Volunteer_StatusExceeds50Characters_FailsValidation()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                UserId = 1,
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = new string('A', 51) // 51 characters
            };

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
            Assert.Contains("maximum length", validationResults[0].ErrorMessage);
        }

        [Fact]
        public void Volunteer_UserId_IsRequired()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                Skills = "First Aid",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Local",
                EmergencyContact = "123-456-7890",
                Status = "Active"
            };
            // UserId is not set

            var validationContext = new ValidationContext(volunteer);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(volunteer, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Single(validationResults);
        }

        [Fact]
        public void Volunteer_CanSetAndGetProperties()
        {
            // Arrange
            var volunteer = new Volunteer();
            var testDate = DateTime.UtcNow.AddDays(-1);

            // Act
            volunteer.VolunteerId = 1;
            volunteer.UserId = 2;
            volunteer.Skills = "Test Skills";
            volunteer.Availability = "Test Availability";
            volunteer.HasTransportation = true;
            volunteer.PreferredLocation = "Test Location";
            volunteer.EmergencyContact = "Test Contact";
            volunteer.RegisteredAt = testDate;
            volunteer.Status = "Inactive";

            // Assert
            Assert.Equal(1, volunteer.VolunteerId);
            Assert.Equal(2, volunteer.UserId);
            Assert.Equal("Test Skills", volunteer.Skills);
            Assert.Equal("Test Availability", volunteer.Availability);
            Assert.True(volunteer.HasTransportation);
            Assert.Equal("Test Location", volunteer.PreferredLocation);
            Assert.Equal("Test Contact", volunteer.EmergencyContact);
            Assert.Equal(testDate, volunteer.RegisteredAt);
            Assert.Equal("Inactive", volunteer.Status);
        }
    }
}