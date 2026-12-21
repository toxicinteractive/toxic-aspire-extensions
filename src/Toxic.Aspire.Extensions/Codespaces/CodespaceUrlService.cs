using Microsoft.Extensions.Options;

namespace Toxic.Aspire.Extensions;

/// <summary>
/// Used to build a URL for a resource running in a GitHub Codespace.
/// </summary>
public class CodespaceUrlService
{
    private readonly IOptions<CodespaceOptions> _options;

    public CodespaceUrlService(IOptions<CodespaceOptions> options)
    {
        _options = options;
    }

    /// <summary>
    /// Gets the URL to the resource in the currently running GitHub Codespace, or null if the application isn't running in one.
    /// </summary>
    public string? GetCodespaceUrl(string url)
    {
        if (!_options.Value.IsCodespace)
        {
            return null;
        }

        var uri = new Uri(url);
        return $"{uri.Scheme}://redesigned-orbit-p746r5pqx4f6-{uri.Port}.app.github.dev{uri.AbsolutePath}{uri.Query}";
    }
}
