namespace Worker;

internal record SettingsOptions
{
    public string RabbitmqUser { get; init; } = string.Empty;
    public string RabbitmqPassword { get; init; } = string.Empty;
    public string RabbitmqVirtualHost { get; init; } = string.Empty;
    public string RabbitmqHostName { get; init; } = string.Empty;
}
