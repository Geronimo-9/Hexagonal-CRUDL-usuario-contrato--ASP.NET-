namespace UsersManagement.Application.Validation;

public interface IObjectValidator
{
    void ValidateAndThrow<T>(T instance);
}
