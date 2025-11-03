using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using AAPRPOEPART2.Controllers;
using AAPRPOEPART2.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Assert = Xunit.Assert;

namespace AAPRPOEPART2.Tests.UnitTests.Controllers
{
    public class DonationControllerTests
    {
        private readonly Mock<FoundationDbContext> _mockContext;
        private readonly DonationController _controller;

        public DonationControllerTests()
        {
            _mockContext = new Mock<FoundationDbContext>(new DbContextOptions<FoundationDbContext>());

            // Mock authenticated user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Name, "testuser")
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            };

            _controller = new DonationController(_mockContext.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = httpContext
                }
            };
        }

        [Fact]
        public async Task Index_ReturnsViewWithUserDonations()
        {
            // Arrange
            var donations = new List<Donation>
            {
                new Donation { DonationId = 1, UserId = 1, DonationType = "Food" },
                new Donation { DonationId = 2, UserId = 1, DonationType = "Clothing" }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Donation>>();
            mockSet.As<IQueryable<Donation>>().Setup(m => m.Provider).Returns(donations.Provider);
            mockSet.As<IQueryable<Donation>>().Setup(m => m.Expression).Returns(donations.Expression);
            mockSet.As<IQueryable<Donation>>().Setup(m => m.ElementType).Returns(donations.ElementType);
            mockSet.As<IQueryable<Donation>>().Setup(m => m.GetEnumerator()).Returns(donations.GetEnumerator());

            _mockContext.Setup(c => c.Donations).Returns(mockSet.Object);

            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<Donation>>(viewResult.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public void Create_GET_ReturnsView()
        {
            // Act
            var result = _controller.Create();

            // Assert
            Assert.IsType<ViewResult>(result);
        }
    }
}