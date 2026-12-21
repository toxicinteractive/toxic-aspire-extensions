using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.Extensions.DependencyInjection;

namespace Toxic.Aspire.Extensions;

public static class UmbracoExtensions
{
    extension<TResource>(IResourceBuilder<TResource> builder)
        where TResource : IResourceWithEndpoints, IResourceWithEnvironment
    {
        /// <summary>
        /// Tags this resource as being an Umbraco application.
        /// Also configures the application URL:s if we are running in a Codespace.
        /// </summary>
        public IResourceBuilder<TResource> WithUmbraco()
        {
            builder.WithAnnotation(new IsUmbracoAnnotation());

            if (builder.ApplicationBuilder.ExecutionContext.IsRunMode &&
                builder.ApplicationBuilder.ExecutionContext.IsRunningInCodespace)
            {
                ConfigureCodespaceUrls(builder);
            }


            return builder;
        }

        /// <summary>
        /// Returns true if this resource has been tagged as being an Umbraco application.
        /// </summary>
        public bool IsUmbraco() =>
            builder.Resource.HasAnnotationOfType<IsUmbracoAnnotation>();

        /// <summary>
        /// Refactors all URL:s of a resource to the Codespace host URL.
        /// </summary>
        private void ConfigureCodespaceUrls()
        {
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

                        // now build the Umbraco URL:s based on the Codespace host
                        var mainUri = new Uri(cb.Urls.First().Url);
                        builder.WithEnvironment("UMBRACO__CMS__WEBROUTING__UMBRACOAPPLICATIONURL", $"{mainUri.Scheme}://{mainUri.Host}");
                        builder.WithEnvironment("UMBRACO__CMS__SECURITY__BACKOFFICEHOST", $"{mainUri.Scheme}://{mainUri.Host}");
                    });
                }

                return Task.CompletedTask;
            });
        }
    }
}
