Smart-X IoT Monitoring, Data Ingestion and Mesh Routing Platform
PROG7312 Programming Project of Evidence (Parts 1, 2 and 3)
Smart-X is a simulated Internet of Things (IoT) monitoring and management platform developed for PROG7312. It represents a distributed environment in which sensor devices produce telemetry that is received, validated, processed and analysed by a central application.

The solution consists of a .NET 10 ASP.NET Core Minimal API backend and a React 19 frontend powered by Vite 8. It was developed incrementally across three assessment parts:
- Part 1: Sensor Data Ingestion and Validation.
- Part 2: Real-Time Command Stream and Predictive Actions.
- Part 3: Network Topology, Historical Telemetry Queries and Mesh Routing.
The project demonstrates object-oriented programming, validation, collections, tree structures, graph algorithms, telemetry processing and frontend/backend integration. The current implementation uses in-memory data structures rather than a persistent database.
Contents
- Project Structure
- Technologies Used
- System Architecture and Data Flow
- Part 1: Sensor Data Ingestion and Validation
- Part 2: Real-Time Command Stream and Predictive Actions
- Part 3: Network Topology and Mesh Routing
  - AVL Tree and Historical Telemetry
  - Weighted Graph and Adjacency List
  - Breadth-First Search
  - Prim's Minimum Spanning Tree and Min-Heap
  - Dynamic Sensor Registration
- Part 3 API Reference
- Installation and Setup
- Testing with Postman
- Implementation Notes and Limitations
- Demonstration Videos
- Documentation and Repository
Project Structure
The following structure highlights the main source files relevant to the application. Some supporting files and assets have been omitted for readability.
SmartX/
├── SmartX.Api/
│   ├── Data/
│   │   ├── Part 2/
│   │   │   ├── CommandProcessingService.cs
│   │   │   └── PredictiveActionService.cs
│   │   ├── Part 3/
│   │   │   ├── NetworkRoutingService.cs
│   │   │   ├── NetworkTopologySeeder.cs
│   │   │   ├── NetworkTraversalService.cs
│   │   │   ├── Part3ServiceExtensions.cs
│   │   │   └── TelemetryAvlTreeService.cs
│   │   └── Services/
│   │       ├── SensorService.cs
│   │       └── TelemetryService.cs
│   ├── Models/
│   │   ├── NetworkConnection.cs
│   │   ├── NetworkNode.cs
│   │   ├── Sensor.cs
│   │   └── TelemetryReading.cs
│   ├── Part 3/
│   │   └── NetworkGraphService.cs
│   ├── Validators/
│   ├── Program.cs
│   └── SmartX.Api.csproj
│
├── smartx-client/
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   │   └── NetworkTopology.jsx
│   │   ├── App.jsx
│   │   ├── App.css
│   │   └── main.jsx
│   ├── package.json
│   └── package-lock.json
│
├── Documentation/
│   ├── UI-Evidence/
│   └── ST10285098-PROG7312-RESEARCH REPORT.pdf
│
├── SmartX Part 2 - PROG7312.postman_collection.json
└── README.md
Part 3 source locations: NetworkGraphService.cs is located in SmartX.Api/Part 3/. The AVL, traversal, routing, seeder and endpoint extension classes are located in SmartX.Api/Data/Part 3/.
Technologies Used
Technology	Purpose
.NET 10	Backend application runtime and framework
ASP.NET Core Minimal API	HTTP API endpoints
C#	Backend services, models and algorithms
React 19	Component-based frontend interface
Vite 8	Frontend development server and build tooling
JavaScript	Frontend state and API integration
HTML and CSS	Interface structure and styling
Postman	HTTP API testing
Git and GitHub	Source control and project history
Visual Studio 2022	Backend development environment


The backend project targets net10.0. The frontend dependencies and scripts are defined in smartx-client/package.json.
System Architecture and Data Flow
Smart-X follows a client-server architecture.
1. The user interacts with the React frontend.
2. The frontend sends HTTP requests to the ASP.NET Core Minimal API.
3. API endpoints validate input where required and call the relevant backend services.
4. Backend services manage sensors, telemetry, commands, historical readings and network information.
5. The API returns data to the frontend as HTTP responses.
6. React updates the dashboard using the returned information.
Main application components
Component	Responsibility
React frontend	Displays dashboards, forms, telemetry and network information
ASP.NET Core API	Exposes HTTP endpoints and connects frontend requests to backend services
Sensor services and models	Manage sensor registration and sensor information
Telemetry service	Saves, queues and retrieves telemetry readings
Part 2 command services	Process commands, maintain command history and generate predictive actions
AVL tree service	Indexes historical telemetry by timestamp
Network graph service	Stores network nodes and weighted wireless connections
Network traversal service	Uses BFS to identify reachable and disconnected nodes
Network routing service	Uses Prim's algorithm to calculate a minimum spanning tree
Network topology seeder	Creates the initial simulated gateway and sensor mesh


Part 3 service registration
Part 3 services are registered through AddPart3Services() in Part3ServiceExtensions.cs. The services are registered as singletons because the application uses in-memory state that must be shared between API requests during the running process. InitialisePart3Network() invokes the topology seeder when the application starts, and MapPart3Endpoints() maps the Part 3 HTTP endpoints.
Part 1: Sensor Data Ingestion and Validation
Part 1 established the foundation of Smart-X by introducing sensor registration, telemetry ingestion and validation.
Main functionality
- Register and retrieve IoT sensors.
- Identify devices using MAC addresses.
- Store sensor locations and categories.
- Receive and retrieve telemetry readings.
- Validate sensor information and telemetry data.
- Upload and retrieve sensor attachments.
- Display context-aware telemetry feedback.
- Monitor sensor statuses through the dashboard.
C# programming concepts
Concept	Project implementation
Generics	TelemetryPacket<T>
Operator overloading	PowerReading
Advanced arrays	Multidimensional and jagged arrays
Recursion	Deployment hierarchy traversal
Custom collections	Telemetry collection management


Context-aware feedback
The dashboard provides feedback based on telemetry conditions, including high humidity, high power consumption and inactive irrigation valves.
Part 2: Real-Time Command Stream and Predictive Actions
Part 2 extended Smart-X with data structures for telemetry processing, command management and predictive monitoring.
Telemetry queue management
- Uses FIFO queues to manage ordinary incoming telemetry readings.
- Processes queued readings in their arrival order.
- Handles critical telemetry readings separately so that they can trigger immediate processing.
- Tracks queued and processed readings.
- Displays telemetry queue information through the dashboard.
Command stream and history
- Uses queues for normal device commands.
- Uses priority queues to prioritise critical commands.
- Uses stacks to maintain command history and support undo functionality.
- Records command activity and execution status.
- Uses dictionaries for efficient device lookups.
Predictive actions and alerts
- Identifies critical telemetry conditions.
- Detects unusually high power consumption.
- Prevents duplicate active alerts for ongoing issues.
- Generates recommendations based on detected conditions.
- Displays active alerts and predictive insights through the dashboard.
Data structures used
Data structure	Purpose
Queue<T>	First-in, first-out processing
PriorityQueue<TElement, TPriority>	Critical command prioritisation
Stack<T>	Command history and undo operations
Dictionary<TKey, TValue>	Key-based device and command lookups
SortedDictionary<TKey, TValue>	Ordered key-based data storage
HashSet<T>	Unique identifier and membership tracking


