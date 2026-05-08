namespace BrokerPanel.Online.Application.Common.Exceptions;

public class ExternalResourceException(string resource, string request, string response)
    : Exception($"ExternalResourceException >> An error occurred with the external resource '{resource}'.")
{
    public string Resource { get; } = resource;
    public string Request { get; } = request;
    public string Response { get; } = response;
}