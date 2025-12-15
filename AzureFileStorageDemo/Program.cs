using System;
using System.Threading.Tasks;

namespace AzureFileStorageDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var service = new AzureFileStorageService(
                "<AZURE_CONNECTION_STRING>",
                "fileshare"
            );

            await service.CreateDirectoryAsync("demo");
            Console.WriteLine("1. Папка створена");

            await service.UploadFileAsync("demo", "test.txt");
            Console.WriteLine("2. Файл завантажено");

            var items = await service.ListDirectoryAsync("demo");
            Console.WriteLine("3. Вміст папки:");
            foreach (var item in items)
                Console.WriteLine(" - " + item);

            await service.RenameFileAsync("demo/test.txt", "demo/test-renamed.txt");
            Console.WriteLine("4. Файл перейменовано");

            await service.DownloadFileAsync(
                "demo/test-renamed.txt",
                "downloaded-test.txt"
            );
            Console.WriteLine("5. Файл скачано");

            await service.DownloadDirectoryAsync("demo", "DownloadedDemo");
            Console.WriteLine("6. Папку скачано");

            await service.DeleteFileAsync("demo/test-renamed.txt");
            Console.WriteLine("7. Файл видалено");

            await service.DeleteDirectoryRecursiveAsync("demo");
            Console.WriteLine("8. Папку видалено");

            Console.WriteLine("Демонстрація завершена");
        }
    }
}