Part 3: Network Topology and Mesh Routing
Part 3 adds timestamp-indexed historical telemetry and graph-based network management to the existing application. The simulated mesh consists of sensor devices and a separate central gateway.

The main Part 3 components are:
- An AVL tree for historical telemetry indexing and time-range retrieval.
- A weighted, undirected graph for the wireless mesh.
- Breadth-First Search (BFS) for network reachability.
- Prim's Minimum Spanning Tree (MST) algorithm for minimum-cost network connectivity.
- Dynamic sensor registration that adds new sensor nodes and wireless links to the graph.
1. AVL Tree and Historical Telemetry Queries
Purpose
The TelemetryAvlTreeService stores historical telemetry readings in an AVL tree ordered by timestamp.

An AVL tree is a self-balancing binary search tree. For each node, the heights of its left and right subtrees differ by no more than one. After insertion, the tree checks its balance factor and performs rotations when necessary.

In this implementation, each tree node contains:
- A timestamp used as the search key.
- A list of telemetry readings with that timestamp.
- The node height.
- References to its left and right child nodes.
Storing a list at each timestamp means that readings with identical timestamps can be retained without creating duplicate timestamp keys.
AVL insertion and balancing
The insertion method compares the incoming reading's timestamp with the current node. It recursively inserts into the left or right subtree. If the timestamp already exists, the reading is added to that node's reading list.

After insertion, the node height and balance factor are updated. The implementation handles all four AVL rotation cases.

The following excerpt shows the balance checks from TelemetryAvlTreeService.cs:
UpdateHeight(node);

int balance = GetBalance(node);

// Left-Left case.
if (balance > 1 && reading.Timestamp < node.Left!.Timestamp)
    return RotateRight(node);

// Right-Right case.
if (balance < -1 && reading.Timestamp > node.Right!.Timestamp)
    return RotateLeft(node);

// Left-Right case.
if (balance > 1 && reading.Timestamp > node.Left!.Timestamp)
{
    node.Left = RotateLeft(node.Left!);
    return RotateRight(node);
}

// Right-Left case.
if (balance < -1 && reading.Timestamp < node.Right!.Timestamp)
{
    node.Right = RotateRight(node.Right!);
    return RotateLeft(node);
}
The rotations preserve the binary-search ordering while restoring AVL balance. The four cases are:
Case	Correction
LL	Single right rotation
RR	Single left rotation
LR	Left rotation on the left child, followed by right rotation
RL	Right rotation on the right child, followed by left rotation


Historical range queries
The GetReadingsInRange() method accepts a start time, end time and optional sensor ID. The private QueryRange() method uses the timestamp ordering to avoid exploring subtrees that cannot contain readings within the requested interval.
private void QueryRange(
    AvlNode? node,
    DateTime startTime,
    DateTime endTime,
    List<TelemetryReading> results)
{
    if (node == null)
        return;

    if (startTime < node.Timestamp)
        QueryRange(node.Left, startTime, endTime, results);

    if (node.Timestamp >= startTime && node.Timestamp <= endTime)
        results.AddRange(node.Readings);

    if (endTime > node.Timestamp)
        QueryRange(node.Right, startTime, endTime, results);
}
After the timestamp range has been collected, the service optionally filters the returned readings by SensorId and orders the results by timestamp.

The range query therefore uses the tree's ordering to prune irrelevant branches. The optional sensor filter is applied to the readings collected within the requested time interval.
Complexity
Operation	Expected complexity
AVL insertion	O(log n)
Range reporting	O(log n + k) for a balanced tree, where k is the number of matching timestamp entries/readings reported
Reading count in this implementation	O(n), because the tree is recursively traversed


The exact work for a range query also depends on the number of readings stored at matching timestamps and the optional sensor filtering.
Telemetry integration
TelemetryService receives the TelemetryAvlTreeService through dependency injection. When a reading is saved, it is added to the existing telemetry collection and indexed in the AVL tree.

Ordinary readings submitted to the FIFO telemetry queue are indexed when they are processed and saved. Critical readings that are saved immediately are indexed during that save operation.
Historical telemetry endpoints
Method	Endpoint	Description
GET	/api/telemetry/history	Retrieves readings within a timestamp range, with optional sensor filtering
GET	/api/telemetry/history/count	Returns the number of readings indexed in the AVL tree


Example request:
GET /api/telemetry/history?startTime=2026-11-13T07:30:00Z&endTime=2026-11-13T07:35:00Z&sensorId=1
Example response shape:
{
  "startTime": "2026-11-13T07:30:00Z",
  "endTime": "2026-11-13T07:35:00Z",
  "sensorId": 1,
  "totalReadings": 1,
  "readings": [
    {
      "sensorId": 1,
      "value": 24.6,
      "dataType": "Temperature",
      "unit": "°C"
    }
  ]
}
The values above illustrate the response structure. Actual readings depend on the telemetry submitted during the current backend session.
2. Weighted Graph and Adjacency List
Purpose
The Smart-X wireless mesh is represented as a weighted, undirected graph.
- A vertex represents a network device, such as a sensor or the central gateway.
- An edge represents a wireless connection between two devices.
- An edge weight represents the simulated energy cost of using that connection.
The graph is undirected because a wireless connection is represented as a link between two nodes, rather than as a one-way relationship.
Network models
NetworkNode represents a sensor or gateway and includes its node ID, name, optional sensor ID, MAC address, node type, status, location and last-seen timestamp.

NetworkConnection represents a wireless link and includes its connection ID, source and destination node IDs, energy cost, active status, signal strength and last-updated timestamp.
Adjacency-list implementation
The NetworkGraphService maintains:
- A dictionary of nodes indexed by node ID.
- A dictionary of adjacency lists, where each node ID maps to its connected wireless links.
- A collection containing all network connections.
When a connection is added, it is stored in the central connection collection and in the adjacency lists of both endpoint nodes:
_connections.Add(connection);
_adjacencyList[connection.FromNodeId].Add(connection);
_adjacencyList[connection.ToNodeId].Add(connection);
Adding the same connection to both endpoint lists supports traversal from either node and reflects the undirected graph model.

