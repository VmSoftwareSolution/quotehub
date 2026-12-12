using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using QuoteHub.Application.Abstractions.Messaging;
using ValidationException = QuoteHub.Domain.Exceptions.ValidationException;

namespace QuoteHub.Application.Tests.Abstractions;

public class SenderTests
{
    [Fact]
    public async Task Send_ValidRequest_RunsItsHandler()
    {
        var sender = BuildSender();

        var response = await sender.Send(new Ping("hola"), CancellationToken.None);

        Assert.Equal("pong: hola", response);
    }

    [Fact]
    public async Task Send_InvalidRequest_ThrowsValidationExceptionBeforeTheHandler()
    {
        var sender = BuildSender();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => sender.Send(new Ping(""), CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("text"));
        Assert.False(PingHandler.WasCalled);
    }

    private static ISender BuildSender()
    {
        PingHandler.WasCalled = false;
        var services = new ServiceCollection()
            .AddApplication()
            .AddScoped<IRequestHandler<Ping, string>, PingHandler>()
            .AddScoped<IValidator<Ping>, PingValidator>();

        return services.BuildServiceProvider().CreateScope().ServiceProvider.GetRequiredService<ISender>();
    }

    public sealed record Ping(string Text) : IRequest<string>;

    public sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public static bool WasCalled { get; set; }

        public Task<string> Handle(Ping request, CancellationToken cancellationToken)
        {
            WasCalled = true;
            return Task.FromResult($"pong: {request.Text}");
        }
    }

    public sealed class PingValidator : AbstractValidator<Ping>
    {
        public PingValidator()
        {
            RuleFor(x => x.Text).NotEmpty();
        }
    }
}
