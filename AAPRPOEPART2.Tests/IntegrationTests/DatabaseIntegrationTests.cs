using Microsoft.EntityFrameworkCore;
using AAPRPOEPART2.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace AAPRPOEPART2.Tests.IntegrationTests
{
    public class DatabaseIntegrationTests : IDisposable
    {
        private readonly FoundationDbContext _context;

        public DatabaseIntegrationTests()
        {
            var options = new DbContextOptionsBuilder<FoundationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new FoundationDbContext(options);
        }

        [Fact]
        public async Task CanAddAndRetrieveUser()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "John",
                LastName = "Doe",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Act
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Assert
            var savedUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == "testuser");
            Assert.NotNull(savedUser);
            Assert.Equal("test@example.com", savedUser.Email);
            Assert.Equal("John", savedUser.FirstName);
            Assert.Equal("1234567890", savedUser.PhoneNumber);
        }

        [Fact]
        public async Task CanAddAndRetrieveIncidentReport()
        {
            // Arrange
            var user = new User
            {
                Username = "reporter",
                Email = "reporter@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Alice",
                LastName = "Johnson",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var incident = new IncidentReport
            {
                UserId = user.UserId,
                Title = "Flood Emergency",
                Description = "Major flooding in downtown area affecting multiple homes",
                Location = "Downtown Area",
                IncidentDate = DateTime.UtcNow.AddHours(-2),
                DisasterType = "Flood",
                AffectedAreas = "Residential areas, Main Street",
                UrgencyLevel = "High",
                ReportedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            // Act
            _context.IncidentReports.Add(incident);
            await _context.SaveChangesAsync();

            // Assert
            var savedIncident = await _context.IncidentReports
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Title == "Flood Emergency");

            Assert.NotNull(savedIncident);
            Assert.NotNull(savedIncident.User);
            Assert.Equal("reporter", savedIncident.User.Username);
            Assert.Equal("High", savedIncident.UrgencyLevel);
        }

        [Fact]
        public async Task CanAddDonationWithUser()
        {
            // Arrange
            var user = new User
            {
                Username = "donor",
                Email = "donor@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Jane",
                LastName = "Smith",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var donation = new Donation
            {
                UserId = user.UserId,
                DonationType = "Food",
                ItemDescription = "Canned goods and dry food",
                Quantity = 50,
                Unit = "cans",
                TargetArea = "Flood victims",
                SpecialInstructions = "No special instructions",
                DonationDate = DateTime.UtcNow,
                Status = "Pending"
            };

            // Act
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            // Assert
            var savedDonation = await _context.Donations
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.DonationType == "Food");

            Assert.NotNull(savedDonation);
            Assert.NotNull(savedDonation.User);
            Assert.Equal("donor", savedDonation.User.Username);
            Assert.Equal(50, savedDonation.Quantity);
        }

        [Fact]
        public async Task CanAddVolunteerRegistration()
        {
            // Arrange
            var user = new User
            {
                Username = "volunteer1",
                Email = "volunteer@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Bob",
                LastName = "Wilson",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var volunteer = new Volunteer
            {
                UserId = user.UserId,
                Skills = "First Aid, Construction",
                Availability = "Weekends",
                HasTransportation = true,
                PreferredLocation = "Any affected area",
                EmergencyContact = "555-0123",
                RegisteredAt = DateTime.UtcNow,
                Status = "Active"
            };

            // Act
            _context.Volunteers.Add(volunteer);
            await _context.SaveChangesAsync();

            // Assert
            var savedVolunteer = await _context.Volunteers
                .Include(v => v.User)
                .FirstOrDefaultAsync(v => v.User.Username == "volunteer1");

            Assert.NotNull(savedVolunteer);
            Assert.True(savedVolunteer.HasTransportation);
            Assert.Equal("First Aid, Construction", savedVolunteer.Skills);
        }

        [Fact]
        public async Task DonationStatus_Workflow_UpdatesCorrectly()
        {
            // Arrange
            var user = new User
            {
                Username = "statususer",
                Email = "status@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Status",
                LastName = "Test",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var donation = new Donation
            {
                UserId = user.UserId,
                DonationType = "Medical",
                ItemDescription = "First aid kits",
                Quantity = 10,
                Unit = "kits",
                TargetArea = "Earthquake zone",
                SpecialInstructions = "Handle with care",
                DonationDate = DateTime.UtcNow,
                Status = "Pending"
            };

            // Act - Initial state
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            // Assert - Initial status
            var initialDonation = await _context.Donations.FindAsync(donation.DonationId);
            Assert.Equal("Pending", initialDonation.Status);

            // Act - Update status
            initialDonation.Status = "Received";
            await _context.SaveChangesAsync();

            // Assert - Updated status
            var updatedDonation = await _context.Donations.FindAsync(donation.DonationId);
            Assert.Equal("Received", updatedDonation.Status);
        }

        [Fact]
        public async Task IncidentReport_UrgencyLevels_ClassifiedCorrectly()
        {
            // Arrange
            var user = new User
            {
                Username = "urgencytest",
                Email = "urgency@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Urgency",
                LastName = "Test",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var urgentIncident = new IncidentReport
            {
                UserId = user.UserId,
                Title = "Critical Fire",
                Description = "Large wildfire approaching residential area",
                Location = "Forest Hills",
                IncidentDate = DateTime.UtcNow.AddHours(-1),
                DisasterType = "Fire",
                AffectedAreas = "Forest Hills Residential Area",
                UrgencyLevel = "Critical",
                ReportedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            // Act
            _context.IncidentReports.Add(urgentIncident);
            await _context.SaveChangesAsync();

            // Assert
            var criticalIncidents = await _context.IncidentReports
                .Where(i => i.UrgencyLevel == "Critical")
                .ToListAsync();

            Assert.Single(criticalIncidents);
            Assert.Equal("Critical Fire", criticalIncidents[0].Title);
        }

        [Fact]
        public async Task UserDonations_Relationship_Maintained()
        {
            // Arrange
            var user = new User
            {
                Username = "multidonor",
                Email = "multi@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Multi",
                LastName = "Donor",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var donations = new List<Donation>
            {
                new Donation {
                    UserId = user.UserId,
                    DonationType = "Food",
                    ItemDescription = "Rice",
                    Quantity = 100,
                    Unit = "kg",
                    TargetArea = "General Relief",
                    SpecialInstructions = "No special instructions",
                    DonationDate = DateTime.UtcNow,
                    Status = "Pending"
                },
                new Donation {
                    UserId = user.UserId,
                    DonationType = "Clothing",
                    ItemDescription = "Winter coats",
                    Quantity = 25,
                    Unit = "pieces",
                    TargetArea = "Winter Relief",
                    SpecialInstructions = "Seasonal clothing",
                    DonationDate = DateTime.UtcNow,
                    Status = "Pending"
                },
                new Donation {
                    UserId = user.UserId,
                    DonationType = "Medical",
                    ItemDescription = "Bandages",
                    Quantity = 50,
                    Unit = "packs",
                    TargetArea = "Emergency Relief",
                    SpecialInstructions = "First aid supplies",
                    DonationDate = DateTime.UtcNow,
                    Status = "Pending"
                }
            };

            // Act
            _context.Donations.AddRange(donations);
            await _context.SaveChangesAsync();

            // Assert
            var userWithDonations = await _context.Users
                .Include(u => u.Donations)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            Assert.NotNull(userWithDonations);
            Assert.Equal(3, userWithDonations.Donations.Count);
            Assert.Contains(userWithDonations.Donations, d => d.DonationType == "Food");
            Assert.Contains(userWithDonations.Donations, d => d.DonationType == "Clothing");
            Assert.Contains(userWithDonations.Donations, d => d.DonationType == "Medical");
        }

        [Fact]
        public async Task UserIncidentReports_Relationship_Maintained()
        {
            // Arrange
            var user = new User
            {
                Username = "incidentreporter",
                Email = "reporter@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Incident",
                LastName = "Reporter",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var incidents = new List<IncidentReport>
            {
                new IncidentReport
                {
                    UserId = user.UserId,
                    Title = "Flood Report",
                    Description = "River flooding in residential area",
                    Location = "Riverside",
                    IncidentDate = DateTime.UtcNow.AddHours(-3),
                    DisasterType = "Flood",
                    AffectedAreas = "Riverside Community",
                    UrgencyLevel = "High",
                    ReportedAt = DateTime.UtcNow,
                    Status = "Pending"
                },
                new IncidentReport
                {
                    UserId = user.UserId,
                    Title = "Power Outage",
                    Description = "Major power outage affecting downtown",
                    Location = "Downtown",
                    IncidentDate = DateTime.UtcNow.AddHours(-1),
                    DisasterType = "Infrastructure",
                    AffectedAreas = "Business District",
                    UrgencyLevel = "Medium",
                    ReportedAt = DateTime.UtcNow,
                    Status = "Pending"
                }
            };

            // Act
            _context.IncidentReports.AddRange(incidents);
            await _context.SaveChangesAsync();

            // Assert
            var userWithIncidents = await _context.Users
                .Include(u => u.IncidentReports)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            Assert.NotNull(userWithIncidents);
            Assert.Equal(2, userWithIncidents.IncidentReports.Count);
            Assert.Contains(userWithIncidents.IncidentReports, i => i.Title == "Flood Report");
            Assert.Contains(userWithIncidents.IncidentReports, i => i.Title == "Power Outage");
        }

        [Fact]
        public async Task VolunteerRegistration_UserRelationship_Maintained()
        {
            // Arrange
            var user = new User
            {
                Username = "activevolunteer",
                Email = "volunteer@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Active",
                LastName = "Volunteer",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var volunteer = new Volunteer
            {
                UserId = user.UserId,
                Skills = "Medical, Logistics",
                Availability = "Full-time",
                HasTransportation = true,
                PreferredLocation = "Anywhere needed",
                EmergencyContact = "555-9876",
                RegisteredAt = DateTime.UtcNow,
                Status = "Active"
            };

            // Act
            _context.Volunteers.Add(volunteer);
            await _context.SaveChangesAsync();

            // Assert
            var userWithVolunteer = await _context.Users
                .Include(u => u.VolunteerRegistrations)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            Assert.NotNull(userWithVolunteer);
            Assert.Single(userWithVolunteer.VolunteerRegistrations);
            Assert.Equal("Medical, Logistics", userWithVolunteer.VolunteerRegistrations.First().Skills);
        }

        [Fact]
        public async Task User_SoftDelete_IsActiveFlag_Works()
        {
            // Arrange
            var user = new User
            {
                Username = "softdelete",
                Email = "softdelete@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Soft",
                LastName = "Delete",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Act - Deactivate user
            user.IsActive = false;
            await _context.SaveChangesAsync();

            // Assert
            var inactiveUser = await _context.Users.FindAsync(user.UserId);
            Assert.NotNull(inactiveUser);
            Assert.False(inactiveUser.IsActive);
        }

        [Fact]
        public async Task Query_ActiveUsersOnly_ReturnsCorrectResults()
        {
            // Arrange
            var activeUser = new User
            {
                Username = "activeuser",
                Email = "active@example.com",
                PasswordHash = "hash1",
                FirstName = "Active",
                LastName = "User",
                PhoneNumber = "1111111111",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var inactiveUser = new User
            {
                Username = "inactiveuser",
                Email = "inactive@example.com",
                PasswordHash = "hash2",
                FirstName = "Inactive",
                LastName = "User",
                PhoneNumber = "2222222222",
                CreatedAt = DateTime.UtcNow,
                IsActive = false
            };

            _context.Users.AddRange(activeUser, inactiveUser);
            await _context.SaveChangesAsync();

            // Act
            var activeUsers = await _context.Users
                .Where(u => u.IsActive)
                .ToListAsync();

            // Assert
            Assert.Single(activeUsers);
            Assert.Equal("activeuser", activeUsers[0].Username);
        }

        [Fact]
        public async Task User_CanHaveMultipleIncidentReports()
        {
            // Arrange
            var user = new User
            {
                Username = "multireporter",
                Email = "multireporter@example.com",
                PasswordHash = "hashedpassword",
                FirstName = "Multi",
                LastName = "Reporter",
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var incidents = new List<IncidentReport>
            {
                new IncidentReport
                {
                    UserId = user.UserId,
                    Title = "First Incident",
                    Description = "First incident description",
                    Location = "Location 1",
                    IncidentDate = DateTime.UtcNow.AddHours(-5),
                    DisasterType = "Flood",
                    UrgencyLevel = "Low",
                    ReportedAt = DateTime.UtcNow,
                    Status = "Resolved"
                },
                new IncidentReport
                {
                    UserId = user.UserId,
                    Title = "Second Incident",
                    Description = "Second incident description",
                    Location = "Location 2",
                    IncidentDate = DateTime.UtcNow.AddHours(-2),
                    DisasterType = "Fire",
                    UrgencyLevel = "High",
                    ReportedAt = DateTime.UtcNow,
                    Status = "Pending"
                },
                new IncidentReport
                {
                    UserId = user.UserId,
                    Title = "Third Incident",
                    Description = "Third incident description",
                    Location = "Location 3",
                    IncidentDate = DateTime.UtcNow.AddHours(-1),
                    DisasterType = "Earthquake",
                    UrgencyLevel = "Critical",
                    ReportedAt = DateTime.UtcNow,
                    Status = "In Progress"
                }
            };

            // Act
            _context.IncidentReports.AddRange(incidents);
            await _context.SaveChangesAsync();

            // Assert
            var userWithIncidents = await _context.Users
                .Include(u => u.IncidentReports)
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            Assert.NotNull(userWithIncidents);
            Assert.Equal(3, userWithIncidents.IncidentReports.Count);

            var incidentTitles = userWithIncidents.IncidentReports.Select(i => i.Title).ToList();
            Assert.Contains("First Incident", incidentTitles);
            Assert.Contains("Second Incident", incidentTitles);
            Assert.Contains("Third Incident", incidentTitles);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}