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
        /// Also configures the application URL:s if we are running in a Codespace (use WithCodespaceUrls()).
        /// </summary>
        public IResourceBuilder<TResource> WithUmbraco()
        {
            builder.WithAnnotation(new IsUmbracoAnnotation());
            return builder;
        }

        /// <summary>
        /// Returns true if this resource has been tagged as being an Umbraco application.
        /// </summary>
        public bool IsUmbraco =>
            builder.Resource.HasAnnotationOfType<IsUmbracoAnnotation>();

        /// <summary>
        /// Overrides the Umbraco application URL:s.
        /// </summary>
        internal IResourceBuilder<TResource> WithUmbracoApplicationUrl(string url)
        {
            builder.WithEnvironment("UMBRACO__CMS__WEBROUTING__UMBRACOAPPLICATIONURL", url);
            builder.WithEnvironment("UMBRACO__CMS__SECURITY__BACKOFFICEHOST", url);
            return builder;
        }
    }
}
