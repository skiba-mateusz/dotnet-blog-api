using Microsoft.Net.Http.Headers;

namespace Shop02.AppConfig;

public static class HttpRequestExtensions
{
    private const string RequestedWithHeader = "X-Requested-With";
    private const string XmlHttpRequest = "XMLHttpRequest";

    public static readonly MediaTypeHeaderValue TextHtmlMediaType = new MediaTypeHeaderValue("text/html");
    public static readonly MediaTypeHeaderValue JsonMediaType = new MediaTypeHeaderValue("application/json");
    public static readonly MediaTypeHeaderValue TextPlainMediaType = new MediaTypeHeaderValue("text/plain");



    public static bool IsAjaxRequest(this HttpRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (request.Query[RequestedWithHeader] == XmlHttpRequest)
        {
            return true;
        }

        return request.Headers != null && request.Headers[RequestedWithHeader] == XmlHttpRequest;
    }

    public static bool AcceptsJson(this HttpRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var accept = request.GetTypedHeaders()?.Accept;
        if (accept == null)
        {
            return false;
        }
        return accept.Any(i => i.IsSubsetOf(JsonMediaType));
    }
}
