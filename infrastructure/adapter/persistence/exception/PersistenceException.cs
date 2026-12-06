namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Exception;

public sealed class PersistenceException : System.Exception
{
    private const string MessageSave = "Failed to save user with ID: '{0}'.";
    private const string MessageUpdate = "Failed to update user with ID: '{0}'.";
    private const string MessageFind = "Failed to find user with ID: '{0}'.";
    private const string MessageEmail = "Failed to find user with email: '{0}'.";
    private const string MessageAll = "Failed to retrieve all users.";
    private const string MessageDelete = "Failed to delete user with ID: '{0}'.";
    private const string MessageConnection = "Could not establish database connection.";

    private const string MessageContratoSave = "Failed to save contrato for user ID: '{0}'.";
    private const string MessageContratoUpdate = "Failed to update contrato with ID: '{0}'.";
    private const string MessageContratoFind = "Failed to find contrato with ID: '{0}'.";
    private const string MessageContratoAll = "Failed to retrieve all contratos.";
    private const string MessageContratoDelete = "Failed to delete contrato with ID: '{0}'.";

    private PersistenceException(string message, System.Exception innerException)
        : base(message, innerException)
    {
    }

    public static PersistenceException BecauseSaveFailed(string userId, System.Exception cause) =>
        new(string.Format(MessageSave, userId), cause);

    public static PersistenceException BecauseUpdateFailed(string userId, System.Exception cause) =>
        new(string.Format(MessageUpdate, userId), cause);

    public static PersistenceException BecauseFindByIdFailed(string userId, System.Exception cause) =>
        new(string.Format(MessageFind, userId), cause);

    public static PersistenceException BecauseFindByEmailFailed(string email, System.Exception cause) =>
        new(string.Format(MessageEmail, email), cause);

    public static PersistenceException BecauseFindAllFailed(System.Exception cause) =>
        new(MessageAll, cause);

    public static PersistenceException BecauseDeleteFailed(string userId, System.Exception cause) =>
        new(string.Format(MessageDelete, userId), cause);

    public static PersistenceException BecauseConnectionFailed(System.Exception cause) =>
        new(MessageConnection, cause);

    public static PersistenceException BecauseContratoSaveFailed(string idUsuario, System.Exception cause) =>
        new(string.Format(MessageContratoSave, idUsuario), cause);

    public static PersistenceException BecauseContratoUpdateFailed(int? contratoId, System.Exception cause) =>
        new(string.Format(MessageContratoUpdate, contratoId), cause);

    public static PersistenceException BecauseContratoFindByIdFailed(int contratoId, System.Exception cause) =>
        new(string.Format(MessageContratoFind, contratoId), cause);

    public static PersistenceException BecauseContratoFindAllFailed(System.Exception cause) =>
        new(MessageContratoAll, cause);

    public static PersistenceException BecauseContratoDeleteFailed(int contratoId, System.Exception cause) =>
        new(string.Format(MessageContratoDelete, contratoId), cause);
}
