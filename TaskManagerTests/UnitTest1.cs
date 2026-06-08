using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.Controllers;
using TaskManager.DTOs;
using TaskManager.Services;

namespace TaskManagerTests
{
    [TestFixture]
    public class Tests
    {
        private Mock<IAuthService> _mockAuthService;
        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            _mockAuthService = new Mock<IAuthService>();
            _controller = new AuthController(_mockAuthService.Object);
        }

        [Test]
        public async Task RegisterWhenSuccessful()
        {
            var dto = new RegisterDto { Username = "testuser", Password = "test123" };
            _mockAuthService.Setup(service => service.RegisterAsync(dto)).ReturnsAsync(true);

            var result = await _controller.Register(dto);

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
        }


        [Test]
        public async Task LoginWithValidCredential()
        {
            var dto = new LoginDto { Username = "testuser", Password = "test123" };
            var expectedResponse = new AuthResponseDto { Username = "testuser", Token = "fake-jwt-token" };

            _mockAuthService.Setup(service => service.LoginAsync(dto)).ReturnsAsync(expectedResponse);

            var result = await _controller.Login(dto);

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(expectedResponse));
        }

    }
}