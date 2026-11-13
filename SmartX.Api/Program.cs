using SmartX.Api.Data;
using SmartX.Api.Data.Part2;
using SmartX.Api.Models;
using SmartX.Api.Services;
using SmartX.Api.Validators;
using SmartX.Api.Data.Part3;

var builder = WebApplication.CreateBuilder(args);

// API startup and endpoint-routing implementation informed by
// Microsoft (2026).
//Microsoft. 2026. *Minimal APIs quick reference* [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0 [Accessed 19 October 2026].
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                {
                    return false;
                }

                return uri.Host == "localhost" &&
                       (uri.Port == 5173 ||
                        uri.Port == 5174 ||
                        uri.Port == 5175);
            })
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Registers the application services used by the Smart-X API.
builder.Services.AddSingleton<SensorService>();
builder.Services.AddSingleton<TelemetryService>();
builder.Services.AddSingleton<TelemetryArrayService>();
builder.Services.AddSingleton<DeploymentService>();
builder.Services.AddSingleton<AttachmentService>();
builder.Services.AddSingleton<CommandProcessingService>();
builder.Services.AddSingleton<PredictiveActionService>();
builder.Services.AddPart3Services();

var app = builder.Build();

app.UseCors("ReactFrontend");
app.MapPart3Endpoints();
app.InitialisePart3Network();


app.MapGet("/api/status", () => Results.Ok(new
{
    system = "Smart-X",
    status = "Online",
    message = "Smart-X API is running successfully."
}));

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

