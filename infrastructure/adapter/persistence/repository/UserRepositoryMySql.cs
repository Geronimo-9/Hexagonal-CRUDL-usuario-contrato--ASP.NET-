using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Dto;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Exception;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Mapper;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Repository;

public sealed class UserRepositoryMySql :
    ISaveUserPort,
    IUpdateUserPort,
    IGetUserByIdPort,
    IGetUserByEmailPort,
    IGetAllUsersPort,
    IDeleteUserPort
{
    private const string SqlInsert = """
        INSERT INTO users
            (id, name, email, password, role, status, created_at, updated_at)
        VALUES
            (@id, @name, @email, @password, @role, @status, NOW(), NOW())
        """;

    private const string SqlUpdate = """
        UPDATE users
        SET name = @name,
            email = @email,
            password = @password,
            role = @role,
            status = @status,
            updated_at = NOW()
        WHERE id = @id
        """;

    private const string SqlSelectById = """
        SELECT id, name, email, password, role, status, created_at, updated_at
        FROM users
        WHERE id = @id
        LIMIT 1
        """;

    private const string SqlSelectByEmail = """
        SELECT id, name, email, password, role, status, created_at, updated_at
        FROM users
        WHERE email = @email
        LIMIT 1
        """;

    private const string SqlSelectAll = """
        SELECT id, name, email, password, role, status, created_at, updated_at
        FROM users
        ORDER BY name ASC
        """;

    private const string SqlDelete = """
        DELETE FROM users
        WHERE id = @id
        """;

    private readonly MySqlDataSource _dataSource;
    private readonly ILogger<UserRepositoryMySql> _logger;

    public UserRepositoryMySql(
        MySqlDataSource dataSource,
        ILogger<UserRepositoryMySql> logger)
    {
        _dataSource = dataSource;
        _logger = logger;
    }

    public async Task<UserModel> SaveAsync(
        UserModel user,
        CancellationToken cancellationToken = default)
    {
        var dto = UserPersistenceMapper.FromModelToDto(user);
        await ExecuteSaveAsync(dto, cancellationToken);
        return await FindByIdOrFailAsync(user.Id, cancellationToken);
    }

    public async Task<UserModel> UpdateAsync(
        UserModel user,
        CancellationToken cancellationToken = default)
    {
        var dto = UserPersistenceMapper.FromModelToDto(user);
        await ExecuteUpdateAsync(dto, cancellationToken);
        return await FindByIdOrFailAsync(user.Id, cancellationToken);
    }

    public async Task<UserModel?> GetByIdAsync(
        UserId userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlSelectById, connection);
            command.Parameters.AddWithValue("@id", userId.Value);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return UserPersistenceMapper.FromReaderToModel(reader);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error finding user with ID {UserId}", userId.Value);
            throw PersistenceException.BecauseFindByIdFailed(userId.Value, exception);
        }
    }

    public async Task<UserModel?> GetByEmailAsync(
        UserEmail email,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlSelectByEmail, connection);
            command.Parameters.AddWithValue("@email", email.Value);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return UserPersistenceMapper.FromReaderToModel(reader);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error finding user with email {Email}", email.Value);
            throw PersistenceException.BecauseFindByEmailFailed(email.Value, exception);
        }
    }

    public async Task<IReadOnlyList<UserModel>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlSelectAll, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            return await UserPersistenceMapper.FromReaderToModelListAsync(reader, cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error retrieving all users");
            throw PersistenceException.BecauseFindAllFailed(exception);
        }
    }

    public async Task DeleteAsync(
        UserId userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlDelete, connection);
            command.Parameters.AddWithValue("@id", userId.Value);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error deleting user with ID {UserId}", userId.Value);
            throw PersistenceException.BecauseDeleteFailed(userId.Value, exception);
        }
    }

    private async Task ExecuteSaveAsync(
        UserPersistenceDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlInsert, connection);
            AddUserParameters(command, dto);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error saving user with ID {UserId}", dto.Id);
            throw PersistenceException.BecauseSaveFailed(dto.Id, exception);
        }
    }

    private async Task ExecuteUpdateAsync(
        UserPersistenceDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = new MySqlCommand(SqlUpdate, connection);
            AddUserParameters(command, dto);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Error updating user with ID {UserId}", dto.Id);
            throw PersistenceException.BecauseUpdateFailed(dto.Id, exception);
        }
    }

    private static void AddUserParameters(MySqlCommand command, UserPersistenceDto dto)
    {
        command.Parameters.AddWithValue("@id", dto.Id);
        command.Parameters.AddWithValue("@name", dto.Name);
        command.Parameters.AddWithValue("@email", dto.Email);
        command.Parameters.AddWithValue("@password", dto.Password);
        command.Parameters.AddWithValue("@role", dto.Role);
        command.Parameters.AddWithValue("@status", dto.Status);
    }

public UserModel Save(UserModel user)
        => SaveAsync(user).GetAwaiter().GetResult();

    public UserModel Update(UserModel user)
        => UpdateAsync(user).GetAwaiter().GetResult();

    public UserModel? GetById(UserId userId)
        => GetByIdAsync(userId).GetAwaiter().GetResult();

    public UserModel? GetByEmail(UserEmail email)
        => GetByEmailAsync(email).GetAwaiter().GetResult();

    public IReadOnlyList<UserModel> GetAll()
        => GetAllAsync().GetAwaiter().GetResult();

    public void Delete(UserId userId)
        => DeleteAsync(userId).GetAwaiter().GetResult();

    private async Task<UserModel> FindByIdOrFailAsync(
        UserId userId,
        CancellationToken cancellationToken)
    {
        var user = await GetByIdAsync(userId, cancellationToken);
        return user ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }
}