The service validates connections before adding them. Both endpoint nodes must exist, a node cannot connect to itself, duplicate links are rejected, energy cost must be a valid non-negative number, and signal strength must be between 0 and 100.
Mesh network design
The initial topology is created by NetworkTopologySeeder. It adds the central gateway, imports the registered sensors and creates multiple wireless connections, including alternative links between sensors. This produces a mesh rather than a simple star topology.

The graph distinguishes between:
- All registered nodes, which remain available for network diagnostics.
- Active connections to operational neighbours, which are used by traversal and routing.
Offline nodes are excluded from operational traversal and MST routing.
3. Breadth-First Search (BFS)
Purpose
The NetworkTraversalService uses Breadth-First Search to identify all nodes reachable from a selected starting node, such as GATEWAY-01.

BFS explores the graph level by level. It first visits the starting node, then its immediate neighbours, followed by the next level of connected neighbours.
Data structures used
- Queue<string> stores node IDs waiting to be explored. FIFO ordering ensures nodes are processed in breadth-first order.
- HashSet<string> stores visited node IDs. This prevents repeated processing and avoids revisiting nodes when the graph contains cycles.
BFS implementation
The following excerpt shows the main traversal loop from NetworkTraversalService.cs:
var visited = new HashSet<string>();
var queue = new Queue<string>();
var reachableNodes = new List<NetworkNode>();

visited.Add(startNodeId);
queue.Enqueue(startNodeId);

while (queue.Count > 0)
{
    string currentNodeId = queue.Dequeue();

    var currentNode = _graphService.GetNode(currentNodeId);

    if (currentNode != null)
        reachableNodes.Add(currentNode);

    var neighbours = _graphService.GetNeighbours(currentNodeId);

    foreach (var neighbour in neighbours)
    {
        if (visited.Add(neighbour.NodeId))
        {
            queue.Enqueue(neighbour.NodeId);
        }
    }
}
The graph service supplies active operational neighbours. The traversal therefore excludes offline devices from the reachable-node result.
Disconnected-node detection
GetDisconnectedNodes() obtains the reachable nodes, creates a set of their IDs, and compares that set with all registered graph nodes. Any registered node that is not in the reachable set is returned as disconnected. This includes offline nodes and any other nodes that cannot be reached from the selected starting node.
Complexity
BFS has a time complexity of O(V + E) when using an adjacency-list graph, where V is the number of vertices and E is the number of edges. Each reachable vertex and its adjacency entries are processed during traversal.
BFS endpoints
Method	Endpoint	Description
GET	/api/network/traversal/{startNodeId}	Returns nodes reachable from the selected starting node
GET	/api/network/disconnected/{startNodeId}	Returns registered nodes not reachable from the selected starting node


Example:
GET /api/network/traversal/GATEWAY-01
4. Prim's Minimum Spanning Tree and Min-Heap
Purpose
The NetworkRoutingService implements Prim's Minimum Spanning Tree algorithm to calculate a minimum-cost spanning structure for the operational nodes reachable from a selected starting node.

A minimum spanning tree connects all vertices in a connected component without cycles while minimising the total sum of selected edge weights.

In Smart-X, the edge weights represent simulated transmission energy costs. The algorithm therefore demonstrates how the network can select a low-cost set of wireless links to connect the reachable operational devices.

A minimum spanning tree is not the same as a shortest path between every pair of devices. It minimises the total weight of the spanning connections.
Priority queue and min-heap
The implementation uses the .NET PriorityQueue<NetworkConnection, double> collection. The connection is the element and its energy cost is the priority. The priority queue removes the connection with the lowest priority value first, allowing the algorithm to consider the cheapest available edge.
Prim's implementation
The following excerpt shows the priority queue and the main selection loop from NetworkRoutingService.cs:
var minimumSpanningTree = new List<NetworkConnection>();
var visited = new HashSet<string>();

var priorityQueue =
    new PriorityQueue<NetworkConnection, double>();

visited.Add(startNodeId);

AddAvailableConnections(
    startNodeId,
    visited,
    priorityQueue);

while (priorityQueue.Count > 0)
{
    var connection = priorityQueue.Dequeue();

    string nextNodeId = visited.Contains(connection.FromNodeId)
        ? connection.ToNodeId
        : connection.FromNodeId;

    if (visited.Contains(nextNodeId))
        continue;

    visited.Add(nextNodeId);
    minimumSpanningTree.Add(connection);

    AddAvailableConnections(
        nextNodeId,
        visited,
        priorityQueue);
}
The AddAvailableConnections() method adds active links that lead to operational, unvisited nodes. Each connection is enqueued with its EnergyCost as the priority.

The algorithm starts with the selected node, repeatedly selects the lowest-cost eligible connection and adds the newly reached node to the visited set. Connections that would lead to an already visited node are skipped, preventing cycles.

Offline nodes are excluded from routing. If the starting node is offline, the service rejects the MST request.
Total energy cost
After the MST is calculated, CalculateTotalEnergyCost() sums the energy costs of the selected connections. The API returns the selected routes, route count and total energy cost.
Complexity
With an adjacency-list graph and a priority queue, Prim's algorithm is commonly described as O(E log V) for a connected graph, where V is the number of vertices and E is the number of edges. The priority queue operations are responsible for the logarithmic factor.
MST endpoint
Method	Endpoint	Description
GET	/api/network/mst/{startNodeId}	Calculates the minimum spanning tree from the selected starting node


Example:
GET /api/network/mst/GATEWAY-01
5. Dynamic Sensor Registration and Mesh Expansion
Part 3 also integrates network management with the existing sensor registration endpoint.

When a new sensor is registered through POST /api/sensors, the backend:
1. Validates and registers the sensor through the sensor service.
2. Creates a corresponding NetworkNode.
3. Passes the node to NetworkGraphService.AddSensorToMesh().
4. Adds the new node to the graph.
5. Creates a gateway connection when the gateway exists.
6. Creates additional links to up to two existing operational sensors.
This updates the in-memory graph, allowing the frontend to retrieve and display the expanded network.

The frontend network dashboard retrieves nodes, connections, BFS results, disconnected nodes, MST results and the historical reading count from the API. The dashboard includes a refresh action to retrieve the latest network information.
Part 3 API Reference
The following endpoints are mapped by MapPart3Endpoints().
Method	Endpoint	Purpose
GET	/api/telemetry/history	Retrieve historical telemetry by start and end time, optionally filtered by sensor ID
GET	/api/telemetry/history/count	Retrieve the number of AVL-indexed readings
GET	/api/network/nodes	Retrieve all registered network nodes
GET	/api/network/connections	Retrieve all wireless connections and connection counts
GET	/api/network/traversal/{startNodeId}	Run BFS from the specified node
GET	/api/network/disconnected/{startNodeId}	Identify nodes not reachable from the specified node
GET	/api/network/mst/{startNodeId}	Calculate Prim's minimum spanning tree


