using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using AAPRPOEPART2.Controllers;
using AAPRPOEPART2.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Assert = Xunit.Assert;
using Microsoft.AspNetCore.Authentication;

namespace AAPRPOEPART2.Tests.UnitTests.Controllers
{
    public class AccountControllerTests
    {
        private readonly Mock<FoundationDbContext> _mockContext;
        private readonly AccountController _controller;

        public AccountControllerTests()
        {
            _mockContext = new Mock<FoundationDbContext>(new DbContextOptions<FoundationDbContext>());

            // Mock HttpContext for authentication
            var httpContext = new DefaultHttpContext();
            _controller = new AccountController(_mockContext.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = httpContext
                }
            };
        }

        [Fact]
        public void Login_GET_ReturnsView()
        {
            // Act
            var result = _controller.Login();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async Task Login_POST_InvalidModel_ReturnsViewWithModel()
        {
            // Arrange
            var model = new LoginViewModel { Username = "test", Password = "pass" };
            _controller.ModelState.AddModelError("Error", "Model error");

            // Act
            var result = await _controller.Login(model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(model, viewResult.Model);
        }

        [Fact]
        public void Register_GET_ReturnsView()
        {
            // Act
            var result = _controller.Register();

            // Assert
            Assert.IsType<ViewResult>(result);
        }
    }
}