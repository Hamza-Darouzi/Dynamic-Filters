# Dynamic Filters

**Dynamic Filters** is a .NET-based solution for applying flexible, runtime-defined filters to data sources.  
It follows a clean architecture pattern, making it easy to extend, test, and integrate into other systems.

---

## 📂 Project Structure

| Project / Folder         | Purpose |
|--------------------------|---------|
| **GSTASK.API**           | ASP.NET Core Web API layer — exposes endpoints for applying filters to data. |
| **GSTASK.Application**   | Application services and business logic for processing filter requests. |
| **GSTASK.Domain**        | Core domain models and filter definitions. |
| **GSTASK.Infrastructure**| Data access, persistence, and integration with external services. |
| **.vs**                  | Visual Studio configuration files. |
| **GSTASK.sln**           | Solution file for building the entire project. |

---

## 🚀 Features

- Apply filters dynamically to JSON properties or other data sources.
- Clean architecture separation for maintainability.
- Extensible filter definitions and operators.
- Ready-to-use ASP.NET Core API endpoints.

---

## 🛠 Getting Started

### Prerequisites
- [.NET 6 SDK or later](https://dotnet.microsoft.com/en-us/download)
- Visual Studio 2022 or JetBrains Rider
- (Optional) Docker for containerized deployment

### Installation
Clone the repository:
```bash
git clone https://github.com/Hamza-Darouzi/Dynamic-Filters.git
cd Dynamic-Filters
```
Restore dependencies:
```bash
dotnet restore
```

Build the solution:
```bash
dotnet build
```

Run The API :
```bash
cd GSTASK.API
dotnet run
```

## 📖 Usage
Once running, the API exposes endpoints (e.g., /api/{Entity}/filters) to which you can send filter definitions in JSON format.
Example request:

```json
{
  "property": "status",
  "operator": "equals",
  "value": "active"
}
```
**Result:**
```json
{
  "property": "status",
  "operator": "equals",
  "value": "active"
}
```

## 📌 Roadmap

- Add more filter operators (e.g., `contains`, `startsWith`).
- Support for nested property filtering.
- Swagger/OpenAPI documentation for endpoints.

## 🤝 Contributing

- Fork the repository.
- Create a feature branch:
- 
  ```bash
  git checkout -b feature/my-feature
``
- Commit your changes:
  ```bash
  git commit -m "Add my feature"
``

- Push to the branch:
```bash
 git push origin feature/my-feature
```

## 📜 License
This project is licensed under the MIT License — see the LICENSE file for details.


