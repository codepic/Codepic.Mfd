# Codepic Star Citizen MFD

## Overview
Codepic Star Citizen MFD is a system designed to act as a physical Multi-Function Display (MFD). It enhances gameplay and immersion by providing a real-time external interface for controlling and visualizing in-game systems. The system can be hosted on a mobile phone, tablet, or another computer, making it versatile for use in a simpit setup or as a standalone gaming accessory.

### Vocabulary Topology
```mermaid
graph LR
   subgraph Host1Scope["Host 1 Scope"]
      Client
      Host["Host"]
   end
   subgraph Host2Scope["Host 2..n Scope"]
      Client2["Client"]
      Host2["Host"]
   end
   Client --> Host
   Client2 --> Host2
   Host --> Relay
   Host2 --> Relay
   Relay --> Bridge
   Relay --> Pipeline
   Relay --> Schema
```

## Features
- **Real-Time Control**: Interact with in-game systems like shields, weapons, and navigation directly from the physical MFD.
- **Automation**: Automates repetitive tasks or complex actions using AutoHotkey scripts.
- **Immersion**: Provides a tactile and visual interface that complements the gaming experience.
- **Versatility**: Can be hosted on various devices, including mobile phones, tablets, or secondary computers.

## How It Works
1. **Client-Side (Next.js Application)**:
   - Acts as the physical MFD interface.
   - Displays telemetry, navigation, and system statuses.
   - Allows users to send commands to the game.

2. **Server-Side (Worker Service)**:
   - Handles real-time communication using SignalR hubs.
   - Executes AutoHotkey scripts to interact directly with Star Citizen.

3. **SignalR for Real-Time Communication**:
   - Ensures seamless updates between the client and server.
   - Allows the physical MFD to display live data and respond to user inputs instantly.

4. **AutoHotkey Integration**:
   - Automates interactions with Star Citizen using predefined scripts.
   - Executes commands dynamically based on user input or system events.

## Example Workflow
1. The user interacts with the physical MFD to send a command, such as activating shields.
2. The client-side application communicates directly with the worker service via SignalR.
3. The worker service executes the corresponding AutoHotkey script, sending the command to Star Citizen.
4. The game responds, and the server relays updates back to the physical MFD.

## Setup
### Requirements
- **Client**:
  - A device capable of running a browser (mobile phone, tablet, or computer).
  - Node.js and npm installed for development.
- **Server**:
  - .NET runtime installed.
  - AutoHotkey installed for script execution.

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/your-repo/codepic-star-citizen-mfd.git
   ```
2. Navigate to the client directory and install dependencies:
   ```bash
   cd client
   yarn install
   ```
3. Navigate to the server directory and build the projects:
   ```bash
   cd server
   dotnet build
   ```

### Running the System
1. Start the server:
   ```bash
   cd server/Codepic.Mfd.Host.Service
   dotnet run
   ```
2. Start the client:
   ```bash
   cd client
   yarn dev
   ```
3. Access the client application via a browser on your device.

## Contributing
Contributions are welcome! Please submit issues or pull requests to improve the system.

## License
This project is licensed under the MIT License.