// Demonstrates TelemetryPacket<T> with float, int, and bool.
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
    SensorService sensorService,
    CommandProcessingService commandService,
    NetworkGraphService networkGraphService) =>
{
    try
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

        // Register the sensor in the existing sensor collection.
        var registeredSensor = sensorService.RegisterSensor(sensor);

        // Register the device with the Part 2 command service.
        commandService.RegisterDevice(registeredSensor);

        // Create the corresponding Part 3 network node.
        var networkNode = new NetworkNode
        {
            NodeId = $"SENSOR-{registeredSensor.Id}",
            Name = registeredSensor.Name,
            SensorId = registeredSensor.Id,
            MacAddress = registeredSensor.MacAddress,
            NodeType = "Sensor",
            Status = registeredSensor.Status,
            Location = registeredSensor.Location,
            LastSeen = registeredSensor.LastSeen
        };

        // Add the new sensor to the existing wireless mesh.
        networkGraphService.AddSensorToMesh(networkNode);

        return Results.Created(
            $"/api/sensors/{registeredSensor.Id}",
            new
            {
                message = "Sensor registered successfully and added to the Smart-X mesh.",
                sensor = registeredSensor,
                networkNode
            });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Sensor registration failed.",
            detail: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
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

app.MapPost("/api/telemetry/queue", (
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

    var queuedReading = telemetryService.EnqueueReading(reading);

    return Results.Accepted(
        "/api/telemetry/queue",
        new
        {
            message = "Telemetry reading added to the FIFO queue.",
            queuedReading,
            queueCount = telemetryService.GetIncomingQueueCount()
        });
});

app.MapGet("/api/telemetry/queue", (
    TelemetryService telemetryService) =>
{
    return Results.Ok(telemetryService.GetIncomingQueue());
});

app.MapGet("/api/telemetry/queue/count", (
    TelemetryService telemetryService) =>
{
    return Results.Ok(new
    {
        count = telemetryService.GetIncomingQueueCount()
    });
});

app.MapPost("/api/telemetry/queue/process-next", (
    TelemetryService telemetryService) =>
{
    var processedReading = telemetryService.ProcessNextReading();

    if (processedReading is null)
    {
        return Results.NoContent();
    }

    return Results.Ok(new
    {
        message = "Oldest telemetry reading processed successfully.",
        processedReading,
        remainingQueueCount = telemetryService.GetIncomingQueueCount()
    });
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


app.MapGet("/api/telemetry/array/to-collection", (
    TelemetryArrayService arrayService) =>
{
    var rawArray = TelemetryData.Readings
        .ToList()
        .ToArray();

    var optimizedCollection =
        arrayService.ConvertRawArrayToCollection(rawArray);

    return Results.Ok(new
    {
        sourceArraySize = rawArray.Length,
        optimizedCollectionCount = optimizedCollection.Count,
        readings = optimizedCollection.ToList()
    });
});

app.MapGet("/api/deployment/hierarchy", (
    DeploymentService deploymentService) =>
{
    var hierarchy = deploymentService.BuildDeploymentHierarchy();
    return Results.Ok(hierarchy);
});

app.MapPost("/api/attachments", async (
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
        var result = await attachmentService
            .SaveAttachmentAsync(sensorId, file);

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

app.MapGet("/api/sensors/{sensorId}/attachments", (
    int sensorId,
    AttachmentService attachmentService) =>
{
    return Results.Ok(
        attachmentService.GetAttachmentsForSensor(sensorId));
});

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

// Submit commands for a registered sensor.
app.MapPost("/api/commands", (
    DeviceCommand command,
    CommandProcessingService commandService,
    SensorService sensorService) =>
{
    var sensor = sensorService.GetSensorById(command.SensorId);

    if (sensor is null)
    {
        return Results.NotFound(new
        {
            message = $"Sensor with ID {command.SensorId} was not found."
        });
    }

    if (string.IsNullOrWhiteSpace(command.CommandType) ||
        string.IsNullOrWhiteSpace(command.Value))
    {
        return Results.BadRequest(new
        {
            message = "CommandType and Value are required."
        });
    }


    commandService.RegisterDevice(sensor);

    command.DeviceName = sensor.Name;
    command.MacAddress = sensor.MacAddress;

    var isCritical = command.CommandType.Equals(
        "EmergencyStop",
        StringComparison.OrdinalIgnoreCase);

    var submittedCommand = commandService.SubmitCommand(
        command,
        isCritical);

    return Results.Created(
        $"/api/commands/{submittedCommand.Id}",
        submittedCommand);
});

app.MapGet("/api/commands/pending", (
    CommandProcessingService commandService) =>
{
    return Results.Ok(commandService.GetPendingCommands());
});

app.MapPost("/api/commands/process-next", (
    CommandProcessingService commandService) =>
{
    var command = commandService.ProcessNextCommand();

    if (command is null)
    {
        return Results.NoContent();
    }

    return Results.Ok(command);
});

app.MapGet("/api/commands/history", (
    CommandProcessingService commandService) =>
{
    return Results.Ok(commandService.GetCommandHistory());
});

app.MapPost("/api/commands/undo", (
    CommandProcessingService commandService) =>
{
    var command = commandService.UndoLastCommand();

    if (command is null)
    {
        return Results.BadRequest(new
        {
            message = "There is no command available to undo."
        });
    }

    return Results.Ok(command);
});

app.MapGet("/api/commands/pending/count", (
    CommandProcessingService commandService) =>
{
    return Results.Ok(new
    {
        count = commandService.GetPendingCommandCount()
    });
});

app.MapGet("/api/commands/device/{macAddress}", (
    string macAddress,
    CommandProcessingService commandService) =>
{
    var command = commandService.GetDeviceByMacAddress(macAddress);

    if (command is null)
    {
        return Results.NotFound(new
        {
            message = "No processed command was found for this device."
        });
    }

    return Results.Ok(command);
});

app.MapGet("/api/commands/errors", (
    CommandProcessingService commandService) =>
{
    return Results.Ok(commandService.GetActiveErrors());
});

app.MapPost("/api/commands/errors", (
    string error,
    CommandProcessingService commandService) =>
{
    if (string.IsNullOrWhiteSpace(error))
    {
        return Results.BadRequest(new
        {
            message = "An error description is required."
        });
    }

    var added = commandService.AddActiveError(error);

    return Results.Ok(new
    {
        message = added
            ? "Active error recorded."
            : "This active error already exists.",
        added
    });
});

app.MapDelete("/api/commands/errors", (
    string error,
    CommandProcessingService commandService) =>
{
    var removed = commandService.ResolveActiveError(error);

    return Results.Ok(new
    {
        message = removed
            ? "Active error resolved."
            : "The active error was not found.",
        removed
    });
});

app.MapPost("/api/commands/telemetry-history", (
    TelemetryReading reading,
    CommandProcessingService commandService) =>
{
    if (reading.SensorId <= 0)
    {
        return Results.BadRequest(new
        {
            message = "A valid sensor ID is required."
        });
    }

    reading.Timestamp = DateTime.UtcNow;

    commandService.StoreTelemetry(reading);

    return Results.Created(
        "/api/commands/telemetry-history",
        new
        {
            message = "Telemetry stored successfully.",
            reading
        });
});

app.MapGet("/api/commands/telemetry-history", (
    CommandProcessingService commandService) =>
{
    return Results.Ok(commandService.GetTelemetryHistory());
});

app.MapGet("/api/predictive-actions", (
    PredictiveActionService predictiveActionService) =>
{
    var actions = predictiveActionService.GenerateActions();

    return Results.Ok(new
    {
        generatedAt = DateTime.UtcNow,
        totalActions = actions.Count,
        actions
    });
});

app.Run();
