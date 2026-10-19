# Smart-X IoT Data Ingestion & Validation Gateway

## PROG7312 Part 1

Smart-X is an IoT monitoring and data ingestion system developed for PROG7312 Part 1. The application consists of a .NET 10 Web API backend and a React frontend dashboard.

The system simulates telemetry from distributed IoT sensors and allows users to register sensors, view telemetry, receive context-aware feedback, and attach files to sensor profiles.

## Project Structure

```text
SmartX/
├── SmartX.Api/
├── smartx-client/
└── Documentation/
```

## Technologies Used

* .NET 10
* ASP.NET Core Minimal API
* C#
* React
* Vite
* JavaScript
* HTML and CSS
* GitHub

## SmartX.Api

The backend API is developed using ASP.NET Core Minimal APIs and .NET 10.

It provides functionality for:

* Sensor registration and retrieval
* Sensor validation
* Telemetry ingestion and retrieval
* Generic telemetry packets
* Power aggregation using operator overloading
* Multidimensional and jagged array processing
* Recursive deployment hierarchy traversal
* Custom telemetry collection management
* Sensor file attachments
* Context-aware telemetry processing

## smartx-client

The frontend dashboard is developed using React and Vite.

It communicates with the Smart-X API to:

* Display system status
* Display registered sensors
* Register new sensors
* Display latest telemetry
* Display context-aware system insights
* Upload and retrieve sensor attachments
* Provide a responsive monitoring interface

## Documentation

The `Documentation` folder contains supporting documentation and evidence for the Part 1 assessment, including the research report and UI evidence.

## Requirements

Before running the project, make sure the following are installed:

* .NET 10 SDK
* Node.js and npm
* Visual Studio 2022 or another compatible .NET development environment
* A modern web browser

## Running the Backend API

1. Open the `SmartX.Api` folder.

2. Restore the .NET dependencies:

```bash
dotnet restore
```

3. Build the project:

```bash
dotnet build
```

4. Start the API:

```bash
dotnet run
```

The Smart-X API runs locally at:

```text
http://localhost:5126
```

## Running the React Client

1. Open a terminal in the `smartx-client` folder.

2. Install the required dependencies:

```bash
npm install
```

3. Start the React development server:

```bash
npm run dev
```

The Smart-X dashboard runs locally at:

```text
http://localhost:5173
```

## Part 1 Functionality

The implemented Part 1 functionality includes:

### Sensor Data Ingestion and Telemetry

* Sensor registration
* MAC address / device identification
* Deployment location
* Sensor category selection
* Telemetry ingestion and retrieval
* Sensor status monitoring

### C# Programming Concepts

* Generics using `TelemetryPacket<T>`
* Operator overloading using `PowerReading`
* Multidimensional arrays
* Jagged arrays
* Recursive deployment hierarchy traversal
* Custom telemetry collection

### File Attachments

Configuration files, deployment photos and hardware logs can be uploaded and associated with individual sensor profiles.

### Context-Aware Feedback

The dashboard provides feedback based on telemetry conditions, including high humidity, high power consumption and inactive irrigation valves.

### Responsive UI

The dashboard adapts to smaller screen sizes while keeping important monitoring information accessible.

## Demonstration Video

The completed PROG7312 Part 1 demonstration is available on YouTube:

