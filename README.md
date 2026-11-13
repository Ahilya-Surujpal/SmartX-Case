# Smart-X IoT Monitoring, Data Ingestion and Mesh Routing Platform

## PROG7312 Programming Project of Evidence (Parts 1, 2 and 3)

Smart-X is an IoT monitoring and management platform developed for PROG7312. The application simulates a distributed Internet of Things (IoT) environment in which sensors transmit telemetry to a central gateway for monitoring, processing and analysis.

The system consists of a **.NET 10 ASP.NET Core Minimal API backend** and a **React frontend built with Vite**.

The project was developed incrementally across three assessment parts:

- **Part 1:** Sensor Data Ingestion and Validation.
- **Part 2:** Real-Time Command Stream and Predictive Actions.
- **Part 3:** Network Topology, Historical Telemetry Queries and Mesh Routing.

The application uses in-memory data structures to demonstrate the required algorithms and processing techniques without relying on an external database.

---

## Project Structure

```text
SmartX/
├── SmartX.Api/
│   ├── Data/
│   │   ├── Part 2/
│   │   ├── Part 3/
│   │   └── Services/
│   ├── Models/
│   ├── Validators/
│   ├── Program.cs
│   └── SmartX.Api.csproj
│
├── smartx-client/
│   ├── src/
│   │   ├── pages/
│   │   ├── App.jsx
│   │   └── App.css
│   ├── package.json
│   └── package-lock.json
│
└── Documentation/
    ├── Part 1 Research Report
    ├── Postman Testing Evidence
    └── Supporting Documentation
```

---

## Technologies Used

| Technology | Purpose |
|---|---|
| .NET 10 | Backend application framework |
| ASP.NET Core Minimal API | REST API development |
| C# | Backend logic and algorithms |
| React | Frontend user interface |
| Vite | Frontend development server and build tool |
| JavaScript | Frontend functionality |
| HTML and CSS | Interface structure and styling |
| Postman | API endpoint testing |
| Git and GitHub | Version control and source code management |
| Visual Studio 2022 | Backend development environment |

---

## System Architecture

Smart-X uses a client-server architecture.

The React frontend communicates with the ASP.NET Core backend through HTTP requests. The backend processes sensor information, manages telemetry and commands, performs algorithmic operations and returns responses to the frontend.

**Main components:**

1. React frontend dashboard.
2. ASP.NET Core Minimal API.
3. Sensor and telemetry services.
4. Part 2 command processing and predictive action services.
5. Part 3 AVL historical telemetry service.
6. Network graph, traversal and routing services.

### Application Modules

| Module | Functionality |
|---|---|
| Part 1: Sensor Data Ingestion | Sensor registration, telemetry processing, validation and attachments |
| Part 2: Command Stream | Queue management, command prioritisation, command history and predictive actions |
| Part 3: Network Topology | Historical telemetry queries, network traversal and minimum spanning tree routing |

---

# Part 1: Sensor Data Ingestion and Validation

Part 1 established the foundation of the Smart-X application.

### Main Functionality

- Register and retrieve IoT sensors.
- Identify devices using MAC addresses.
- Store sensor locations and categories.
- Receive and retrieve telemetry readings.
- Validate sensor information and telemetry data.
- Upload and retrieve sensor attachments.
- Display context-aware telemetry feedback.
- Monitor sensor statuses through the dashboard.

### C# Programming Concepts

The implementation demonstrates the following concepts:

| Concept | Implementation |
|---|---|
| Generics | `TelemetryPacket<T>` |
| Operator Overloading | `PowerReading` |
| Advanced Arrays | Multidimensional and jagged arrays |
| Recursion | Deployment hierarchy traversal |
| Custom Collections | Telemetry collection management |

### Context-Aware Feedback

The dashboard provides feedback based on telemetry conditions, including high humidity, high power consumption and inactive irrigation valves.

---

# Part 2: Real-Time Command Stream and Predictive Actions

Part 2 extended the platform by introducing advanced data structures for telemetry processing, command management and predictive monitoring.

### Telemetry Queue Management

- Uses FIFO queues to manage incoming normal telemetry readings.
- Processes readings in their arrival order.
- Handles critical telemetry readings separately.
- Tracks queued and processed readings.
- Displays telemetry queue information through the dashboard.

### Command Stream and History

- Uses queues for normal device commands.
- Uses priority queues to prioritise critical commands.
- Uses stacks to maintain command history and support undo functionality.
- Records command activity and execution status.
- Uses dictionaries for efficient device lookups.

### Predictive Actions and Alerts

- Identifies critical telemetry conditions.
- Detects unusually high power consumption.
- Prevents duplicate active alerts for ongoing issues.
- Generates recommendations based on detected conditions.
- Displays active alerts and predictive insights through the dashboard.

### Data Structures Used

