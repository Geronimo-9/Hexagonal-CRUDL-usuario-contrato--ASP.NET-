namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;

public sealed class ConsoleIO
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleIO()
        : this(Console.In, Console.Out)
    {
    }

    public ConsoleIO(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    // ── input ─────────────────────────────────────────────────────────────────

    public string ReadRequired(string prompt)
    {
        while (true)
        {
            _output.Write(prompt);
            var value = (_input.ReadLine() ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            _output.WriteLine("  Value cannot be blank. Please try again.");
        }
    }

    public string ReadOptional(string prompt)
    {
        _output.Write(prompt);
        return (_input.ReadLine() ?? string.Empty).Trim();
    }

    public int ReadInt(string prompt)
    {
        while (true)
        {
            _output.Write(prompt);
            var raw = (_input.ReadLine() ?? string.Empty).Trim();
            if (int.TryParse(raw, out var value))
            {
                return value;
            }

            _output.WriteLine("  Invalid input. Please enter a number.");
        }
    }

    // ── output ────────────────────────────────────────────────────────────────

    public void WriteLine(string message) => _output.WriteLine(message);

    public void WriteLine() => _output.WriteLine();

    public void WriteFormatted(string format, params object?[] args) =>
        _output.Write(string.Format(format, args));
}
