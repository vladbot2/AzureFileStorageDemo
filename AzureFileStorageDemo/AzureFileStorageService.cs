using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

public class AzureFileStorageService
{
    private readonly ShareClient _shareClient;

    public AzureFileStorageService(string connectionString, string shareName)
    {
        _shareClient = new ShareClient(connectionString, shareName);
        _shareClient.CreateIfNotExists();
    }

    // 1
    public async Task CreateDirectoryAsync(string directoryPath)
    {
        var dir = _shareClient.GetDirectoryClient(directoryPath);
        await dir.CreateIfNotExistsAsync();
    }

    // 2
    public async Task DeleteDirectoryRecursiveAsync(string directoryPath)
    {
        var dir = _shareClient.GetDirectoryClient(directoryPath);

        await foreach (var item in dir.GetFilesAndDirectoriesAsync())
        {
            if (item.IsDirectory)
                await DeleteDirectoryRecursiveAsync($"{directoryPath}/{item.Name}");
            else
                await dir.GetFileClient(item.Name).DeleteIfExistsAsync();
        }

        await dir.DeleteIfExistsAsync();
    }

    // 3
    public async Task<List<string>> ListDirectoryAsync(string directoryPath)
    {
        var result = new List<string>();
        var dir = _shareClient.GetDirectoryClient(directoryPath);

        await foreach (var item in dir.GetFilesAndDirectoriesAsync())
            result.Add(item.Name);

        return result;
    }

    // 4
    public async Task DownloadDirectoryAsync(string directoryPath, string localPath)
    {
        Directory.CreateDirectory(localPath);
        var dir = _shareClient.GetDirectoryClient(directoryPath);

        await foreach (var item in dir.GetFilesAndDirectoriesAsync())
        {
            if (item.IsDirectory)
            {
                await DownloadDirectoryAsync(
                    $"{directoryPath}/{item.Name}",
                    Path.Combine(localPath, item.Name)
                );
            }
            else
            {
                await DownloadFileAsync(
                    $"{directoryPath}/{item.Name}",
                    Path.Combine(localPath, item.Name)
                );
            }
        }
    }

    // 5
    public async Task UploadFileAsync(string directoryPath, string localFilePath)
    {
        var dir = _shareClient.GetDirectoryClient(directoryPath);
        await dir.CreateIfNotExistsAsync();

        var file = dir.GetFileClient(Path.GetFileName(localFilePath));
        using var stream = File.OpenRead(localFilePath);

        await file.CreateAsync(stream.Length);
        await file.UploadRangeAsync(
            new HttpRange(0, stream.Length),
            stream
        );
    }

    // 6
    public async Task DownloadFileAsync(string filePath, string localFilePath)
    {
        var file = _shareClient.GetRootDirectoryClient().GetFileClient(filePath);
        var response = await file.DownloadAsync();

        using var fs = File.Create(localFilePath);
        await response.Value.Content.CopyToAsync(fs);
    }

    // 7
    public async Task DeleteFileAsync(string filePath)
    {
        var file = _shareClient.GetRootDirectoryClient().GetFileClient(filePath);
        await file.DeleteIfExistsAsync();
    }

    // 8
    public async Task RenameFileAsync(string oldPath, string newPath)
    {
        var root = _shareClient.GetRootDirectoryClient();
        var source = root.GetFileClient(oldPath);

        var targetDirPath = Path.GetDirectoryName(newPath)?.Replace("\\", "/");
        var targetFileName = Path.GetFileName(newPath);

        var targetDir = string.IsNullOrEmpty(targetDirPath)
            ? root
            : _shareClient.GetDirectoryClient(targetDirPath);

        await targetDir.CreateIfNotExistsAsync();

        var target = targetDir.GetFileClient(targetFileName);
        await target.StartCopyAsync(source.Uri);
        await source.DeleteIfExistsAsync();
    }
}
