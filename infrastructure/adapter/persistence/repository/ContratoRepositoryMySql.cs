using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Dto;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Exception;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Mapper;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Repository;

public sealed class ContratoRepositoryMySql :
    ISaveContratoPort,
    IUpdateContratoPort,
    IGetContratoByIdPort,
    IGetAllContratoPort,
    IDeleteContratoPort
{
    private const string SqlInsert = """
        INSERT INTO contratos
            (id_usuario, empresa, empleado, funciones, monto, frecuencia_pago,
             fecha_firma, fecha_inicio, fecha_fin, estado, created_at, updated_at)
        VALUES
            (@id_usuario, @empresa, @empleado, @funciones, @monto, @frecuencia_pago,
             @fecha_firma, @fecha_inicio, @fecha_fin, @estado, NOW(), NOW())
        """;

    private const string SqlUpdate = """
        UPDATE contratos
        SET id_usuario = @id_usuario,
            empresa = @empresa,
            empleado = @empleado,
            funciones = @funciones,
            monto = @monto,
            frecuencia_pago = @frecuencia_pago,
            fecha_firma = @fecha_firma,
            fecha_inicio = @fecha_inicio,
            fecha_fin = @fecha_fin,
            estado = @estado,
            updated_at = NOW()
        WHERE id = @id
        """;

    private const string SqlSelectById = """
        SELECT id, id_usuario, empresa, empleado, funciones, monto, frecuencia_pago,
               fecha_firma, fecha_inicio, fecha_fin, estado, created_at, updated_at
        FROM contratos
        WHERE id = @id
        LIMIT 1
        """;

    private const string SqlSelectAll = """
        SELECT id, id_usuario, empresa, empleado, funciones, monto, frecuencia_pago,
               fecha_firma, fecha_inicio, fecha_fin, estado, created_at, updated_at
        FROM contratos
        ORDER BY id DESC
        """;

    private const string SqlDelete = """
        DELETE FROM contratos
        WHERE id = @id
        """;

    private readonly MySqlDataSource _dataSource;
    private readonly ILogger<ContratoRepositoryMySql> _logger;

    public ContratoRepositoryMySql(
        MySqlDataSource dataSource,
        ILogger<ContratoRepositoryMySql> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    public async Task<Contrato> SaveAsync(
        Contrato contrato,
        CancellationToken cancellationToken = default)
    {
        var dto = ContratoPersistenceMapper.FromModelToDto(contrato);
        var generatedId = await ExecuteSaveAsync(dto, cancellationToken);
        return await FindByIdOrFailAsync(generatedId, cancellationToken);
    }

    public async Task<Contrato> UpdateAsync(
        Contrato contrato,
        CancellationToken cancellationToken = default)
    {
        var dto = ContratoPersistenceMapper.FromModelToDto(contrato);
        await ExecuteUpdateAsync(dto, cancellationToken);
        return await FindByIdOrFailAsync(
            contrato.Id ?? throw new InvalidOperationException("Contrato ID is required for update."),
            cancellationToken);
    }

    public async Task<Contrato?> GetByIdAsync(
        int contratoId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlSelectById, connection);
            command.Parameters.AddWithValue("@id", contratoId);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return ContratoPersistenceMapper.FromReaderToModel(reader);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error finding contrato with ID {ContratoId}", contratoId);
            throw PersistenceException.BecauseContratoFindByIdFailed(contratoId, exception);
        }
    }

    public async Task<IReadOnlyList<Contrato>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlSelectAll, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            return await ContratoPersistenceMapper.FromReaderToModelListAsync(reader, cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error retrieving all contratos");
            throw PersistenceException.BecauseContratoFindAllFailed(exception);
        }
    }

    public async Task DeleteAsync(
        int contratoId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlDelete, connection);
            command.Parameters.AddWithValue("@id", contratoId);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error deleting contrato with ID {ContratoId}", contratoId);
            throw PersistenceException.BecauseContratoDeleteFailed(contratoId, exception);
        }
    }

    private async Task<int> ExecuteSaveAsync(
        ContratoPersistenceDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlInsert, connection);
            AddCommonParameters(command, dto);

            await command.ExecuteNonQueryAsync(cancellationToken);

            if (command.LastInsertedId > 0)
            {
                return checked((int)command.LastInsertedId);
            }

            throw new InvalidOperationException("Creating contrato failed, no ID obtained.");
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error saving contrato for user ID {UserId}", dto.IdUsuario);
            throw PersistenceException.BecauseContratoSaveFailed(dto.IdUsuario, exception);
        }
    }

    private async Task ExecuteUpdateAsync(
        ContratoPersistenceDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlUpdate, connection);
            AddCommonParameters(command, dto);
            command.Parameters.AddWithValue("@id", dto.Id);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error updating contrato with ID {ContratoId}", dto.Id);
            throw PersistenceException.BecauseContratoUpdateFailed(dto.Id, exception);
        }
    }

    private static void AddCommonParameters(MySqlCommand command, ContratoPersistenceDto dto)
    {
        command.Parameters.AddWithValue("@id_usuario", dto.IdUsuario);
        command.Parameters.AddWithValue("@empresa", dto.Empresa);
        command.Parameters.AddWithValue("@empleado", dto.Empleado);
        command.Parameters.AddWithValue("@funciones", dto.Funciones);
        command.Parameters.AddWithValue("@monto", dto.Monto);
        command.Parameters.AddWithValue("@frecuencia_pago", dto.FrecuenciaPago);
        command.Parameters.AddWithValue("@fecha_firma", dto.FechaFirma);
        command.Parameters.AddWithValue("@fecha_inicio", dto.FechaInicio);
        command.Parameters.AddWithValue("@fecha_fin", dto.FechaFin);
        command.Parameters.AddWithValue("@estado", dto.Estado);
    }


public Contrato Save(Contrato contrato)
        => SaveAsync(contrato).GetAwaiter().GetResult();

    public Contrato Update(Contrato contrato)
        => UpdateAsync(contrato).GetAwaiter().GetResult();

    public Contrato? GetById(int contratoId)
        => GetByIdAsync(contratoId).GetAwaiter().GetResult();

    public IReadOnlyList<Contrato> GetAll()
        => GetAllAsync().GetAwaiter().GetResult();

    public void Delete(int contratoId)
        => DeleteAsync(contratoId).GetAwaiter().GetResult();


    private async Task<Contrato> FindByIdOrFailAsync(
        int contratoId,
        CancellationToken cancellationToken)
    {
        var contrato = await GetByIdAsync(contratoId, cancellationToken);
        return contrato ?? throw ContratoNotFoundException.BecauseIdWasNotFound(contratoId.ToString());
    }
}