| Data Structure | Purpose |
|---|---|
| `Queue<T>` | First-in, first-out processing |
| `PriorityQueue<TElement, TPriority>` | Critical command prioritisation |
| `Stack<T>` | Command history and undo operations |
| `Dictionary<TKey, TValue>` | Key-based device and command lookups |
| `SortedDictionary<TKey, TValue>` | Ordered telemetry history |
| `HashSet<T>` | Unique error and identifier tracking |

---

# Part 3: Network Topology and Mesh Routing

Part 3 extends Smart-X by introducing tree-based historical telemetry indexing and graph-based network routing.

The network is represented as a simulated wireless mesh containing sensor devices and a central gateway.

## 1. AVL Tree: Historical Telemetry Queries

The application uses an **AVL Tree** to index historical telemetry readings by timestamp.

An AVL Tree is a self-balancing binary search tree. It maintains balance through rotations when new readings are inserted.

### Implementation

The `TelemetryAvlTreeService` provides:

- Timestamp-based telemetry indexing.
- Automatic balancing through AVL rotations.
- Handling of readings with duplicate timestamps.
- Historical queries between specified start and end times.
- Optional filtering by sensor ID.
- Reading count retrieval.

The implementation supports the four AVL rotation cases:

- Left-Left (LL).
- Right-Right (RR).
- Left-Right (LR).
- Right-Left (RL).

### Historical Query API

```http
GET /api/telemetry/history
```

Example:

```http
GET /api/telemetry/history?startTime=2026-11-13T07:30:00Z&endTime=2026-11-13T07:35:00Z&sensorId=1
```

The endpoint returns readings within the requested timestamp range and can optionally filter results by sensor ID.

Additional endpoint:

```http
GET /api/telemetry/history/count
```

This returns the total number of readings indexed in the AVL Tree.

## 2. Weighted Graph: Network Topology

The Smart-X wireless mesh is represented using a weighted, undirected graph.

Each vertex represents a sensor or the central gateway. Each edge represents a wireless connection between two devices.

### Graph Components

**NetworkNode**

Represents a sensor or gateway and stores:

- Unique node identifier.
- Sensor ID, where applicable.
- Device name.
- MAC address.
- Node type.
- Operational status.
- Location.
- Last-seen timestamp.

**NetworkConnection**

Represents a wireless connection and stores:

- Connection identifier.
- Source and destination node identifiers.
- Simulated energy cost.
- Connection status.
- Signal strength.
- Last-updated timestamp.

### Weighted Adjacency List

The `NetworkGraphService` manages the graph using dictionaries and adjacency lists.

This allows the application to retrieve connected devices and their associated wireless links.

Connection weights represent simulated transmission energy costs. Lower weights represent less expensive transmission links.

The graph supports multiple alternative connections, allowing the application to model a mesh rather than a simple star network.

## 3. Breadth-First Search (BFS)

The `NetworkTraversalService` implements Breadth-First Search to identify devices reachable from a selected starting node.

BFS uses a queue and a visited set to traverse connected nodes level by level.

### Functionality

- Identifies reachable network devices.
- Determines which sensors are disconnected from the gateway.
- Excludes offline devices from operational traversal.
- Identifies network connectivity from a selected starting node.

API endpoint:

```http
GET /api/network/traversal/{startNodeId}
```

Example:

```http
GET /api/network/traversal/GATEWAY-01
```

Disconnected-node endpoint:

```http
GET /api/network/disconnected/{startNodeId}
```

## 4. Prim's Minimum Spanning Tree (MST)

The `NetworkRoutingService` implements Prim's Minimum Spanning Tree algorithm.

The algorithm calculates a minimum-cost spanning structure connecting the operational nodes reachable from the selected starting node.

A `PriorityQueue<TElement, TPriority>` is used as a min-heap to select the lowest-cost available connection.

### Functionality

- Selects connections with the lowest simulated energy costs.
- Builds a minimum spanning tree for the reachable operational network.
- Excludes offline devices from routing.
- Calculates the total energy cost of the selected connections.
- Returns the selected routes and their connection information.

API endpoint:

```http
GET /api/network/mst/{startNodeId}
```

Example:

```http
GET /api/network/mst/GATEWAY-01
```

**Note:** A minimum spanning tree minimises the total cost of connecting all reachable operational nodes. It does not calculate the shortest path between every possible pair of devices.

## 5. Dynamic Sensor Registration

Newly registered sensors can be added to the existing mesh network.

The application creates a corresponding network node and establishes simulated wireless connections to the gateway and available operational sensors.

This allows the network topology to expand without manually recreating the graph.

---

# API Endpoints

