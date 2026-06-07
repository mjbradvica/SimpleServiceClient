// <copyright file="BaseTranslatedServiceClient.cs" company="Simplex Software LLC">
// Copyright (c) Simplex Software LLC. All rights reserved.
// </copyright>

namespace SimpleServiceClient
{
    using FactoryFoundation;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Base service client for translated responses.
    /// </summary>
    /// <typeparam name="TProfile">The type of the profile.</typeparam>
    public abstract class BaseTranslatedServiceClient<TProfile> : BaseServiceClient<TProfile>
        where TProfile : ServiceClientProfile
    {
        private readonly ITranslator _translator;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseTranslatedServiceClient{TProfile}"/> class.
        /// </summary>
        /// <param name="serviceManager">An instance of the <see cref="IServiceManager{T}"/> interface.</param>
        /// <param name="logger">An instance of the <see cref="ILogger{TCategoryName}"/> interface.</param>
        /// <param name="translator">An instance of the <see cref="ITranslator"/> interface.</param>
        /// <param name="throwExceptions">A flag that will indicate the client should throw exceptions caught.</param>
        protected BaseTranslatedServiceClient(IServiceManager<TProfile> serviceManager, ILogger<BaseServiceClient<TProfile>> logger, ITranslator translator, bool throwExceptions = false)
            : base(serviceManager, logger, throwExceptions)
        {
            _translator = translator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseTranslatedServiceClient{TProfile}"/> class.
        /// </summary>
        /// <param name="serviceManager">An instance of the <see cref="IServiceManager{T}"/> interface.</param>
        /// <param name="logger">An instance of the <see cref="ILogger{TCategoryName}"/> interface.</param>
        /// <param name="translator">An instance of the <see cref="ITranslator"/> interface.</param>
        protected BaseTranslatedServiceClient(IServiceManager<TProfile> serviceManager, ILogger<BaseServiceClient<TProfile>> logger, ITranslator translator)
            : base(serviceManager, logger)
        {
            _translator = translator;
        }

        /// <summary>
        /// Performs a GET request and returns a nullable translated response.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        protected async Task<TResponse?> ExecuteNullableTranslatedGet<TResult, TResponse>(Uri uri, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteNullableGet<TResult?>(uri, cancellationToken);

            return result == null
                ? default
                : _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs GET request and returns a translated response, or a translated default instance when null.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedGet<TResult, TResponse>(Uri uri, CancellationToken cancellationToken = default)
            where TResult : new()
        {
            var result = await ExecuteGet<TResult>(uri, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a GET request and returns a translated response, or a translated response from a given default.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="defaultResponse">The default response to use in case of a null result.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedGet<TResult, TResponse>(Uri uri, TResult defaultResponse, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteGet(uri, defaultResponse, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a POST request and returns a nullable translated response.
        /// </summary>
        /// <typeparam name="TContent">The type of the object POST to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse?> ExecuteNullableTranslatedPost<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteNullablePost<TContent, TResult>(uri, content, cancellationToken);

            return result == null
                ? default
                : _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a POST request and returns a translated response, or a default new value if the result is null.
        /// </summary>
        /// <typeparam name="TContent">The type of the object POST to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPost<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
            where TResult : new()
        {
            var result = await ExecutePost<TContent, TResult>(uri, content, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a POST request and returns a translated response, or the supplied default value if the result is null.
        /// </summary>
        /// <typeparam name="TContent">The type of the object POST to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="defaultResult">A default value to return if the result fails or is null.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPost<TContent, TResult, TResponse>(Uri uri, TContent content, TResult defaultResult, CancellationToken cancellationToken = default)
        {
            var result = await ExecutePost(uri, content, defaultResult, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PUT request and returns a nullable translated value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PUT to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse?> ExecuteNullableTranslatedPut<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteNullablePut<TContent, TResult>(uri, content, cancellationToken);

            return result == null
                ? default
                : _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PUT request and returns a translated value, or default new value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PUT to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPut<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
            where TResult : new()
        {
            var result = await ExecutePut<TContent, TResult>(uri, content, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PUT request and returns a translated value, or supplied default value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PUT to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="defaultResult">A default value to return if the result fails or is null.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPut<TContent, TResult, TResponse>(Uri uri, TContent content, TResult defaultResult, CancellationToken cancellationToken = default)
        {
            var result = await ExecutePut(uri, content, defaultResult, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PATCH request and returns a nullable translated value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PATCH to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse?> ExecuteNullableTranslatedPatch<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteNullablePatch<TContent, TResult>(uri, content, cancellationToken);

            return result == null
                ? default
                : _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PATCH request and returns a translated result, or default new value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PATCH to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPatch<TContent, TResult, TResponse>(Uri uri, TContent content, CancellationToken cancellationToken = default)
            where TResult : new()
        {
            var result = await ExecutePatch<TContent, TResult>(uri, content, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a PATCH request and returns a translated result, or a supplied default value.
        /// </summary>
        /// <typeparam name="TContent">The type of the object PATCH to the client.</typeparam>
        /// <typeparam name="TResult">The type of the result from the client.</typeparam>
        /// <typeparam name="TResponse">The type of the translated value.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="content">The value being sent to the client.</param>
        /// <param name="defaultResult">A default value to return if the result fails or is null.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedPatch<TContent, TResult, TResponse>(Uri uri, TContent content, TResult defaultResult, CancellationToken cancellationToken = default)
        {
            var result = await ExecutePatch(uri, content, defaultResult, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a DELETE request and returns a nullable translated response.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        protected async Task<TResponse?> ExecuteNullableTranslatedDelete<TResult, TResponse>(Uri uri, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteNullableDelete<TResult?>(uri, cancellationToken);

            return result == null
                ? default
                : _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs DELETE request and returns a translated response, or a translated default instance when null.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedDelete<TResult, TResponse>(Uri uri, CancellationToken cancellationToken = default)
            where TResult : new()
        {
            var result = await ExecuteDelete<TResult>(uri, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }

        /// <summary>
        /// Performs a DELETE request and returns a translated response, or a translated response from a given default.
        /// </summary>
        /// <typeparam name="TResult">The type of the client result.</typeparam>
        /// <typeparam name="TResponse">The type of the final translated response.</typeparam>
        /// <param name="uri">The <see cref="Uri"/> to execute the request against.</param>
        /// <param name="defaultResponse">The default response to use in case of a null result.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken"/>.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected async Task<TResponse> ExecuteTranslatedDelete<TResult, TResponse>(Uri uri, TResult defaultResponse, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteDelete(uri, defaultResponse, cancellationToken);

            return _translator.Translate<TResult, TResponse>(result);
        }
    }
}