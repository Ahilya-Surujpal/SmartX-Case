using Microsoft.AspNetCore.Http;
using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;
// Handles file uploads and attachment retrieval for registered sensors.cd smartx-client
public class AttachmentService
{
    private readonly string _uploadFolder;

    public AttachmentService(IHostEnvironment environment)
    {
        _uploadFolder = Path.Combine(
            environment.ContentRootPath,
            "Attachments");

        Directory.CreateDirectory(_uploadFolder);
    }

    public async Task<SensorAttachment> SaveAttachmentAsync(
        int sensorId,
        IFormFile file)
    {
        if (file.Length == 0)
        {
            throw new ArgumentException(
                "The uploaded file is empty.");
        }

        var sensorExists = SensorData.Sensors
            .Any(sensor => sensor.Id == sensorId);

        if (!sensorExists)
        {
            throw new ArgumentException(
                $"Sensor with ID {sensorId} does not exist.");
        }

        var extension = Path.GetExtension(file.FileName);

        var safeFileName =
            $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(
            _uploadFolder,
            safeFileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.Create);

        await file.CopyToAsync(stream);

        var nextId = AttachmentsData.Attachments.Count > 0
            ? AttachmentsData.Attachments.Max(
                attachment => attachment.Id) + 1
            : 1;

        var attachment = new SensorAttachment
        {
            Id = nextId,
            SensorId = sensorId,
            FileName = file.FileName,
            FilePath = safeFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        AttachmentsData.Attachments.Add(attachment);

        return attachment;
    }

    public List<SensorAttachment> GetAttachmentsForSensor(
        int sensorId)
    {
        return AttachmentsData.Attachments
            .Where(attachment => attachment.SensorId == sensorId)
            .OrderByDescending(attachment => attachment.UploadedAt)
            .ToList();
    }

    public string? GetAttachmentPath(string storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            return null;
        }

        var safeFileName = Path.GetFileName(storedFileName);

        var filePath = Path.Combine(
            _uploadFolder,
            safeFileName);

        if (!File.Exists(filePath))
        {
            return null;
        }

        return filePath;
    }
}