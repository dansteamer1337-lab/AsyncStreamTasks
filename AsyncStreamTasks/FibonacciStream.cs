using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace AsyncStreamTasks;

public static class FibonacciStream
{
    public static async IAsyncEnumerable<int> GenerateFibonacciWithDelay(
        int count,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (count <= 0)
            throw new ArgumentException("Count must be positive", nameof(count));

        int a = 0, b = 1;
        int delayMs = 100;

        for (int i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int currentNumber = a;

            int next = a + b;
            a = b;
            b = next;

            yield return currentNumber;

            await Task.Delay(delayMs, cancellationToken);
            delayMs += 100;
        }
    }
}