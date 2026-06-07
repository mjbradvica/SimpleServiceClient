// <copyright file="BaseServiceClientTests.cs" company="Simplex Software LLC">
// Copyright (c) Simplex Software LLC. All rights reserved.
// </copyright>

namespace SimpleServiceClient.Tests
{
    using Microsoft.Extensions.Logging;
    using Moq;
    using SimpleServiceClient.Tests.TestService;
    using System.Linq.Expressions;
    using System.Net;
    using System.Net.Http.Json;

    /// <summary>
    /// Tests for the <see cref="BaseServiceClient{TProfile}"/> class.
    /// </summary>
    [TestClass]
    public class BaseServiceClientTests
    {
        private readonly Mock<IServiceManager> _serviceManager;
        private readonly Mock<ILogger<BaseServiceClient>> _logger;
        private TestServiceClient _serviceClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseServiceClientTests"/> class.
        /// </summary>
        public BaseServiceClientTests()
        {
            _serviceManager = new Mock<IServiceManager>();
            _logger = new Mock<ILogger<BaseServiceClient>>();
            _serviceClient = new TestServiceClient(_serviceManager.Object, _logger.Object);
        }

        /// <summary>
        /// Default response is returned on exception.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task OnExceptionIsCaught()
        {
            _serviceManager.Setup(manager => manager.GetAsync(It.IsAny<Uri>(), CancellationToken.None))
                .ThrowsAsync(new ArgumentException());

            var result = await _serviceClient.NullableGet<TestResponse>();

            Assert.IsNull(result);
        }

        /// <summary>
        /// Exception thrown when flag is enabled.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task ThrowsOnCommand()
        {
            _serviceClient = new TestServiceClient(_serviceManager.Object, _logger.Object, true);

            _serviceManager.Setup(manager => manager.GetAsync(It.IsAny<Uri>(), CancellationToken.None))
                .ThrowsAsync(new ArgumentException());

            await Assert.ThrowsAsync<ArgumentException>(async () => await _serviceClient.NullableGet<TestResponse>());
        }

        /// <summary>
        /// Nullable GET is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task NullableGetIsCorrect()
        {
            await CombinedNullableTestCases(
                manager => manager.GetAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.NullableGet<TestResponse>());
        }

        /// <summary>
        /// Default new GET is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultNewGetIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.GetAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.NewDefaultGet<TestResponse>());
        }

        /// <summary>
        /// Default value GET is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultValueGetIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.GetAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.DefaultValueGet(new TestResponse()));
        }

        /// <summary>
        /// Nullable POST is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task NullablePostIsCorrect()
        {
            await CombinedNullableTestCases(
                manager => manager.PostAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NullablePost<TestResponse>());
        }

        /// <summary>
        /// Default new POST is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultNewPostIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PostAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NewDefaultPost<TestResponse>());
        }

        /// <summary>
        /// Default value POST is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultValuePostIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PostAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.DefaultValuePost(new TestResponse()));
        }

        /// <summary>
        /// Nullable PUT is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task NullablePutIsCorrect()
        {
            await CombinedNullableTestCases(
                manager => manager.PutAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NullablePut<TestResponse>());
        }

        /// <summary>
        /// Default new PUT is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultNewPutIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PutAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NewDefaultPut<TestResponse>());
        }

        /// <summary>
        /// Default value PUT is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultValuePutIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PutAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.DefaultValuePut(new TestResponse()));
        }

        /// <summary>
        /// Nullable PATCH is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task NullablePatchIsCorrect()
        {
            await CombinedNullableTestCases(
                manager => manager.PatchAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NullablePatch<TestResponse>());
        }

        /// <summary>
        /// New default PATCH is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultNewPatchIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PatchAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.NewDefaultPatch<TestResponse>());
        }

        /// <summary>
        /// Default value PATCH is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultValuePatchIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.PatchAsJsonAsync(It.IsAny<Uri>(), It.IsAny<TestContent>(), CancellationToken.None),
                () => _serviceClient.DefaultValuePatch(new TestResponse()));
        }

        /// <summary>
        /// Nullable DELETE is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task NullableDeleteIsCorrect()
        {
            await CombinedNullableTestCases(
                manager => manager.DeleteAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.NullableDelete<TestResponse>());
        }

        /// <summary>
        /// Default new DELETE is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultNewDeleteIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.DeleteAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.NewDefaultDelete<TestResponse>());
        }

        /// <summary>
        /// Default value DELETE is correct.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task DefaultValueDeleteIsCorrect()
        {
            await CombinedTestCases(
                manager => manager.DeleteAsync(It.IsAny<Uri>(), CancellationToken.None),
                () => _serviceClient.DefaultValueDelete(new TestResponse()));
        }

        private async Task CombinedNullableTestCases(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse?>> clientFunc)
        {
            await NullableFailureTest(setupFunc, clientFunc);

            await NullableSuccessTest(setupFunc, clientFunc);
        }

        private async Task CombinedTestCases(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse>> clientFunc)
        {
            await FailureTest(setupFunc, clientFunc);

            await SuccessTest(setupFunc, clientFunc);
        }

        private async Task NullableFailureTest(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse?>> clientFunc)
        {
            _serviceManager.Setup(setupFunc)
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

            var result = await clientFunc.Invoke();

            Assert.IsNull(result);
        }

        private async Task FailureTest(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse>> clientFunc)
        {
            _serviceManager.Setup(setupFunc)
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

            var result = await clientFunc.Invoke();

            Assert.AreEqual(string.Empty, result.Name);
        }

        private async Task NullableSuccessTest(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse?>> clientFunc)
        {
            var expected = new TestResponse
            {
                Name = "Hello!",
            };

            _serviceManager.Setup(setupFunc)
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = JsonContent.Create(expected),
                    StatusCode = HttpStatusCode.OK,
                });

            var result = await clientFunc.Invoke();

            Assert.AreEqual(expected.Name, result?.Name);
        }

        private async Task SuccessTest(Expression<Func<IServiceManager, Task<HttpResponseMessage>>> setupFunc, Func<Task<TestResponse>> clientFunc)
        {
            var expected = new TestResponse
            {
                Name = "Hello!",
            };

            _serviceManager.Setup(setupFunc)
                .ReturnsAsync(new HttpResponseMessage
                {
                    Content = JsonContent.Create(expected),
                    StatusCode = HttpStatusCode.OK,
                });

            var result = await clientFunc.Invoke();

            Assert.AreEqual(expected.Name, result.Name);
        }
    }
}