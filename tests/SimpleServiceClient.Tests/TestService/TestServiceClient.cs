// <copyright file="TestServiceClient.cs" company="Simplex Software LLC">
// Copyright (c) Simplex Software LLC. All rights reserved.
// </copyright>

namespace SimpleServiceClient.Tests.TestService
{
    using Microsoft.Extensions.Logging;

    /// <inheritdoc cref="ITestServiceClient" />
    public class TestServiceClient : BaseServiceClient, ITestServiceClient
    {
        private static readonly Uri Uri = new Uri("https://www.test.com");

        /// <inheritdoc />
        public TestServiceClient(IServiceManager serviceManager, ILogger<BaseServiceClient> logger, bool throwExceptions = false)
            : base(serviceManager, logger, throwExceptions)
        {
        }

        /// <inheritdoc />
        public TestServiceClient(IServiceManager serviceManager, ILogger<BaseServiceClient> logger)
            : base(serviceManager, logger)
        {
        }

        /// <summary>
        /// Test GET nullable value method.
        /// </summary>
        /// <typeparam name="T">The type of the result.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T?> NullableGet<T>()
        {
            return await ExecuteNullableGet<T>(Uri, CancellationToken.None);
        }

        /// <summary>
        /// Test GET with a new default value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> NewDefaultGet<T>()
            where T : new()
        {
            return await ExecuteGet<T>(Uri, CancellationToken.None);
        }

        /// <summary>
        /// Test GET with a supplied default value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <param name="defaultValue">The default response if initial is null.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> DefaultValueGet<T>(T defaultValue)
        {
            return await ExecuteGet(Uri, defaultValue, CancellationToken.None);
        }

        /// <summary>
        /// Test POST with nullable value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T?> NullablePost<T>()
        {
            return await ExecuteNullablePost<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test POST with a new default value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> NewDefaultPost<T>()
            where T : new()
        {
            return await ExecutePost<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test POST with a supplied default value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <param name="defaultValue">The value to return if the result is null.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> DefaultValuePost<T>(T defaultValue)
        {
            return await ExecutePost(Uri, new TestContent(), defaultValue, CancellationToken.None);
        }

        /// <summary>
        /// Test PUT with a nullable result.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T?> NullablePut<T>()
        {
            return await ExecuteNullablePut<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test PUT with a default new value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        public async Task<T> NewDefaultPut<T>()
            where T : new()
        {
            return await ExecutePut<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test PUT with a default response.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <param name="defaultValue">The value to return if the result is null.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> DefaultValuePut<T>(T defaultValue)
        {
            return await ExecutePut(Uri, new TestContent(), defaultValue, CancellationToken.None);
        }

        /// <summary>
        /// Test PATCH with a nullable default.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T?> NullablePatch<T>()
        {
            return await ExecuteNullablePatch<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test PATCH with default new value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> NewDefaultPatch<T>()
            where T : new()
        {
            return await ExecutePatch<TestContent, T>(Uri, new TestContent(), CancellationToken.None);
        }

        /// <summary>
        /// Test PATCH with supplied default value.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <param name="defaultValue">The default value to return when the result is null.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> DefaultValuePatch<T>(T defaultValue)
        {
            return await ExecutePatch(Uri, new TestContent(), defaultValue, CancellationToken.None);
        }

        /// <summary>
        /// Test nullable DELETE.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T?> NullableDelete<T>()
        {
            return await ExecuteNullableDelete<T>(Uri, CancellationToken.None);
        }

        /// <summary>
        /// Test default new DELETE.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> NewDefaultDelete<T>()
            where T : new()
        {
            return await ExecuteDelete<T>(Uri, CancellationToken.None);
        }

        /// <summary>
        /// Test default value DELETE.
        /// </summary>
        /// <typeparam name="T">The type of the response.</typeparam>
        /// <param name="defaultValue">The default value to return when the result is null.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<T> DefaultValueDelete<T>(T defaultValue)
        {
            return await ExecuteDelete(Uri, defaultValue, CancellationToken.None);
        }
    }
}