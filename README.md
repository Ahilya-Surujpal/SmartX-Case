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