Historical telemetry query parameters
Parameter	Type	Required	Description
startTime	DateTime	Yes	Beginning of the requested time range
endTime	DateTime	Yes	End of the requested time range
sensorId	Integer	No	Restricts results to the specified sensor


The API rejects a request when startTime is later than endTime.
Other application endpoints
The existing Part 1 and Part 2 endpoints remain available for sensor registration, telemetry ingestion, telemetry queue processing, attachments, commands, command history and predictive actions. Their routes are defined in Program.cs.
Installation and Setup
Prerequisites
Install the following:
- .NET 10 SDK.
- Node.js and npm.
- Git.
- Visual Studio 2022 or another compatible development environment.
- A modern web browser.
- Postman (recommended for API testing).
1. Clone the repository
Open PowerShell or a terminal:
git clone https://github.com/EMKNDN/emkndn-prog7312-g2-2026-prog7312-poe-st1028509.git
Navigate into the cloned project:
cd emkndn-prog7312-g2-2026-prog7312-poe-st1028509
2. Restore backend dependencies
From the project root:
dotnet restore .\SmartX.Api\SmartX.Api.csproj
3. Build the backend
dotnet build .\SmartX.Api\SmartX.Api.csproj
Resolve any build errors before starting the application.
4. Start the backend API
dotnet run --project .\SmartX.Api\SmartX.Api.csproj
The backend is configured for local use at:
http://localhost:5126
Keep this terminal open while using the frontend.
5. Install frontend dependencies
Open a second terminal and navigate to the frontend directory:
cd smartx-client
Install the packages:
npm install
6. Start the React frontend
npm run dev
Open the frontend in a browser:
http://localhost:5173
Keep both the backend and frontend development servers running while testing the application.
Testing with Postman
Postman was used during development to test backend endpoints independently of the React interface. This makes it possible to inspect HTTP status codes, request validation and JSON responses without relying only on what is displayed in the browser.
General Postman setup
1. Open Postman.
2. Create a new HTTP request.
3. Select the required HTTP method.
4. Enter the local API URL.
5. For POST requests, select Body → raw → JSON and provide the request body.
6. Select Send.
7. Inspect the response status and JSON body.
Part 3 endpoint tests
Use the following GET requests while the backend is running:
GET http://localhost:5126/api/network/nodes
GET http://localhost:5126/api/network/connections
GET http://localhost:5126/api/network/traversal/GATEWAY-01
GET http://localhost:5126/api/network/disconnected/GATEWAY-01
GET http://localhost:5126/api/network/mst/GATEWAY-01
GET http://localhost:5126/api/telemetry/history/count
For a historical range query, provide the start and end timestamps and, optionally, a sensor ID:
GET http://localhost:5126/api/telemetry/history?startTime=2026-11-13T07:30:00Z&endTime=2026-11-13T07:35:00Z&sensorId=1
Dynamic sensor registration test
The sensor registration endpoint is:
POST http://localhost:5126/api/sensors
Select Body → raw → JSON. The exact request properties must match the Sensor model and the validation rules in the backend. An example request body is:
{
  "name": "Video-Demo-Sensor",
  "type": "Light",
  "macAddress": "AA:BB:CC:DD:EE:99",
  "status": "Online",
  "location": "Demo Test Area",
  "description": "Sensor created for the Part 3 mesh network demonstration"
}
After a successful registration:
1. Inspect the POST response for the registered sensor and its network node.
2. Send GET /api/network/nodes and verify that the node count has increased.
3. Send GET /api/network/connections and inspect the new wireless links.
4. Refresh the network topology dashboard and verify that the new node is displayed.
Use a unique MAC address for each new registration test. The application stores its state in memory, so registrations are not retained after the backend restarts.
Postman collection
The repository includes the existing Part 2 Postman collection. The Part 3 requests used for the final demonstration should also be exported from Postman and committed to the repository so that the marker can inspect and rerun the requests.

Recommended location for the Part 3 collection:
Documentation/
└── Postman/
    └── Smart-X-Part3-Tests.postman_collection.json
The collection should contain the requests actually used during testing. Do not include credentials, private tokens or other secrets in an exported collection.
Implementation Notes and Limitations
- Smart-X is a simulated IoT environment. The application does not directly control physical ESP32 hardware.
- The application currently uses in-memory data structures and does not use a persistent database.
- Telemetry readings, network nodes, connections and other in-memory state are reset when the backend process restarts.
- Historical telemetry is indexed when a reading is saved through the telemetry service. Ordinary queued readings must be processed before they are included in the AVL history index. Critical readings that are saved immediately are indexed during saving.
- Network energy costs are simulated values used to demonstrate weighted graph routing. They are not measurements from physical radio hardware.
- The Prim implementation calculates a minimum spanning tree for the operational nodes reachable from the selected starting node. It does not calculate all-pairs shortest paths.
- The network topology dashboard retrieves its information from the backend API. The visualisation is a representation of the graph data, not a physical network scanner.
Demonstration Videos
Part 1 Demonstration
Watch the Smart-X Part 1 Demonstration
Part 2 Demonstration
Watch the Smart-X Part 2 Demonstration
Part 3 Demonstration
The Part 3 demonstration covers the interactive mesh topology, BFS network traversal, Prim's Minimum Spanning Tree, AVL historical telemetry queries, dynamic sensor registration through Postman, the updated network diagram and selected backend service implementations.

Watch the Smart-X Part 3 Demonstration
Documentation and Repository
The GitHub repository contains the Smart-X backend, frontend, source code and project development history.

View the Smart-X GitHub Repository

The Documentation folder contains the supporting project evidence. The final submission will include:
- Project Completion Report: discusses the completed application, development challenges, lessons learnt and technology recommendations.
- Feedback Updates: records the improvements and changes made in response to feedback from Parts 1 and 2.
- Part 3 Postman collection: contains the API requests used to test the Part 3 backend.
The existing Part 1 research report and UI evidence are retained in the Documentation folder. The final report, feedback document and Part 3 Postman collection should be added to the folder before submission.
Conclusion
Smart-X demonstrates the development of an integrated IoT monitoring platform using .NET 10, C#, React and data structures and algorithms.

Across the three assessment parts, the application progresses from sensor data ingestion and validation to command processing, predictive monitoring, historical telemetry indexing and wireless mesh network routing.