The following Part 3 endpoints are available:

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/telemetry/history` | Retrieve historical readings within a timestamp range |
| GET | `/api/telemetry/history/count` | Retrieve the AVL indexed reading count |
| GET | `/api/network/nodes` | Retrieve network nodes |
| GET | `/api/network/connections` | Retrieve network connections |
| GET | `/api/network/traversal/{startNodeId}` | Perform BFS traversal |
| GET | `/api/network/disconnected/{startNodeId}` | Retrieve disconnected nodes |
| GET | `/api/network/mst/{startNodeId}` | Calculate Prim's minimum spanning tree |

Other existing Part 1 and Part 2 endpoints support sensor registration, telemetry ingestion, command processing, attachments and predictive actions.

---

# Installation and Setup Instructions

## Requirements

Install the following before running the application:

- .NET 10 SDK.
- Node.js and npm.
- Visual Studio 2022 or another compatible development environment.
- Git.
- A modern web browser.

## 1. Clone the Repository

Open PowerShell or a terminal and run:

```powershell
git clone <YOUR-GITHUB-REPOSITORY-URL>
```

Navigate into the project directory:

```powershell
cd SmartX
```

## 2. Restore Backend Dependencies

From the project root, run:

```powershell
dotnet restore .\SmartX.Api\SmartX.Api.csproj
```

## 3. Build the Backend

Compile the API project:

```powershell
dotnet build .\SmartX.Api\SmartX.Api.csproj
```

Ensure the build completes successfully before continuing.

## 4. Start the Backend API

Run:

```powershell
dotnet run --project .\SmartX.Api\SmartX.Api.csproj
```

The backend API is configured to run at:

```text
http://localhost:5126
```

Keep the backend terminal open while using the application.

## 5. Install Frontend Dependencies

Open a second terminal and navigate to the frontend directory:

```powershell
cd smartx-client
```

Install the required npm packages:

```powershell
npm install
```

## 6. Start the React Frontend

Run:

```powershell
npm run dev
```

Vite will display the frontend development URL in the terminal, usually:

```text
http://localhost:5173
```

Open the displayed URL in a browser.

**Important:** Keep both the backend API and frontend development server running while using Smart-X.

---

# Testing Instructions

The backend endpoints can be tested using Postman or another HTTP client.

## Part 1 Testing

Test sensor registration, telemetry ingestion, sensor retrieval, validation and file attachment functionality.

## Part 2 Testing

Test the following:

1. Submit normal telemetry readings.
2. Retrieve the telemetry queue.
3. Process queued readings.
4. Submit critical power readings.
5. Inspect active alerts and predictive recommendations.
6. Submit normal and critical device commands.
7. Review command history and undo functionality.
8. Test device lookups and telemetry history.

## Part 3 Testing

### Historical Telemetry

Submit a telemetry reading using:

```http
POST /api/telemetry
```

Example JSON body:

```json
{
  "sensorId": 1,
  "sensorName": "Hydroponic-Temp-A01",
  "value": 24.6,
  "dataType": "Temperature",
  "unit": "°C",
  "timestamp": "2026-11-13T07:00:00Z"
}
```

Check the indexed reading count:

```http
GET /api/telemetry/history/count
```

Retrieve the reading using the historical query endpoint.

### Network Topology

Test the following endpoints:

```http
GET /api/network/nodes
```

```http
GET /api/network/connections
```

### BFS Traversal

```http
GET /api/network/traversal/GATEWAY-01
```

### Disconnected Devices

```http
GET /api/network/disconnected/GATEWAY-01
```

### Prim's Minimum Spanning Tree

```http
GET /api/network/mst/GATEWAY-01
```

### Dynamic Sensor Registration

Register a new sensor through the sensor registration endpoint and verify that it appears in the network node and connection responses.

---

# Important Implementation Notes

- Smart-X is a simulated IoT environment. Commands do not directly control physical hardware.
- The application currently uses in-memory data structures rather than a persistent database.
- Telemetry readings, network nodes and command information are reset when the backend application restarts.
- Historical readings are indexed when they are saved to the telemetry service. Queued readings must be processed before they enter the historical index.
- Network energy costs are simulated values used to demonstrate weighted graph routing.
- The Prim MST is calculated for the operational nodes reachable from the selected starting node.

---

# Demonstration Videos

### Part 1 Demonstration

[Watch the Smart-X Part 1 Demonstration](https://youtu.be/5Pl5qHdK92s)

### Part 2 Demonstration

[Watch the Smart-X Part 2 Demonstration](https://youtu.be/5dGm7DlJEy0)

### Part 3 Demonstration

The Part 3 demonstration will showcase the AVL historical telemetry queries, network topology dashboard, BFS connectivity traversal, Prim's minimum spanning tree and dynamic sensor registration.

---

# Repository

The complete Smart-X source code, including the .NET backend, React frontend and supporting documentation, is maintained in the project's GitHub repository.

The repository contains the development history and commits made throughout Parts 1, 2 and 3.

---

# Conclusion

Smart-X demonstrates the development of an integrated IoT monitoring platform using .NET 10, C#, React and advanced data structures.

Across the three assessment parts, the application progresses from sensor data ingestion and validation to command processing, predictive monitoring, historical telemetry indexing and wireless mesh network routing.

The final implementation combines these modules into a single application, demonstrating the use of data structures and algorithms in a simulated IoT monitoring environment.
