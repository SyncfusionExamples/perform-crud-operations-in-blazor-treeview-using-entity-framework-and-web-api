# Perform CRUD Operations in Blazor TreeView Using Entity Framework and Web API

## Overview

This sample is a Blazor Web App with the interactive WebAssembly render mode (.NET 10). It demonstrates how to use the Syncfusion [Blazor TreeView](https://www.syncfusion.com/blazor-components/blazor-treeview) component with Entity Framework and Web API. The application binds hierarchical records from a SQL Server database, exposes data operations through API endpoints, and allows users to manage nodes through TreeView CRUD interactions. The sample is useful for implementing editable organizational structures, navigation hierarchies, category trees, and other database-driven hierarchical interfaces.

## Key Features

- Displays database-backed hierarchical data in a Syncfusion TreeView.
- Uses Entity Framework as the data-access layer.
- Uses Web API endpoints for client-server communication.
- Demonstrates Create, Read, Update, and Delete operations on TreeView nodes.
- Adds a context menu (`SfContextMenu`) to the TreeView to expose CRUD actions.
- Supports creating child nodes with automatically incremented unique identifiers.
- Retrieves the next available record identifier from `api/Organization/Index`.
- Uses the Blazor Web App project structure: a server project (`MyBlazorApp`) and a client project (`MyBlazorApp.Client`) that runs in the interactive WebAssembly render mode.

## Prerequisites

- [Visual Studio 2022 (version 17.14 or later)](https://visualstudio.microsoft.com/vs/) or [Visual Studio Code](https://code.visualstudio.com/)
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- SQL Server LocalDB (or any SQL Server instance, see the database note below)
- The sample database `NORTHWND.MDF` is included in `MyBlazorApp/App_Data`

## How to Run the Project

**Visual Studio 2022**

1. Clone or download this repository.
2. Open the solution file:

   `MyBlazorApp.sln`

3. Restore all NuGet packages.
4. Set the startup project to:

   `MyBlazorApp`

5. By default, the sample attaches `MyBlazorApp/App_Data/NORTHWND.MDF` to SQL Server LocalDB, so no path change is needed. To use another SQL Server, set the `TreeViewConnectionString` environment variable, or update the connection string in the following file:

   `MyBlazorApp/DataAccess/OrganizationContext.cs`

6. Build the solution.
7. Run the application using `Ctrl+F5`.
8. Open the application URL displayed by Visual Studio after launch and verify that the TreeView supports add, edit, and delete operations through the context menu.

**Visual Studio Code**

1. Open the repository folder in Visual Studio Code.
2. Open the integrated terminal.
3. Navigate to the Blazor Web App (server) project directory.

```bash
cd MyBlazorApp
```

4. Ensure the referenced SQL Server database is available. To use a different SQL Server instead of LocalDB, set the `TreeViewConnectionString` environment variable, or update the connection string in `MyBlazorApp/DataAccess/OrganizationContext.cs`.

5. Restore NuGet packages.

```bash
dotnet restore
```

6. Run the project.

```bash
dotnet run
```

7. Open the local application URL displayed in the terminal after the application starts.

## Project Structure

`MyBlazorApp.Client/Pages/Home.razor` — runs in the interactive WebAssembly render mode and hosts the Syncfusion TreeView, context menu integration, and client-side CRUD interactions.

`MyBlazorApp.Client/Program.cs` — registers the Syncfusion Blazor services for the WebAssembly client.

`MyBlazorApp/Program.cs` — registers the services, Entity Framework context, Web API controllers, and the interactive WebAssembly render mode.

`MyBlazorApp/Components/App.razor` — root component that references the theme stylesheet and scripts.

`MyBlazorApp/Controllers/OrganizationController.cs` — exposes Entity Framework-backed CRUD endpoints consumed by the client application.

`MyBlazorApp/DataAccess/*.cs` — Entity Framework context, data model, and data-access layer.

`MyBlazorApp/App_Data/NORTHWND.MDF` — database file attached to LocalDB by default.

## Support and Feedback

- For general product questions, visit the [Syncfusion Community Forum](https://www.syncfusion.com/forums) or [Syncfusion Support](https://www.syncfusion.com/support).
- To report an issue specific to this sample, open a GitHub issue in this repository.
- Official documentation: https://blazor.syncfusion.com/documentation/treeview/data-binding/#entity-framework

## License

This is a Syncfusion sample project provided to demonstrate product usage. Review the [Syncfusion license terms](https://www.syncfusion.com/sales/pricing?category=ui-components) before using Syncfusion components in your own applications.