using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Validation;

public sealed class DataAnnotationsObjectValidator : IObjectValidator
{
    public void ValidateAndThrow<T>(T instance)
    {
        if (instance is null)
        {
            throw new ArgumentNullException(nameof(instance));
        }

        var context = new ValidationContext(instance);
        var results = new List<ValidationResult>();

        if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                instance,
                context,
                results,
                validateAllProperties: true))
        {
            throw new CommandValidationException(results);
        }
    }
}
