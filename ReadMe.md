# Short Route Optimizer - Quick Start Guide

## How to Run the Project

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18 or later)
- [Angular CLI](https://angular.io/cli): `npm install -g @angular/cli`

---

## Backend Setup & Run

### 1. Navigate to Backend Directory
```bash
cd backend
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Build the Project
```bash
dotnet build
```

### 4. Run the Backend
```bash
dotnet run
```

**Backend is ready!** API running at: `https://localhost:5105`

---

## Frontend Setup & Run

### 1. Navigate to Frontend Directory
```bash
cd frontend
```

### 2. Install Dependencies
```bash
npm install
```

### 3. Run the Frontend
```bash
ng serve
```

**Frontend is ready!** Application running at: `http://localhost:4200`


## Running Both Together

**Terminal 1 - Backend:**
```bash
cd backend
dotnet run
```

**Terminal 2 - Frontend:**
```bash
cd frontend
ng serve
```


## Testing the Application

1. Open browser: `http://localhost:4200`
2. Select **Start Node**: A
3. Select **End Node**: I
4. Click **"Calculate Shortest Route"**
5. See result: A → C → D → G → I (Distance: 20)
