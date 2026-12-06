using UsersManagement.Application.Ports.In;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Mapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Controller;

/// <summary>
/// Gestión de usuarios: crear, consultar, actualizar y eliminar.
/// </summary>
[ApiController]
[Authorize]
[Route("api/users")]
[Produces("application/json")]
[Tags("Users")]
public sealed class UserRestController : ControllerBase
{
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly IUpdateUserUseCase _updateUserUseCase;
    private readonly IDeleteUserUseCase _deleteUserUseCase;
    private readonly IGetUserByIdUseCase _getUserByIdUseCase;
    private readonly IGetAllUsersUseCase _getAllUsersUseCase;

    public UserRestController(
        ICreateUserUseCase createUserUseCase,
        IUpdateUserUseCase updateUserUseCase,
        IDeleteUserUseCase deleteUserUseCase,
        IGetUserByIdUseCase getUserByIdUseCase,
        IGetAllUsersUseCase getAllUsersUseCase)
    {
        _createUserUseCase = createUserUseCase;
        _updateUserUseCase = updateUserUseCase;
        _deleteUserUseCase = deleteUserUseCase;
        _getUserByIdUseCase = getUserByIdUseCase;
        _getAllUsersUseCase = getAllUsersUseCase;
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema. El ID debe ser único y el correo no puede estar en uso.
    /// Se enviará un correo de bienvenida con las credenciales al registrarlo.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    [EndpointSummary("Crear usuario")]
    [EndpointDescription(
        "Registra un nuevo usuario en el sistema. " +
        "El ID debe ser único y el correo no puede estar en uso. " +
        "Se enviará un correo de bienvenida con las credenciales al registrarlo.")]
    [ProducesResponseType(typeof(UserRestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserRestResponse>> CreateAsync(
        [FromBody] CreateUserRestRequest request,
        CancellationToken cancellationToken)
    {
        var command = UserRestMapper.ToCreateCommand(request);
        var user = await _createUserUseCase.ExecuteAsync(command, cancellationToken);
        var response = UserRestMapper.ToResponse(user);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = response.Id }, response);
    }

    /// <summary>
    /// Retorna la lista completa de usuarios ordenada alfabéticamente por nombre.
    /// </summary>
    [HttpGet]
    [EndpointSummary("Listar todos los usuarios")]
    [EndpointDescription("Retorna la lista completa de usuarios ordenada alfabéticamente por nombre.")]
    [ProducesResponseType(typeof(IReadOnlyList<UserRestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<UserRestResponse>>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var users = await _getAllUsersUseCase.ExecuteAsync(cancellationToken);
        return Ok(UserRestMapper.ToResponseList(users));
    }

    /// <summary>
    /// Retorna los datos de un usuario específico identificado por su ID único.
    /// </summary>
    /// <param name="id">ID único del usuario (ej. usr-001).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpGet("{id}")]
    [ActionName(nameof(GetByIdAsync))]
    [EndpointSummary("Obtener usuario por ID")]
    [EndpointDescription("Retorna los datos de un usuario específico identificado por su ID único.")]
    [ProducesResponseType(typeof(UserRestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserRestResponse>> GetByIdAsync(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var query = UserRestMapper.ToGetByIdQuery(id);
        var user = await _getUserByIdUseCase.ExecuteAsync(query, cancellationToken);
        return Ok(UserRestMapper.ToResponse(user));
    }

    /// <summary>
    /// Actualiza los datos de un usuario existente. Si se cambia el correo, este no debe estar en uso por otro usuario.
    /// Se enviará un correo de notificación de actualización.
    /// </summary>
    /// <param name="id">ID único del usuario a actualizar (ej. usr-001).</param>
    /// <param name="request">Datos actualizados del usuario.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpPut("{id}")]
    [EndpointSummary("Actualizar usuario")]
    [EndpointDescription(
        "Actualiza los datos de un usuario existente. " +
        "Si se cambia el correo, este no debe estar en uso por otro usuario. " +
        "Se enviará un correo de notificación de actualización.")]
    [ProducesResponseType(typeof(UserRestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserRestResponse>> UpdateAsync(
        [FromRoute] string id,
        [FromBody] UpdateUserRestRequest request,
        CancellationToken cancellationToken)
    {
        var command = UserRestMapper.ToUpdateCommand(id, request);
        var user = await _updateUserUseCase.ExecuteAsync(command, cancellationToken);
        return Ok(UserRestMapper.ToResponse(user));
    }

    /// <summary>
    /// Elimina permanentemente un usuario del sistema por su ID.
    /// </summary>
    /// <param name="id">ID único del usuario a eliminar (ej. usr-001).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpDelete("{id}")]
    [EndpointSummary("Eliminar usuario")]
    [EndpointDescription("Elimina permanentemente un usuario del sistema por su ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var command = UserRestMapper.ToDeleteCommand(id);
        await _deleteUserUseCase.ExecuteAsync(command, cancellationToken);
        return NoContent();
    }
}
