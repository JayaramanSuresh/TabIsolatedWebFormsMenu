# Visual Studio 2022 - ASP.NET Web Forms project

This is a classic ASP.NET Web Application project for Visual Studio 2022 targeting .NET Framework 4.8.

## Open and run
1. Install Visual Studio 2022 with the **ASP.NET and web development** workload.
2. Ensure the **.NET Framework 4.8 Developer Pack / Targeting Pack** is installed.
3. Extract the ZIP.
4. Open `TabIsolatedWebFormsMenu.sln` in Visual Studio 2022.
5. Run `Database/MenuSchema.sql` against your SQL Server database.
6. Update `Web.config` connection string (`DBConnection`).
7. Set `Dashboard.aspx` as the start page and press F5.

## Menu table relationship
- `ParentMenu.ParentID` is the top-level menu ID.
- `ChildMenu.ParentID` points to the top-level ParentMenu row.
- `ChildMenu.ParentChildID` points to the immediate parent ChildMenu row; NULL means a direct child of ParentMenu.
- The C# code recursively renders any number of child levels.

## Two-tab behaviour
Selected and expanded menu state is stored in browser `sessionStorage`, not ASP.NET Session. The storage key is based on the application root (not the current page), so the state remains available as the user navigates between ASPX pages in that tab. Separate tabs have independent sessionStorage after creation.

## Before production
Replace the sample schema/query with your actual table and column names, configure authentication/authorization, validate menu URLs on the server, and test the project in your environment. This generated source has not been compiled against your SQL Server or existing application.
