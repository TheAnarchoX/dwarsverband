namespace Dwarsverband.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "dwarsverband";
    public string Password { get; set; } = "dwarsverband";
    public string ExchangeName { get; set; } = "dwarsverband.events";
}
