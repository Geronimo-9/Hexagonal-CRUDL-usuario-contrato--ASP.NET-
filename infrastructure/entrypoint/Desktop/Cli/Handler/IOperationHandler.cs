namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public interface IOperationHandler
{
    Task HandleAsync(CancellationToken cancellationToken = default);
}
