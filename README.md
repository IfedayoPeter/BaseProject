# Base.Library

**Base.Library** is a consolidated NuGet package that bundles the following libraries into a single install:

- **Base.API** – Core API functionality for building applications on top of the Base platform.  
- **Base.Class** – Shared domain classes, utilities, and common abstractions.  
- **Base.Data** – Data access layer with repositories, persistence logic, and integration with supported databases.  

This package simplifies setup by automatically pulling in all three libraries when you install `Base.Library`.

---

## 📦 Installation

### Using .NET CLI
```bash
dotnet add package Base.Library --version 1.0.0

 Using Visual Studio

Right-click your project → Manage NuGet Packages

Search for Base.Library

Install

🚀 Usage

Once installed, you can immediately use the APIs provided by the three included libraries

🔧 Requirements

.NET 9.0 or later

Compatible with ASP.NET Core projects, console apps, and class libraries

📖 Notes

If you only need a specific layer (e.g., Base.Data), you may install that package directly instead of the umbrella package.

👤 Author

Ifedayo Awoniyi

📜 License

This project is licensed under your preferred license (MIT, Apache, etc).