using UsersManagement.Application.Ports.In;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Mapper;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

public sealed class ContratoController
{
    private readonly ICreateContratoUseCase _createContratoUseCase;
    private readonly IUpdateContratoUseCase _updateContratoUseCase;
    private readonly IDeleteContratoUseCase _deleteContratoUseCase;
    private readonly IGetContratoByIdUseCase _getContratoByIdUseCase;
    private readonly IGetAllContratoUseCase _getAllContratoUseCase;

    public ContratoController(
        ICreateContratoUseCase createContratoUseCase,
        IUpdateContratoUseCase updateContratoUseCase,
        IDeleteContratoUseCase deleteContratoUseCase,
        IGetContratoByIdUseCase getContratoByIdUseCase,
        IGetAllContratoUseCase getAllContratoUseCase)
    {
        _createContratoUseCase = createContratoUseCase;
        _updateContratoUseCase = updateContratoUseCase;
        _deleteContratoUseCase = deleteContratoUseCase;
        _getContratoByIdUseCase = getContratoByIdUseCase;
        _getAllContratoUseCase = getAllContratoUseCase;
    }

    public async Task<IReadOnlyList<ContratoResponse>> ListAllContratosAsync(
        CancellationToken cancellationToken = default)
    {
        var contratos = await _getAllContratoUseCase.ExecuteAsync(cancellationToken);
        return ContratoDesktopMapper.ToResponseList(contratos);
    }

    public async Task<ContratoResponse> FindContratoByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var query = ContratoDesktopMapper.ToGetByIdQuery(id);
        var contrato = await _getContratoByIdUseCase.ExecuteAsync(query, cancellationToken);
        return ContratoDesktopMapper.ToResponse(contrato);
    }

    public async Task<ContratoResponse> CreateContratoAsync(
        CreateContratoRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = ContratoDesktopMapper.ToCreateCommand(request);
        var contrato = await _createContratoUseCase.ExecuteAsync(command, cancellationToken);
        return ContratoDesktopMapper.ToResponse(contrato);
    }

    public async Task<ContratoResponse> UpdateContratoAsync(
        UpdateContratoRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = ContratoDesktopMapper.ToUpdateCommand(request);
        var contrato = await _updateContratoUseCase.ExecuteAsync(command, cancellationToken);
        return ContratoDesktopMapper.ToResponse(contrato);
    }

    public async Task DeleteContratoAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var command = ContratoDesktopMapper.ToDeleteCommand(id);
        await _deleteContratoUseCase.ExecuteAsync(command, cancellationToken);
    }
}
