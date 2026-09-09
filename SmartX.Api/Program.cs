using SmartX.Api.Models;
using SmartX.Api.Services;
using SmartX.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

// Allow the React frontend to communicate with the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Register application services
builder.Services.AddSingleton<SensorService>();
builder.Services.AddSingleton<TelemetryService>();
builder.Services.AddSingleton<TelemetryArrayService>();
builder.Services.AddSingleton<DeploymentService>();
builder.Services.AddSingleton<AttachmentService>();

var app = builder.Build();

app.UseCors("ReactFrontend");

app.MapGet("/api/status", () =>
{
    return Results.Ok(new
    {
        system = "Smart-X",
        status = "Online",
        message = "Smart-X API is running successfully."
    });
});

app.MapGet("/api/sensors", (SensorService sensorService) =>
{
    return Results.Ok(sensorService.GetAllSensors());
});

app.MapGet("/api/sensors/{id}", (int id, SensorService sensorService) =>
{
    var sensor = sensorService.GetSensorById(id);

    if (sensor is null)
    {
        return Results.NotFound(new
        {
            message = $"Sensor with ID {id} was not found."
        });
    }

    return Results.Ok(sensor);
});

app.MapGet("/api/telemetry", (TelemetryService telemetryService) =>
{
    return Results.Ok(telemetryService.GetAllReadings());
});

app.MapGet("/api/telemetry/{sensorId}", (
    int sensorId,
    TelemetryService telemetryService) =>
{
    var readings = telemetryService.GetReadingsBySensorId(sensorId);

    return Results.Ok(readings);
});

// Demonstrates the use of TelemetryPacket<T> with
// float, int, and bool telemetry values.
app.MapGet("/api/telemetry/packet/{sensorId}", (
    int sensorId,
    TelemetryService telemetryService) =>
{
    var reading = telemetryService
        .GetReadingsBySensorId(sensorId)
        .FirstOrDefault();

    if (reading is null)
    {
        return Results.NotFound(new
        {
            message = $"No telemetry reading was found for sensor ID {sensorId}."
        });
    }

    try
    {
        var packet = telemetryService.CreateTelemetryPacket(reading);

        return Results.Ok(packet);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new
        {
            message = ex.Message
        });
    }
});

app.MapPost("/api/sensors", (
    Sensor sensor,
    SensorService sensorService) =>
{
    var validationErrors = SensorValidator.Validate(sensor);

    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new
        {
            message = "Sensor validation failed.",
            errors = validationErrors
        });
    }

    var registeredSensor = sensorService.RegisterSensor(sensor);

    return Results.Created(
        $"/api/sensors/{registeredSensor.Id}",
        registeredSensor);
});

app.MapPost("/api/telemetry", (
    TelemetryReading reading,
    TelemetryService telemetryService) =>
{
    var validationErrors = TelemetryValidator.Validate(reading);

    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new
        {
            message = "Telemetry validation failed.",
            errors = validationErrors
        });
    }

    var addedReading = telemetryService.AddReading(reading);

    return Results.Created(
        $"/api/telemetry/{addedReading.SensorId}",
        addedReading);
});

app.MapGet("/api/telemetry/power/total", (
    TelemetryService telemetryService) =>
{
    var totalPower = telemetryService.CalculateTotalPower();

    return Results.Ok(new
    {
        totalWatts = totalPower.Watts,
        unit = "W"
    });
});

app.MapGet("/api/telemetry/array/matrix", (
    TelemetryArrayService arrayService) =>
{
    var matrix = arrayService.CreateTelemetryMatrix();
    var jsonFriendlyMatrix = arrayService.ConvertMatrixToJagged(matrix);

    return Results.Ok(jsonFriendlyMatrix);
});

app.MapGet("/api/telemetry/array/jagged", (
    TelemetryArrayService arrayService) =>
{
    var jaggedArray = arrayService.CreateTelemetryJaggedArray();

    return Results.Ok(jaggedArray);
});

app.MapGet("/api/deployment/hierarchy", (
    DeploymentService deploymentService) =>
{
    var hierarchy = deploymentService.BuildDeploymentHierarchy();

    return Results.Ok(hierarchy);
});

// Validates the nested deployment tree recursively.
app.MapGet("/api/deployment/validate", (
    DeploymentService deploymentService) =>
{
    var validationErrors = deploymentService.ValidateDeploymentTree();

    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new
        {
            valid = false,
            errors = validationErrors
        });
    }

    return Results.Ok(new
    {
        valid = true,
        message = "Deployment tree validation completed successfully.",
        errors = Array.Empty<string>()
    });
});

// Upload an attachment for a specific sensor.
app.MapPost("/api/sensors/{sensorId}/attachments", async (
    int sensorId,
    IFormFile file,
    AttachmentService attachmentService) =>
{
    if (file is null)
    {
        return Results.BadRequest(new
        {
            message = "A file is required."
        });
    }

    try
    {
        var result = await attachmentService.SaveAttachmentAsync(
            sensorId,
            file);

        return Results.Created(
            $"/api/sensors/{sensorId}/attachments",
            result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new
        {
            message = ex.Message
        });
    }
})
.DisableAntiforgery();

// Retrieves all attachments belonging to a specific sensor.
app.MapGet("/api/sensors/{sensorId}/attachments", (
    int sensorId,
    AttachmentService attachmentService) =>
{
    var attachments = attachmentService.GetAttachmentsBySensorId(
        sensorId);

    return Results.Ok(attachments);
});

// Retrieves/downloads an attachment by stored file name.
app.MapGet("/api/attachments/{fileName}", (
    string fileName,
    AttachmentService attachmentService) =>
{
    var filePath = attachmentService.GetAttachmentPath(fileName);

    if (filePath is null)
    {
        return Results.NotFound(new
        {
            message = "Attachment was not found."
        });
    }

    return Results.File(
        filePath,
        "application/octet-stream",
        fileName);
});

app.Run();