The final application brings these modules together and demonstrates how queues, stacks, dictionaries, sets, AVL trees, weighted graphs, BFS and Prim's Minimum Spanning Tree can be applied to a simulated IoT monitoring environment.Smart-X IoT Monitoring, Data Ingestion and Mesh Routing Platform
PROG7312 Programming Project of Evidence (Parts 1, 2 and 3)
Smart-X is a simulated Internet of Things (IoT) monitoring and management platform developed for PROG7312. It represents a distributed environment in which sensor devices produce telemetry that is received, validated, processed and analysed by a central application.

The solution consists of a .NET 10 ASP.NET Core Minimal API backend and a React 19 frontend powered by Vite 8. It was developed incrementally across three assessment parts:
- Part 1: Sensor Data Ingestion and Validation.
- Part 2: Real-Time Command Stream and Predictive Actions.
- Part 3: Network Topology, Historical Telemetry Queries and Mesh Routing.
The project demonstrates object-oriented programming, validation, collections, tree structures, graph algorithms, telemetry processing and frontend/backend integration. The current implementation uses in-memory data structures rather than a persistent database.
Contents
- Project Structure
- Technologies Used
- System Architecture and Data Flow
- Part 1: Sensor Data Ingestion and Validation
- Part 2: Real-Time Command Stream and Predictive Actions
- Part 3: Network Topology and Mesh Routing
  - AVL Tree and Historical Telemetry
  - Weighted Graph and Adjacency List
  - Breadth-First Search
  - Prim's Minimum Spanning Tree and Min-Heap
  - Dynamic Sensor Registration
- Part 3 API Reference
- Installation and Setup
- Testing with Postman
- Implementation Notes and Limitations
- Demonstration Videos
- Documentation and Repository
Project Structure
The following structure highlights the main source files relevant to the application. Some supporting files and assets have been omitted for readability.
SmartX/
├── SmartX.Api/
│   ├── Data/
│   │   ├── Part 2/
│   │   │   ├── CommandProcessingService.cs
│   │   │   └── PredictiveActionService.cs
│   │   ├── Part 3/
│   │   │   ├── NetworkRoutingService.cs
│   │   │   ├── NetworkTopologySeeder.cs
│   │   │   ├── NetworkTraversalService.cs
│   │   │   ├── Part3ServiceExtensions.cs
│   │   │   └── TelemetryAvlTreeService.cs
│   │   └── Services/
│   │       ├── SensorService.cs
│   │       └── TelemetryService.cs
│   ├── Models/
│   │   ├── NetworkConnection.cs
│   │   ├── NetworkNode.cs
│   │   ├── Sensor.cs
│   │   └── TelemetryReading.cs
│   ├── Part 3/
│   │   └── NetworkGraphService.cs
│   ├── Validators/
│   ├── Program.cs
│   └── SmartX.Api.csproj
│
├── smartx-client/
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   │   └── NetworkTopology.jsx
│   │   ├── App.jsx
│   │   ├── App.css
│   │   └── main.jsx
│   ├── package.json
│   └── package-lock.json
│
├── Documentation/
│   ├── UI-Evidence/
│   └── ST10285098-PROG7312-RESEARCH REPORT.pdf
│
├── SmartX Part 2 - PROG7312.postman_collection.json
└── README.md
Part 3 source locations: NetworkGraphService.cs is located in SmartX.Api/Part 3/. The AVL, traversal, routing, seeder and endpoint extension classes are located in SmartX.Api/Data/Part 3/.
Technologies Used
Technology	Purpose
.NET 10	Backend application runtime and framework
ASP.NET Core Minimal API	HTTP API endpoints
C#	Backend services, models and algorithms
React 19	Component-based frontend interface
Vite 8	Frontend development server and build tooling
JavaScript	Frontend state and API integration
HTML and CSS	Interface structure and styling
Postman	HTTP API testing
Git and GitHub	Source control and project history
Visual Studio 2022	Backend development environment


The backend project targets net10.0. The frontend dependencies and scripts are defined in smartx-client/package.json.
System Architecture and Data Flow
Smart-X follows a client-server architecture.
1. The user interacts with the React frontend.
2. The frontend sends HTTP requests to the ASP.NET Core Minimal API.
3. API endpoints validate input where required and call the relevant backend services.
4. Backend services manage sensors, telemetry, commands, historical readings and network information.
5. The API returns data to the frontend as HTTP responses.
6. React updates the dashboard using the returned information.
Main application components
Component	Responsibility
React frontend	Displays dashboards, forms, telemetry and network information
ASP.NET Core API	Exposes HTTP endpoints and connects frontend requests to backend services
Sensor services and models	Manage sensor registration and sensor information
Telemetry service	Saves, queues and retrieves telemetry readings
Part 2 command services	Process commands, maintain command history and generate predictive actions
AVL tree service	Indexes historical telemetry by timestamp
Network graph service	Stores network nodes and weighted wireless connections
Network traversal service	Uses BFS to identify reachable and disconnected nodes
Network routing service	Uses Prim's algorithm to calculate a minimum spanning tree
Network topology seeder	Creates the initial simulated gateway and sensor mesh


Part 3 service registration
Part 3 services are registered through AddPart3Services() in Part3ServiceExtensions.cs. The services are registered as singletons because the application uses in-memory state that must be shared between API requests during the running process. InitialisePart3Network() invokes the topology seeder when the application starts, and MapPart3Endpoints() maps the Part 3 HTTP endpoints.
Part 1: Sensor Data Ingestion and Validation
Part 1 established the foundation of Smart-X by introducing sensor registration, telemetry ingestion and validation.
Main functionality
- Register and retrieve IoT sensors.
- Identify devices using MAC addresses.
- Store sensor locations and categories.
- Receive and retrieve telemetry readings.
- Validate sensor information and telemetry data.
- Upload and retrieve sensor attachments.
- Display context-aware telemetry feedback.
- Monitor sensor statuses through the dashboard.
C# programming concepts
Concept	Project implementation
Generics	TelemetryPacket<T>
Operator overloading	PowerReading
Advanced arrays	Multidimensional and jagged arrays
Recursion	Deployment hierarchy traversal
Custom collections	Telemetry collection management


Context-aware feedback
The dashboard provides feedback based on telemetry conditions, including high humidity, high power consumption and inactive irrigation valves.
Part 2: Real-Time Command Stream and Predictive Actions
Part 2 extended Smart-X with data structures for telemetry processing, command management and predictive monitoring.
Telemetry queue management
- Uses FIFO queues to manage ordinary incoming telemetry readings.
- Processes queued readings in their arrival order.
- Handles critical telemetry readings separately so that they can trigger immediate processing.
- Tracks queued and processed readings.
- Displays telemetry queue information through the dashboard.
Command stream and history
- Uses queues for normal device commands.
- Uses priority queues to prioritise critical commands.
- Uses stacks to maintain command history and support undo functionality.
- Records command activity and execution status.
- Uses dictionaries for efficient device lookups.
Predictive actions and alerts
- Identifies critical telemetry conditions.
- Detects unusually high power consumption.
- Prevents duplicate active alerts for ongoing issues.
- Generates recommendations based on detected conditions.
- Displays active alerts and predictive insights through the dashboard.
Data structures used
Data structure	Purpose
Queue<T>	First-in, first-out processing
PriorityQueue<TElement, TPriority>	Critical command prioritisation
Stack<T>	Command history and undo operations
Dictionary<TKey, TValue>	Key-based device and command lookups
SortedDictionary<TKey, TValue>	Ordered key-based data storage
HashSet<T>	Unique identifier and membership tracking


