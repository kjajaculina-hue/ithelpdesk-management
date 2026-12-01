# CdK IT Help Desk - Management System
 
A C# console application that manages IT support tickets and university equipment records. Every data structure in the system is **implemented from scratch** (no `System.Collections.Generic` containers) to demonstrate Abstract Data Types (ADTs) in a Data Structures and Algorithms (DSA) course.
 
> MCO2 project for Data Structures and Algorithms.
 
---
 
## Features
 
- Submit IT support tickets as **Normal** or **Urgent**
- Urgent tickets are always processed before regular ones
- Search any ticket instantly by its ID
- Register university equipment with duplicate asset ID prevention
- View all tickets, pending tickets, and registered equipment
- View a log of recent activity, newest first
- Demonstrate set operations (union, intersection, difference) on equipment groups
- System overview with live counts
---
 
## ADTs Used
 
| ADT | Class | Backing Structure | Used For |
|---|---|---|---|
| Stack (LIFO) | `CustomStack<T>` | Dynamic array | Activity history (newest first) |
| Queue (FIFO) | `CustomQueue<T>` | Circular array | Regular tickets, oldest first |
| Priority Queue | `CustomPriorityQueue<T>` | Binary max-heap | Urgent tickets, highest priority first |
| Set | `CustomSet<T>` | Dynamic array | Unique equipment asset IDs, set operations |
| Map / Dictionary | `CustomMap<TKey, TValue>` | Hash table with linear probing | Ticket and equipment records by ID |
 
All structures resize automatically (capacity doubles) when full.
 
### Time Complexity
 
| Operation | Stack | Queue | Priority Queue | Set | Map |
|---|---|---|---|---|---|
| Insert | O(1)* | O(1)* | O(log n) | O(n) | O(1) avg |
| Remove | O(1) | O(1) | O(log n) | O(n) | O(1) avg |
| Search | n/a | n/a | n/a | O(n) | O(1) avg |
 
\*Amortized, because of occasional resizing.
 
---
 
## How It Works
 
1. **Submitting a ticket** creates a `SupportTicket` with an auto-generated ID (`T0001`, `T0002`, ...). It is stored in the **Map** for lookup, then placed in the **Priority Queue** (urgent) or the **Queue** (normal).
2. **Processing a ticket** always takes from the Priority Queue first. If there are no urgent tickets, it takes the oldest regular ticket from the Queue.
3. **Registering equipment** checks the **Set** for duplicate asset IDs, then saves the record in the **Map**.
4. Every action (submit, register, process) is pushed onto the **Stack**, so the activity history shows the newest event first.
---
 
## Menu Options
 
```
1.  Submit IT Support Ticket
2.  Register University Equipment
3.  View Registered Equipment
4.  Process Next Support Ticket
5.  Search Ticket by ID
6.  View All Ticket Records
7.  View Pending Tickets
8.  View Activity History
9.  Demonstrate Equipment Set Operations
10. System Overview
0.  Exit
```
 
---
 
## Getting Started
 
### Requirements
 
- [.NET SDK](https://dotnet.microsoft.com/download) (the version matching `MCO2Console.csproj`)
- Any terminal, or Visual Studio / VS Code
### Clone and Run
 
```bash
git clone https://github.com/kjajaculina-hue/ithelpdesk-management.git
cd ithelpdesk-management
dotnet run
```
 
If the `.csproj` file is inside a subfolder (for example `MCO2Console`), move into it first:
 
```bash
cd MCO2Console
dotnet run
```
 
---
 
## Sample Session
 
```
==============================================
 UNIVERSITY IT HELP DESK & EQUIPMENT SYSTEM
==============================================
Select an option: 1
 
Requester name: Juan Dela Cruz
Describe the IT problem: Projector not turning on
Priority: 1. Normal  2. Urgent
Choose priority: 2
 
Ticket submitted successfully. Your Ticket ID is T0001.
```
 
---
 
## Project Structure
 
```
MCO2Console/
├── Program.cs           # Data models, custom ADTs, and main application
└── MCO2Console.csproj   # Project file
```
 
Inside `Program.cs`:
 
| Section | Contents |
|---|---|
| Data Models | `SupportTicket`, `Equipment` |
| Custom ADTs | `CustomStack`, `CustomQueue`, `CustomPriorityQueue`, `CustomSet`, `CustomMap` |
| Main Application | Menu loop and feature methods in `Program` |
 
---
 
## Authors
 
- Krizel Jaculina
- *Add your groupmates here*
---
 
## License
 
This project was made for academic purposes.
 