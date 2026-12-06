using UsersManagement.Application.Ports.In;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Mapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Controller;

/// <summary>
/// Gestión de contratos: crear, consultar, actualizar y eliminar.
/// </summary>
[ApiController]
[Authorize]
[Route("api/contratos")]
[Produces("application/json")]
[Tags("Contratos")]
public sealed class ContratoRestController : ControllerBase
{
    private readonly ICreateContratoUseCase _createContratoUseCase;
    private readonly IUpdateContratoUseCase _updateContratoUseCase;
    private readonly IDeleteContratoUseCase _deleteContratoUseCase;
    private readonly IGetContratoByIdUseCase _getContratoByIdUseCase;
    private readonly IGetAllContratoUseCase _getAllContratoUseCase;

    public ContratoRestController(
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

    /// <summary>
    /// Registra un nuevo contrato asociado a un usuario existente.
    /// </summary>
    [HttpPost]
    [EndpointSummary("Crear contrato")]
    [EndpointDescription("Registra un nuevo contrato asociado a un usuario existente.")]
    [ProducesResponseType(typeof(ContratoRestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContratoRestResponse>> CreateAsync(
        [FromBody] CreateContratoRestRequest request,
        CancellationToken cancellationToken)
    {
        var command = ContratoRestMapper.ToCreateCommand(request);
        var contrato = await _createContratoUseCase.ExecuteAsync(command, cancellationToken);
        var response = ContratoRestMapper.ToResponse(contrato);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = response.Id }, response);
    }

    /// <summary>
    /// Retorna la lista completa de contratos.
    /// </summary>
    [HttpGet]
    [EndpointSummary("Listar todos los contratos")]
    [EndpointDescription("Retorna la lista completa de contratos.")]
    [ProducesResponseType(typeof(IReadOnlyList<ContratoRestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<ContratoRestResponse>>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var contratos = await _getAllContratoUseCase.ExecuteAsync(cancellationToken);
        return Ok(ContratoRestMapper.ToResponseList(contratos));
    }

    /// <summary>
    /// Retorna los datos de un contrato específico identificado por su ID.
    /// </summary>
    /// <param name="id">ID numérico del contrato.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpGet("{id:int}")]
    [ActionName(nameof(GetByIdAsync))]
    [EndpointSummary("Obtener contrato por ID")]
    [EndpointDescription("Retorna los datos de un contrato específico identificado por su ID.")]
    [ProducesResponseType(typeof(ContratoRestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContratoRestResponse>> GetByIdAsync(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = ContratoRestMapper.ToGetByIdQuery(id);
        var contrato = await _getContratoByIdUseCase.ExecuteAsync(query, cancellationToken);
        return Ok(ContratoRestMapper.ToResponse(contrato));
    }

    /// <summary>
    /// Actualiza los datos de un contrato existente.
    /// </summary>
    /// <param name="id">ID numérico del contrato a actualizar.</param>
    /// <param name="request">Datos actualizados del contrato.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpPut("{id:int}")]
    [EndpointSummary("Actualizar contrato")]
    [EndpointDescription("Actualiza los datos de un contrato existente.")]
    [ProducesResponseType(typeof(ContratoRestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContratoRestResponse>> UpdateAsync(
        [FromRoute] int id,
        [FromBody] UpdateContratoRestRequest request,
        CancellationToken cancellationToken)
    {
        var command = ContratoRestMapper.ToUpdateCommand(id, request);
        var contrato = await _updateContratoUseCase.ExecuteAsync(command, cancellationToken);
        return Ok(ContratoRestMapper.ToResponse(contrato));
    }

    /// <summary>
    /// Elimina permanentemente un contrato del sistema por su ID.
    /// </summary>
    /// <param name="id">ID numérico del contrato a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Eliminar contrato")]
    [EndpointDescription("Elimina permanentemente un contrato del sistema por su ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = ContratoRestMapper.ToDeleteCommand(id);
        await _deleteContratoUseCase.ExecuteAsync(command, cancellationToken);
        return NoContent();
    }
}