Part 3: Network Topology and Mesh Routing
Part 3 adds timestamp-indexed historical telemetry and graph-based network management to the existing application. The simulated mesh consists of sensor devices and a separate central gateway.

The main Part 3 components are:
- An AVL tree for historical telemetry indexing and time-range retrieval.
- A weighted, undirected graph for the wireless mesh.
- Breadth-First Search (BFS) for network reachability.
- Prim's Minimum Spanning Tree (MST) algorithm for minimum-cost network connectivity.
- Dynamic sensor registration that adds new sensor nodes and wireless links to the graph.
1. AVL Tree and Historical Telemetry Queries
Purpose
The TelemetryAvlTreeService stores historical telemetry readings in an AVL tree ordered by timestamp.

An AVL tree is a self-balancing binary search tree. For each node, the heights of its left and right subtrees differ by no more than one. After insertion, the tree checks its balance factor and performs rotations when necessary.

In this implementation, each tree node contains:
- A timestamp used as the search key.
- A list of telemetry readings with that timestamp.
- The node height.
- References to its left and right child nodes.
Storing a list at each timestamp means that readings with identical timestamps can be retained without creating duplicate timestamp keys.
AVL insertion and balancing
The insertion method compares the incoming reading's timestamp with the current node. It recursively inserts into the left or right subtree. If the timestamp already exists, the reading is added to that node's reading list.

After insertion, the node height and balance factor are updated. The implementation handles all four AVL rotation cases.

The following excerpt shows the balance checks from TelemetryAvlTreeService.cs:
UpdateHeight(node);

int balance = GetBalance(node);

// Left-Left case.
if (balance > 1 && reading.Timestamp < node.Left!.Timestamp)
    return RotateRight(node);

// Right-Right case.
if (balance < -1 && reading.Timestamp > node.Right!.Timestamp)
    return RotateLeft(node);

// Left-Right case.
if (balance > 1 && reading.Timestamp > node.Left!.Timestamp)
{
    node.Left = RotateLeft(node.Left!);
    return RotateRight(node);
}

// Right-Left case.
if (balance < -1 && reading.Timestamp < node.Right!.Timestamp)
{
    node.Right = RotateRight(node.Right!);
    return RotateLeft(node);
}
The rotations preserve the binary-search ordering while restoring AVL balance. The four cases are:
Case	Correction
LL	Single right rotation
RR	Single left rotation
LR	Left rotation on the left child, followed by right rotation
RL	Right rotation on the right child, followed by left rotation


Historical range queries
The GetReadingsInRange() method accepts a start time, end time and optional sensor ID. The private QueryRange() method uses the timestamp ordering to avoid exploring subtrees that cannot contain readings within the requested interval.
private void QueryRange(
    AvlNode? node,
    DateTime startTime,
    DateTime endTime,
    List<TelemetryReading> results)
{
    if (node == null)
        return;

    if (startTime < node.Timestamp)
        QueryRange(node.Left, startTime, endTime, results);

    if (node.Timestamp >= startTime && node.Timestamp <= endTime)
        results.AddRange(node.Readings);

    if (endTime > node.Timestamp)
        QueryRange(node.Right, startTime, endTime, results);
}
After the timestamp range has been collected, the service optionally filters the returned readings by SensorId and orders the results by timestamp.

The range query therefore uses the tree's ordering to prune irrelevant branches. The optional sensor filter is applied to the readings collected within the requested time interval.
Complexity
Operation	Expected complexity
AVL insertion	O(log n)
Range reporting	O(log n + k) for a balanced tree, where k is the number of matching timestamp entries/readings reported
Reading count in this implementation	O(n), because the tree is recursively traversed


The exact work for a range query also depends on the number of readings stored at matching timestamps and the optional sensor filtering.
Telemetry integration
TelemetryService receives the TelemetryAvlTreeService through dependency injection. When a reading is saved, it is added to the existing telemetry collection and indexed in the AVL tree.

Ordinary readings submitted to the FIFO telemetry queue are indexed when they are processed and saved. Critical readings that are saved immediately are indexed during that save operation.
Historical telemetry endpoints
Method	Endpoint	Description
GET	/api/telemetry/history	Retrieves readings within a timestamp range, with optional sensor filtering
GET	/api/telemetry/history/count	Returns the number of readings indexed in the AVL tree


Example request:
GET /api/telemetry/history?startTime=2026-11-13T07:30:00Z&endTime=2026-11-13T07:35:00Z&sensorId=1
Example response shape:
{
  "startTime": "2026-11-13T07:30:00Z",
  "endTime": "2026-11-13T07:35:00Z",
  "sensorId": 1,
  "totalReadings": 1,
  "readings": [
    {
      "sensorId": 1,
      "value": 24.6,
      "dataType": "Temperature",
      "unit": "°C"
    }
  ]
}
The values above illustrate the response structure. Actual readings depend on the telemetry submitted during the current backend session.
2. Weighted Graph and Adjacency List
Purpose
The Smart-X wireless mesh is represented as a weighted, undirected graph.
- A vertex represents a network device, such as a sensor or the central gateway.
- An edge represents a wireless connection between two devices.
- An edge weight represents the simulated energy cost of using that connection.
The graph is undirected because a wireless connection is represented as a link between two nodes, rather than as a one-way relationship.
Network models
NetworkNode represents a sensor or gateway and includes its node ID, name, optional sensor ID, MAC address, node type, status, location and last-seen timestamp.

NetworkConnection represents a wireless link and includes its connection ID, source and destination node IDs, energy cost, active status, signal strength and last-updated timestamp.
Adjacency-list implementation
The NetworkGraphService maintains:
- A dictionary of nodes indexed by node ID.
- A dictionary of adjacency lists, where each node ID maps to its connected wireless links.
- A collection containing all network connections.
When a connection is added, it is stored in the central connection collection and in the adjacency lists of both endpoint nodes:
_connections.Add(connection);
_adjacencyList[connection.FromNodeId].Add(connection);
_adjacencyList[connection.ToNodeId].Add(connection);
Adding the same connection to both endpoint lists supports traversal from either node and reflects the undirected graph model.

