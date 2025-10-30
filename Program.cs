using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal static class Program
    {
        public class ConfigFormatException : FormatException
        {
            public int LineNumber { get; }

            public ConfigFormatException(string message, int lineNumber, Exception innerException)
                : base($"{message} (рядок {lineNumber})", innerException)
            {
                LineNumber = lineNumber;
            }
        }
        public static (string key, string value) ParseSetting(string line
            , [CallerArgumentExpression(nameof(line))] string? argLine = null
            )
        {
            if (string.IsNullOrEmpty(line))
            {
                throw new ArgumentNullException(nameof(line), "Рядок не може бути порожнім або null.");
            }

            int separatorIndex = line.IndexOf('=');

            if (separatorIndex == -1)
            {
                throw new FormatException($"Рядок {argLine} не містить символу '='. Формат має бути key=value.");
            }

            string key = line.Substring(0, separatorIndex).Trim();
            string value = line.Substring(separatorIndex + 1).Trim();

            return (key, value);
        }
        public static Dictionary<string, string> ParseFile(string path)
        {
            var result = new Dictionary<string, string>();

            var lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                int lineNumber = i + 1;

                if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                {
                    continue;
                }

                try
                {
                    var (key, value) = ParseSetting(line);
                    result[key] = value;
                }
                catch (Exception ex) when (ex is ArgumentNullException || ex is FormatException)
                {
                    throw new ConfigFormatException(ex.Message, lineNumber, ex);
                }
            }

            return result;
        }
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                var resultWithSuccess = ParseSetting("username=admin");
                Console.WriteLine($"Key: {resultWithSuccess.key}, Value: {resultWithSuccess.value}");

                var resultWithError = ParseSetting("username@admin");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"ArgumentNullException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }

            Console.WriteLine($"\n-----------------------------------------------------\n");

            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "config.txt");
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл config.txt не знайдено. Створи файл поруч із програмою.");
                    return;
                }

                var config = ParseFile(path);

                foreach (var kvp in config)
                {
                    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
                }
            }
            catch (ConfigFormatException ex)
            {
                Console.WriteLine($"ConfigFormatException: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected exception: {ex.Message}");
            }

            finally { Console.WriteLine("\nfinally, ми закінчили."); }
        }

    }
}
