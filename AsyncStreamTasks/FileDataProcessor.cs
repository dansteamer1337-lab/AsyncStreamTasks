using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace AsyncStreamTasks;

public static class FileDataProcessor
{
    public static async IAsyncEnumerable<(int LineNumber, double Sum)> ProcessFileAsync(
        string filePath,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File not found: {filePath}");

        using var reader = new StreamReader(filePath, Encoding.UTF8);
        int lineNumber = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? line = await reader.ReadLineAsync(cancellationToken);
            if (line == null)
                break;

            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                yield return (lineNumber, 0);
                continue;
            }

            double sum = ProcessLine(line, lineNumber);
            yield return (lineNumber, sum);
        }
    }

    private static double ProcessLine(string line, int lineNumber)
    {
        try
        {
            var numbers = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            double sum = 0;

            foreach (var numberStr in numbers)
            {
                if (double.TryParse(numberStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                {
                    sum += value;
                }
                else
                {
                    throw new FormatException($"Invalid number format '{numberStr}' at line {lineNumber}");
                }
            }

            return sum;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error processing line {lineNumber}: {ex.Message}", ex);
        }
    }
}