The service validates connections before adding them. Both endpoint nodes must exist, a node cannot connect to itself, duplicate links are rejected, energy cost must be a valid non-negative number, and signal strength must be between 0 and 100.
Mesh network design
The initial topology is created by NetworkTopologySeeder. It adds the central gateway, imports the registered sensors and creates multiple wireless connections, including alternative links between sensors. This produces a mesh rather than a simple star topology.

The graph distinguishes between:
- All registered nodes, which remain available for network diagnostics.
- Active connections to operational neighbours, which are used by traversal and routing.
Offline nodes are excluded from operational traversal and MST routing.
3. Breadth-First Search (BFS)
Purpose
The NetworkTraversalService uses Breadth-First Search to identify all nodes reachable from a selected starting node, such as GATEWAY-01.

BFS explores the graph level by level. It first visits the starting node, then its immediate neighbours, followed by the next level of connected neighbours.
Data structures used
- Queue<string> stores node IDs waiting to be explored. FIFO ordering ensures nodes are processed in breadth-first order.
- HashSet<string> stores visited node IDs. This prevents repeated processing and avoids revisiting nodes when the graph contains cycles.
BFS implementation
The following excerpt shows the main traversal loop from NetworkTraversalService.cs:
var visited = new HashSet<string>();
var queue = new Queue<string>();
var reachableNodes = new List<NetworkNode>();

visited.Add(startNodeId);
queue.Enqueue(startNodeId);

while (queue.Count > 0)
{
    string currentNodeId = queue.Dequeue();

    var currentNode = _graphService.GetNode(currentNodeId);

    if (currentNode != null)
        reachableNodes.Add(currentNode);

    var neighbours = _graphService.GetNeighbours(currentNodeId);

    foreach (var neighbour in neighbours)
    {
        if (visited.Add(neighbour.NodeId))
        {
            queue.Enqueue(neighbour.NodeId);
        }
    }
}
The graph service supplies active operational neighbours. The traversal therefore excludes offline devices from the reachable-node result.
Disconnected-node detection
GetDisconnectedNodes() obtains the reachable nodes, creates a set of their IDs, and compares that set with all registered graph nodes. Any registered node that is not in the reachable set is returned as disconnected. This includes offline nodes and any other nodes that cannot be reached from the selected starting node.
Complexity
BFS has a time complexity of O(V + E) when using an adjacency-list graph, where V is the number of vertices and E is the number of edges. Each reachable vertex and its adjacency entries are processed during traversal.
BFS endpoints
Method	Endpoint	Description
GET	/api/network/traversal/{startNodeId}	Returns nodes reachable from the selected starting node
GET	/api/network/disconnected/{startNodeId}	Returns registered nodes not reachable from the selected starting node


Example:
GET /api/network/traversal/GATEWAY-01
4. Prim's Minimum Spanning Tree and Min-Heap
Purpose
The NetworkRoutingService implements Prim's Minimum Spanning Tree algorithm to calculate a minimum-cost spanning structure for the operational nodes reachable from a selected starting node.

A minimum spanning tree connects all vertices in a connected component without cycles while minimising the total sum of selected edge weights.

In Smart-X, the edge weights represent simulated transmission energy costs. The algorithm therefore demonstrates how the network can select a low-cost set of wireless links to connect the reachable operational devices.

A minimum spanning tree is not the same as a shortest path between every pair of devices. It minimises the total weight of the spanning connections.
Priority queue and min-heap
The implementation uses the .NET PriorityQueue<NetworkConnection, double> collection. The connection is the element and its energy cost is the priority. The priority queue removes the connection with the lowest priority value first, allowing the algorithm to consider the cheapest available edge.
Prim's implementation
The following excerpt shows the priority queue and the main selection loop from NetworkRoutingService.cs:
var minimumSpanningTree = new List<NetworkConnection>();
var visited = new HashSet<string>();

var priorityQueue =
    new PriorityQueue<NetworkConnection, double>();

visited.Add(startNodeId);

AddAvailableConnections(
    startNodeId,
    visited,
    priorityQueue);

while (priorityQueue.Count > 0)
{
    var connection = priorityQueue.Dequeue();

    string nextNodeId = visited.Contains(connection.FromNodeId)
        ? connection.ToNodeId
        : connection.FromNodeId;

    if (visited.Contains(nextNodeId))
        continue;

    visited.Add(nextNodeId);
    minimumSpanningTree.Add(connection);

    AddAvailableConnections(
        nextNodeId,
        visited,
        priorityQueue);
}
The AddAvailableConnections() method adds active links that lead to operational, unvisited nodes. Each connection is enqueued with its EnergyCost as the priority.

The algorithm starts with the selected node, repeatedly selects the lowest-cost eligible connection and adds the newly reached node to the visited set. Connections that would lead to an already visited node are skipped, preventing cycles.

Offline nodes are excluded from routing. If the starting node is offline, the service rejects the MST request.
Total energy cost
After the MST is calculated, CalculateTotalEnergyCost() sums the energy costs of the selected connections. The API returns the selected routes, route count and total energy cost.
Complexity
With an adjacency-list graph and a priority queue, Prim's algorithm is commonly described as O(E log V) for a connected graph, where V is the number of vertices and E is the number of edges. The priority queue operations are responsible for the logarithmic factor.
MST endpoint
Method	Endpoint	Description
GET	/api/network/mst/{startNodeId}	Calculates the minimum spanning tree from the selected starting node


Example:
GET /api/network/mst/GATEWAY-01
5. Dynamic Sensor Registration and Mesh Expansion
Part 3 also integrates network management with the existing sensor registration endpoint.

When a new sensor is registered through POST /api/sensors, the backend:
1. Validates and registers the sensor through the sensor service.
2. Creates a corresponding NetworkNode.
3. Passes the node to NetworkGraphService.AddSensorToMesh().
4. Adds the new node to the graph.
5. Creates a gateway connection when the gateway exists.
6. Creates additional links to up to two existing operational sensors.
This updates the in-memory graph, allowing the frontend to retrieve and display the expanded network.

The frontend network dashboard retrieves nodes, connections, BFS results, disconnected nodes, MST results and the historical reading count from the API. The dashboard includes a refresh action to retrieve the latest network information.
Part 3 API Reference
The following endpoints are mapped by MapPart3Endpoints().
Method	Endpoint	Purpose
GET	/api/telemetry/history	Retrieve historical telemetry by start and end time, optionally filtered by sensor ID
GET	/api/telemetry/history/count	Retrieve the number of AVL-indexed readings
GET	/api/network/nodes	Retrieve all registered network nodes
GET	/api/network/connections	Retrieve all wireless connections and connection counts
GET	/api/network/traversal/{startNodeId}	Run BFS from the specified node
GET	/api/network/disconnected/{startNodeId}	Identify nodes not reachable from the specified node
GET	/api/network/mst/{startNodeId}	Calculate Prim's minimum spanning tree