[Watch the Smart-X Part 1 Demonstration](https://youtu.be/5Pl5qHdK92s?si=7ggmcgIv43eRCPQH)

## Repository

This repository contains the complete Smart-X Part 1 source code, React client, documentation and supporting project files.

## PROG7312 Part 2

Part 2 extends the Smart-X IoT monitoring platform with telemetry queue management, command processing, critical command prioritisation, command history and predictive actions. The implementation uses C# data structures to manage sensor readings and device commands without relying on an external database.

### Part 2 Functionality

#### Telemetry Queue Management

- Manages incoming sensor readings using a first-in, first-out queue.
- Processes normal telemetry readings in their arrival order.
- Handles critical readings separately to support urgent alert handling.
- Tracks queued readings and processed telemetry.
- Displays queue information and recorded readings through the React dashboard.

#### Command Stream and History

- Manages normal device commands using a queue.
- Prioritises critical commands using a priority queue.
- Records command activity and supports undo functionality.
- Tracks device commands and their execution status.
- Provides command history for reviewing previous activity.

#### Active Alerts and Predictive Actions

- Identifies critical telemetry conditions, including unusually high power consumption.
- Prevents duplicate active alerts for the same ongoing issue.
- Generates recommendations based on sensor readings and detected conditions.
- Displays active alerts and predictive insights through the dashboard.

#### Dashboard Search and Filtering

- Provides dashboard controls to help users find relevant command entries.
- Supports filtering command information according to the available filter options.
- Organises command information to improve monitoring and review.

### Data Structures Used

The Part 2 implementation uses the following C# data structures:

| Data structure | Purpose |
|---|---|
| `Queue<T>` | Maintains normal telemetry readings or commands in first-in, first-out order. |
| `PriorityQueue<TElement, TPriority>` | Gives critical commands priority over normal queued commands. |
| `Stack<T>` | Maintains command history to support undo functionality. |
| `Dictionary<TKey, TValue>` | Provides keyed lookups for devices and their associated command information. |
| `SortedDictionary<TKey, TValue>` | Organises telemetry history by timestamp. |
| `HashSet<T>` | Tracks unique active errors and disconnected-node identifiers. |

These structures support efficient processing, lookup, prioritisation, history management and duplicate detection within the Smart-X application.

### Part 2 Backend API Testing

The backend is tested using Postman to verify that API requests reach the Smart-X API and that the relevant endpoints return responses.

The Postman collection will be included in the repository as supporting evidence of the backend API testing performed for Part 2.

Testing covers the relevant telemetry, command-processing and predictive-action functionality implemented in the API.

### Part 2 Demonstration

The Part 2 demonstration presents the Smart-X dashboard, telemetry queue, command stream, active alerts, predictive recommendations and relevant backend implementation.

The demonstration video link: https://youtu.be/5dGm7DlJEy0?si=GvN9s_qyygw9SG6S 

## Part 2 Testing Instructions

### 1. Start the Application

Start the Smart-X backend API and React frontend using the setup instructions above. Ensure the API is running at `http://localhost:5126` and use the frontend development URL printed by Vite.

### 2. Test the Telemetry Queue

1. Submit a normal telemetry reading through the frontend or the relevant API endpoint.
2. Retrieve the telemetry queue and confirm that the reading is waiting to be processed.
3. Check the queue count.
4. Process the next reading and confirm that it is removed from the pending queue and recorded as processed.

### 3. Test Critical Alert Handling

1. Submit a power reading of `5200 W` for the registered power sensor, using the request format supported by the API.
2. Check the Active Alerts section for the high power consumption alert.
3. Check the command history for the associated critical command.
4. Submit the same critical reading again and check that duplicate active alerts are not created.

### 4. Test Command Processing and History

1. Submit a normal device command through the command stream interface.
2. Submit a critical command and inspect the command processing results.
3. Review the command history to verify command details, status and timestamps.
4. Use the undo control and verify the resulting command status.

### 5. Test Device Lookups and Telemetry History

Use the relevant API endpoints to retrieve a device's latest command using its MAC address and inspect timestamp-organised telemetry history.

### 6. Test Predictive Actions

Send a high power reading and request the predictive actions endpoint. Verify that the response contains the generated recommendation, including its severity, observed value and suggested action.

### 7. Postman API Tests

The exported Postman collection is provided in the repository under the documentation folder. Use it to execute the included API requests and inspect their responses.

Note: The application simulates IoT devices and commands. Commands do not directly control physical hardware.
