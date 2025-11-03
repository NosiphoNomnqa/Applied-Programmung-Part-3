using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AAPRPOEPART2.Tests.Helpers
{
    public static class ControllerTestHelpers
    {
        public static HttpContext CreateMockHttpContext(int userId = 1, string username = "testuser")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var authServiceMock = new Mock<IAuthenticationService>();
            authServiceMock
                .Setup(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()))
                .Returns(Task.CompletedTask);

            authServiceMock
                .Setup(a => a.SignOutAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<AuthenticationProperties>()))
                .Returns(Task.CompletedTask);

            var serviceProvider = new Mock<IServiceProvider>();
            serviceProvider
                .Setup(s => s.GetService(typeof(IAuthenticationService)))
                .Returns(authServiceMock.Object);

            var httpContext = new DefaultHttpContext
            {
                User = claimsPrincipal,
                RequestServices = serviceProvider.Object
            };

            return httpContext;
        }

        public static T CreateControllerWithAuth<T>(FoundationDbContext context, int userId = 1, string username = "testuser") where T : Controller
        {
            var controller = (T)Activator.CreateInstance(typeof(T), context);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = CreateMockHttpContext(userId, username)
            };
            return controller;
        }
    }
}