# University Room Booking System

## About
My C# University Room Booking System is a CLI application designed to help universitys find suitable teaching areas and manage room bookings.

### Features:
Using their provided room and booking data, the system allows any users to:
- View Rooms: Users can list all available rooms with their building, capacity, type, and facilities.
- View Bookings: Users are able to display all existing and new room bookings.
- View Room Suitability: Users can find rooms which match required capacity, session type (Like `Lecture`, `Seminar`, or `Lab`), and available time slot.
- Create Bookings: Users can book an available room, but with automatic validation and time overlap checking.
- Persistence: Automatically loads and saves records to a json file.
- Search Rooms: Users can filter rooms by the room code, building name, or minimum capacity.
- Sort Rooms: Users are able to sort rooms ascending or descending by the room code, building, or capacity.

## How to Run the CLI app (from terminal) and requirements
1. **Ensure .NET 10.0+ SDK is installed**
   Visit `https://dotnet.microsoft.com/download`

2. Clone the repo
   ```bash
   git clone https://github.com/ZonkedHobgoblin/cet2007asg1
   cd UniversityRoomBookingSystem
   ```

3. Build the project
   ```bash
   dotnet build
   ```
   or build in Visual Studio

4. Run the application
   ```bash
   dotnet run --project src/UniversityRoomBookingSystem
   ```
   or run in Visual Studio

5. Run  the unit tests
   ```bash
   dotnet test
   ```

> Make sure the sample json files are in the configured data dir before running the application



## Choices on my Design

### 1. OOP Design & Inheritance
- **`Room` (Abstract base Class)**: It encapsulates any shared properties (`roomCode`, `building`, `capacity`, `hasProjector`) and also defines an abstract `GetRoomType()` method alongside a virtual `IsSuitableFor()` method too.
- **Subclasses (`LectureTheatre`, `SeminarRoom`, `ComputerLab`)**: Each subclass adds a room specific attributes (e.g., `hasTieredSeating`, `hasWhiteboard`, `workstationCount`) and overrides the `IsSuitableFor()` method to provide suitability checking based on the users requested `SessionType`.

### 2. Separation of concerns
- **`CLIManager`**: Handles CLIs, user inputs, and formatted outputs without containing any important logic at all.
- **`BookingService`**: Manages the core booking operations, room availability, the suitability filtering, and also clash detection (it sends any checks to `Booking.OverlapsWith()`).
- **`RoomQueryService`**: Seperates searching and the sorting algorithms using the `RoomSortCriteria` enumerator, while keeping `BookingService` focused on booking management.

### 3. Repositry pattern and Dependency Injection
- Data persistence is abstract behind the **`IDataRepository`** interface, and is implemented by the **`JsonDataRepository`**.
- `BookingService` receives `IDataRepository` by constructor injection. This helps split the file management from any major logic, making it pretty straightforward to swap around storage formats or even use some test repositories for the unit testing.

### 4. Exception Handling/Validation
- Input validation and any business rule violation can throw specific exceptions, like `ArgumentException` for invalid room codes or any invalid time ranges, and `InvalidOperationException` for double-bookings.
- `CLIManager` catches any of these exceptions cleanly and displays clear error messages to the users CLI rather than allowing the application to crash and fail.



## Design Docs in repo
- **UML Class Diagram**: It shows the 12 classes, interfaces, enumeration, etc. and relationships.
- **UML Sequence Diagram**: It documents the sequences for creating a room booking, validation, and more.
- **README.md**: It explains what the app is, how to use it, and my choices behind it.