Historical telemetry query parameters
Parameter	Type	Required	Description
startTime	DateTime	Yes	Beginning of the requested time range
endTime	DateTime	Yes	End of the requested time range
sensorId	Integer	No	Restricts results to the specified sensor


The API rejects a request when startTime is later than endTime.
Other application endpoints
The existing Part 1 and Part 2 endpoints remain available for sensor registration, telemetry ingestion, telemetry queue processing, attachments, commands, command history and predictive actions. Their routes are defined in Program.cs.
Installation and Setup
Prerequisites
Install the following:
- .NET 10 SDK.
- Node.js and npm.
- Git.
- Visual Studio 2022 or another compatible development environment.
- A modern web browser.
- Postman (recommended for API testing).
1. Clone the repository
Open PowerShell or a terminal:
git clone https://github.com/EMKNDN/emkndn-prog7312-g2-2026-prog7312-poe-st1028509.git
Navigate into the cloned project:
cd emkndn-prog7312-g2-2026-prog7312-poe-st1028509
2. Restore backend dependencies
From the project root:
dotnet restore .\SmartX.Api\SmartX.Api.csproj
3. Build the backend
dotnet build .\SmartX.Api\SmartX.Api.csproj
Resolve any build errors before starting the application.
4. Start the backend API
dotnet run --project .\SmartX.Api\SmartX.Api.csproj
The backend is configured for local use at:
http://localhost:5126
Keep this terminal open while using the frontend.
5. Install frontend dependencies
Open a second terminal and navigate to the frontend directory:
cd smartx-client
Install the packages:
npm install
6. Start the React frontend
npm run dev
Open the frontend in a browser:
http://localhost:5173
Keep both the backend and frontend development servers running while testing the application.
Testing with Postman
Postman was used during development to test backend endpoints independently of the React interface. This makes it possible to inspect HTTP status codes, request validation and JSON responses without relying only on what is displayed in the browser.
General Postman setup
1. Open Postman.
2. Create a new HTTP request.
3. Select the required HTTP method.
4. Enter the local API URL.
5. For POST requests, select Body → raw → JSON and provide the request body.
6. Select Send.
7. Inspect the response status and JSON body.
Part 3 endpoint tests
Use the following GET requests while the backend is running:
GET http://localhost:5126/api/network/nodes
GET http://localhost:5126/api/network/connections
GET http://localhost:5126/api/network/traversal/GATEWAY-01
GET http://localhost:5126/api/network/disconnected/GATEWAY-01
GET http://localhost:5126/api/network/mst/GATEWAY-01
GET http://localhost:5126/api/telemetry/history/count
For a historical range query, provide the start and end timestamps and, optionally, a sensor ID:
GET http://localhost:5126/api/telemetry/history?startTime=2026-11-13T07:30:00Z&endTime=2026-11-13T07:35:00Z&sensorId=1
Dynamic sensor registration test
The sensor registration endpoint is:
POST http://localhost:5126/api/sensors
Select Body → raw → JSON. The exact request properties must match the Sensor model and the validation rules in the backend. An example request body is:
{
  "name": "Video-Demo-Sensor",
  "type": "Light",
  "macAddress": "AA:BB:CC:DD:EE:99",
  "status": "Online",
  "location": "Demo Test Area",
  "description": "Sensor created for the Part 3 mesh network demonstration"
}
After a successful registration:
1. Inspect the POST response for the registered sensor and its network node.
2. Send GET /api/network/nodes and verify that the node count has increased.
3. Send GET /api/network/connections and inspect the new wireless links.
4. Refresh the network topology dashboard and verify that the new node is displayed.
Use a unique MAC address for each new registration test. The application stores its state in memory, so registrations are not retained after the backend restarts.
Postman collection
The repository includes the existing Part 2 Postman collection. The Part 3 requests used for the final demonstration should also be exported from Postman and committed to the repository so that the marker can inspect and rerun the requests.

Recommended location for the Part 3 collection:
Documentation/
└── Postman/
    └── Smart-X-Part3-Tests.postman_collection.json
The collection should contain the requests actually used during testing. Do not include credentials, private tokens or other secrets in an exported collection.
Implementation Notes and Limitations
- Smart-X is a simulated IoT environment. The application does not directly control physical ESP32 hardware.
- The application currently uses in-memory data structures and does not use a persistent database.
- Telemetry readings, network nodes, connections and other in-memory state are reset when the backend process restarts.
- Historical telemetry is indexed when a reading is saved through the telemetry service. Ordinary queued readings must be processed before they are included in the AVL history index. Critical readings that are saved immediately are indexed during saving.
- Network energy costs are simulated values used to demonstrate weighted graph routing. They are not measurements from physical radio hardware.
- The Prim implementation calculates a minimum spanning tree for the operational nodes reachable from the selected starting node. It does not calculate all-pairs shortest paths.
- The network topology dashboard retrieves its information from the backend API. The visualisation is a representation of the graph data, not a physical network scanner.
Demonstration Videos
Part 1 Demonstration
Watch the Smart-X Part 1 Demonstration
Part 2 Demonstration
Watch the Smart-X Part 2 Demonstration
Part 3 Demonstration
The Part 3 demonstration covers the interactive mesh topology, BFS network traversal, Prim's Minimum Spanning Tree, AVL historical telemetry queries, dynamic sensor registration through Postman, the updated network diagram and selected backend service implementations.

Watch the Smart-X Part 3 Demonstration
Documentation and Repository
The GitHub repository contains the Smart-X backend, frontend, source code and project development history.

View the Smart-X GitHub Repository

The Documentation folder contains the supporting project evidence. The final submission will include:
- Project Completion Report: discusses the completed application, development challenges, lessons learnt and technology recommendations.
- Feedback Updates: records the improvements and changes made in response to feedback from Parts 1 and 2.
- Part 3 Postman collection: contains the API requests used to test the Part 3 backend.
The existing Part 1 research report and UI evidence are retained in the Documentation folder. The final report, feedback document and Part 3 Postman collection should be added to the folder before submission.
Conclusion
Smart-X demonstrates the development of an integrated IoT monitoring platform using .NET 10, C#, React and data structures and algorithms.

Across the three assessment parts, the application progresses from sensor data ingestion and validation to command processing, predictive monitoring, historical telemetry indexing and wireless mesh network routing.

The final application brings these modules together and demonstrates how queues, stacks, dictionaries, sets, AVL trees, weighted graphs, BFS and Prim's Minimum Spanning Tree can be applied to a simulated IoT monitoring environment.
