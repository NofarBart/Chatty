

# 💬 Chatty — Real-Time Chat Web App  

![Chat Screen](./frontend/chatty-web-app/src/Assets/Chatty.png)
  
Chatty is a real-time web chat application (similar to WhatsApp Web) that allows users to register, log in, and chat privately with other users.  

It focuses on clean architecture, high-quality backend logic, and proper client–server communication — not on fancy UI.  
  
## Features  
  
- [x] Register — Create a new user with username, password, and nickname  

- [x] Login — Secure user authentication using hashed passwords (BCrypt.Net) 

- [x] Private Chat — Start new conversations or continue existing ones  

- [x] Real-Time Messaging — Live message updates using SignalR  

- [x] Reply to Messages — Respond to a specific message in chat 

- [x] Reports — SQL-based hourly report of average message length 

- [x] Security — Encrypted passwords and stored procedures to prevent SQL injection (Locks user after 3 trails for 5 minutes)  
  
## Architecture Overview  
  
The system is divided into two main layers:  
  
### 🖥️ Backend — ASP.NET Core (C#)
   
    Uses ASP.NET Web API for server logic  
    SignalR for real-time message delivery  
    BCrypt.Net for password encryption  
    System.Linq for data processing  
    DAL library (no ORM, no Entity Framework)  
    All queries handled via Stored Procedures  
  
### 💻 Frontend — React  
  
    Built with React (JavaScript)
    Uses @microsoft/signalr for real-time communication
    Functional, responsive layout with CSS
    Focus on clarity and usability rather than visual design

  
### 🗄️ Database (SQL Server)  

#### Main Tables:  
  
- `Users` — (UserID, Username, Nickname, PasswordHash, FailedLoginAttemps, LockoutUntil)

- `Messages` — (MessageID, SenderID, ReceiverID, Content, Timestamp, ParentMessageID)  

  
#### Main Stored Procedures:  
  
- `SignupUser` — Signup a new user

- `GetLoginDetailsForAuth` — Authenticate a user

- `UpdateLoginFailure` — Update number of failed attemps to enter

- `GetCachedMessages` — Retrieve previous chat history between two users

- `SendMessage` — Send a new message and return it to update MessageID for reply functionallity

- `GetUsers` — Get all users

- `GetAverageMessageLengthPerHour` — Generate hourly average message length report

  
## Setup Instructions  
  
### 🔹 Backend Setup  
  
Make sure .NET 6+ and SQL Server are installed.  
  
```
cd backend/Chatty.Api  
dotnet restore  
dotnet build  
dotnet run  
```
  
Required NuGet Packages:  
dotnet add package Microsoft.AspNetCore.SignalR  
dotnet add package BCrypt.Net-Core  
  
### 🔹 Frontend Setup  
  
```
cd frontend/chatty-web-app  
npm install  
npm start  
```
  
> (The server will typically run at https://localhost:7105)  
  
## Project Structure  

```
Chatty/  
├── backend/  
|   └── Chatty.Api/  
│       ├── Controllers/  
│       ├── Hubs/                 # SignalR hub (ChatHub)  
│       ├── Models/  
│       ├── Services/  
│       ├── Program.cs  
│       ├── create_database.sql  
│       └── appsettings.json  
|   └── Clearmash.Utils/          # Provided DAL library (unchanged)  
│  
├── frontend/  
│   ├── chatty-web-app/  
│       ├── src/  
│       │   ├── Components/  
│       │   ├── App.jsx  
│       │   ├── index.js  
│       │   └── Styles/  
│       └── package.json  
│  
└── README.md  
```
