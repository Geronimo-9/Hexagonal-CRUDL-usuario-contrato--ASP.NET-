using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace UsersManagement.Application.Validation;

public sealed class CommandValidationException : ValidationException
{
    public IReadOnlyCollection<ValidationResult> Errors { get; }

    public CommandValidationException(IEnumerable<ValidationResult> errors)
        : base(BuildMessage(errors))
    {
        Errors = errors.ToList().AsReadOnly();
    }

    private static string BuildMessage(IEnumerable<ValidationResult> errors)
    {
        var messages = errors
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m));
        var joined = string.Join("; ", messages);
        return string.IsNullOrWhiteSpace(joined) ? "Validation failed." : joined;
    }
}
