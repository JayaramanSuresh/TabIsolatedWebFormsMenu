# Dynamic three-level navigation - ASP.NET Web Forms / Visual Studio 2022

This classic ASP.NET Web Application targets .NET Framework 4.8 and demonstrates a database-driven navigation layout:

- **Level 1:** top horizontal icon buttons, one per `ParentMenu` record.
- **Level 2:** bold items in the left sidebar for the selected Level 1 module. A Level 2 item can navigate directly when it has a URL, or expand when its URL is `#` and it has Level 3 children.
- **Level 3:** nested left-sidebar links that navigate to their respective ASPX pages.
- Selecting another Level 1 icon dynamically changes the visible Level 2/Level 3 navigation group.
- Selected module, selected item, and expanded groups are stored in browser `sessionStorage`, so each browser tab has independent menu state. No menu state is stored in ASP.NET Session.

## Open and run
1. Install Visual Studio 2022 with the **ASP.NET and web development** workload and the .NET Framework 4.8 Developer/Targeting Pack.
2. Extract the ZIP and open `TabIsolatedWebFormsMenu.sln` using **File > Open > Project/Solution**.
3. For a new database, run `Database/MenuSchema.sql` in SSMS. For an existing database with the previous two-table schema, run `Database/UpgradeExistingMenuSchema.sql` instead.
4. Update the `DBConnection` connection string in `Web.config` for your SQL Server instance and database.
5. Set `Dashboard.aspx` as the start page and run using IIS Express.

## Database structure

- `ParentMenu`: one row per Level 1 top icon. `ParentIcon` contains a Bootstrap Icons class suffix such as `bi-people` or `bi-gear`.
- `ChildMenu`: `ParentChildID IS NULL` identifies Level 2 rows. A row whose `ParentChildID` references a Level 2 row is a Level 3 item.
- `ParentID` associates every child row with its Level 1 module.
- Set a Level 2 row's `ChildURL` to a page path to make it navigate directly. Set it to `#` and add child rows to make it expandable.
- Level 3 rows should have a valid page path in `ChildURL`.

The rendering method is recursive, so additional nested levels can also be rendered, although the requested sample behaviour is Level 1/2/3.

## Tab isolation

The menu state key is scoped to the application root and saved in `sessionStorage`. It is deliberately not saved in `localStorage` or ASP.NET Session. A separate tab therefore maintains its own selected top icon and expanded sidebar groups.

## Notes

- Bootstrap 5 and Bootstrap Icons are referenced from jsDelivr CDNs. An internet connection is required for those styles/icons unless the assets are downloaded and hosted locally.
- This sample has not been compiled against your local SQL Server or deployed environment. Update connection details and verify page names before running.
- For production, validate menu URLs and enforce authorization on every destination page; hiding a menu item is not an authorization control.
