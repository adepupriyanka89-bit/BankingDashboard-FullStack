using BankingDashboard.API.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Microsoft.AspNetCore.Http.Features;

namespace BankingDashboard.Tests
{
    public class ExceptionMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_ContinuesRequest_WhenNoExceptionOccurs()
        {
            // Arrange: Simulate a successful HTTP request.
            var context = new DefaultHttpContext();
            var logger = new Mock<ILogger<ExceptionMiddleware>>();

            var nextCalled = false;

            RequestDelegate next = httpContext =>
            {
                nextCalled = true;
                httpContext.Response.StatusCode = 200;

                return Task.CompletedTask;
            };

            var middleware = new ExceptionMiddleware(
                next, logger.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.True(nextCalled);
            Assert.Equal(200, context.Response.StatusCode);
        }
        [Fact]
        public async Task InvokeAsync_Returns500_WhenExceptionOccurs()
        {
            // Arrange: Simulate an unexpected application failure.
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var logger = new Mock<ILogger<ExceptionMiddleware>>();

            RequestDelegate next = _ =>
                throw new InvalidOperationException("Database connection failed");

            var middleware = new ExceptionMiddleware(
                next, logger.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert: Verify a safe error response.
            Assert.Equal(500, context.Response.StatusCode);

            context.Response.Body.Position = 0;

            using var reader = new StreamReader(context.Response.Body);
            var responseBody = await reader.ReadToEndAsync();

            Assert.Contains("An unexpected error occurred.", responseBody);
            Assert.DoesNotContain("Database connection failed", responseBody);
        }
        [Fact]
        public async Task InvokeAsync_RethrowsException_WhenResponseHasStarted()
        {
            // Arrange: Simulate an already-started HTTP response.
            var context = new DefaultHttpContext();

            var responseFeature = new Mock<IHttpResponseFeature>();

            responseFeature
                .SetupGet(feature => feature.HasStarted)
                .Returns(true);

            context.Features.Set<IHttpResponseFeature>(
                responseFeature.Object);

            var logger = new Mock<ILogger<ExceptionMiddleware>>();

            RequestDelegate next = _ =>
                throw new InvalidOperationException("Response already started");

            var middleware = new ExceptionMiddleware(
                next, logger.Object);

            // Act and Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => middleware.InvokeAsync(context));

            Assert.Equal("Response already started", exception.Message);
        }
    }
}