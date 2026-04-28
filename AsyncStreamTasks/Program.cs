using System.Diagnostics;
using AsyncStreamTasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Задание 1: Числа Фибоначчи с увеличивающейся задержкой ===\n");
        await Task1Demo();

        Console.WriteLine("\n\n=== Задание 2: Асинхронная обработка файла ===\n");
        await Task2Demo();
    }

    static async Task Task1Demo()
    {
        var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (sender, e) =>
        {
            Console.WriteLine("\nОтмена операции...");
            cts.Cancel();
            e.Cancel = true;
        };

        try
        {
            Console.WriteLine("Генерация 15 чисел Фибоначчи с увеличивающейся задержкой:");
            Console.WriteLine("(Задержка увеличивается на 100 мс с каждым числом)\n");

            var stopwatch = Stopwatch.StartNew();
            int count = 0;

            await foreach (var number in FibonacciStream.GenerateFibonacciWithDelay(15, cts.Token))
            {
                count++;
                Console.WriteLine($"[{stopwatch.ElapsedMilliseconds,5}ms] Число #{count}: {number}");
            }

            Console.WriteLine($"\nГенерация завершена. Получено {count} чисел за {stopwatch.ElapsedMilliseconds}ms");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nОперация была отменена пользователем");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nОшибка при генерации: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nНепредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            cts.Dispose();
        }
    }

    static async Task Task2Demo()
    {
        string testFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_data.txt");
        CreateTestFile(testFilePath);

        var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (sender, e) =>
        {
            Console.WriteLine("\nОтмена операции...");
            cts.Cancel();
            e.Cancel = true;
        };

        try
        {
            Console.WriteLine($"Чтение и обработка файла: {testFilePath}\n");

            await foreach (var (lineNumber, sum) in FileDataProcessor.ProcessFileAsync(testFilePath, cts.Token))
            {
                Console.WriteLine($"Строка {lineNumber,2}: сумма = {sum,10:F2}");
            }

            Console.WriteLine("\nОбработка файла успешно завершена");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Файл не найден: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nОшибка обработки данных: {ex.Message}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nОперация была отменена пользователем");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nНепредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            cts.Dispose();
        }
    }

    static void CreateTestFile(string filePath)
    {
        var lines = new[]
        {
            "10 20 30.5 40.25",
            "5 15 25",
            "100.1 200.2 300.3",
            "1 2 3 4 5 6 7 8 9 10",
            "invalid data will cause error",
            "50 50 50 50",
            "0.1 0.2 0.3 0.4 0.5",
            "1000 2000 3000",
            "7 14 21 28 35",
            "42"
        };

        File.WriteAllLines(filePath, lines);
        Console.WriteLine($"Создан тестовый файл с {lines.Length} строками\n");

        Console.WriteLine("Содержимое файла:");
        for (int i = 0; i < lines.Length; i++)
        {
            Console.WriteLine($"  {i + 1,2}: {lines[i]}");
        }
        Console.WriteLine();
    }
}