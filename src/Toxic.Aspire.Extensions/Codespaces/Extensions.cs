using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Azure.Provisioning.Resources;
using Microsoft.Extensions.DependencyInjection;

namespace Toxic.Aspire.Extensions;

/// <summary>
/// Extensions for the execution context.
/// </summary>
public static class CodespaceExtensions
{
    extension(IDistributedApplicationBuilder builder)
    {
        /// <summary>
        /// Adds services to support GitHub Codespace URL rewriting.
        /// </summary>
        public IDistributedApplicationBuilder WithCodespaces()
        {
            builder.Services
                .ConfigureOptions<CodespaceOptionsConfigurator>()
                .AddSingleton<CodespaceUrlService>();

            return builder;
        }
    }

    extension(DistributedApplicationExecutionContext context)
    {
        /// <summary>
        /// Returns true if the application is running in a GitHub Codespace.
        /// </summary>
        public bool IsRunningInCodespace => bool.TryParse(
            Environment.GetEnvironmentVariable(CodespaceOptions.IsCodespaceConfigName), out var val) && val;
    }

    extension<TResource>(IResourceBuilder<TResource> builder)
        where TResource : IResourceWithEndpoints, IResourceWithEnvironment
    {
        /// <summary>
        /// Refactors all URL:s of a resource to the Codespace host URL.
        /// Only runs if the app host is running in a Codespace.
        /// </summary>
        public IResourceBuilder<TResource> WithCodespaceUrls()
        {
            if (!builder.ApplicationBuilder.ExecutionContext.IsRunMode ||
                !builder.ApplicationBuilder.ExecutionContext.IsRunningInCodespace)
            {
                return builder;
            }

            builder.OnInitializeResource((resource, @event, cancellationToken) =>
            {
                var urlService = @event.Services.GetService<CodespaceUrlService>();

                if (urlService != null)
                {
                    builder.WithUrls(cb =>
                    {
                        // go through each registered endpoint URL and make it relative to the Codespace host
                        foreach (var url in cb.Urls)
                        {
                            var codespaceUrl = urlService.GetCodespaceUrl(url.Url);

                            if (codespaceUrl != null)
                            {
                                url.Url = codespaceUrl;
                            }
                        }

                        // remove duplicate URL:s
                        var distinctUrls = cb.Urls.DistinctBy(x => x.Url.ToLowerInvariant()).ToList();
                        cb.Urls.Clear();
                        cb.Urls.AddRange(distinctUrls);

                        // override Umbraco application URL:s if applicable
                        if (builder.IsUmbraco)
                        {
                            var uri = new Uri(cb.Urls.First().Url);
                            var url = $"{uri.Scheme}://{uri.Host}";
                            builder.WithUmbracoApplicationUrl(url);
                        }
                    });
                }

                return Task.CompletedTask;
            });

            return builder;
        }
    }
}
