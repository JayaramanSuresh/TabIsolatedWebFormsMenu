/* Fresh database schema for the three-level navigation sample. */
CREATE TABLE dbo.ParentMenu
(
    ParentID     INT            NOT NULL PRIMARY KEY,
    ParentName   NVARCHAR(100)  NOT NULL,
    ParentURL    NVARCHAR(250)  NULL,
    ParentIcon   NVARCHAR(80)   NOT NULL CONSTRAINT DF_ParentMenu_ParentIcon DEFAULT (N'bi-grid'),
    IsActive     BIT            NOT NULL CONSTRAINT DF_ParentMenu_IsActive DEFAULT (1),
    DisplayOrder INT            NOT NULL CONSTRAINT DF_ParentMenu_DisplayOrder DEFAULT (0)
);

CREATE TABLE dbo.ChildMenu
(
    ChildID       INT            NOT NULL PRIMARY KEY,
    ParentID      INT            NOT NULL,
    ParentChildID INT            NULL,
    ChildName     NVARCHAR(100)  NOT NULL,
    ChildURL      NVARCHAR(250)  NULL,
    IsActive      BIT            NOT NULL CONSTRAINT DF_ChildMenu_IsActive DEFAULT (1),
    DisplayOrder  INT            NOT NULL CONSTRAINT DF_ChildMenu_DisplayOrder DEFAULT (0),
    CONSTRAINT FK_ChildMenu_ParentMenu FOREIGN KEY (ParentID) REFERENCES dbo.ParentMenu(ParentID),
    CONSTRAINT FK_ChildMenu_ParentChild FOREIGN KEY (ParentChildID) REFERENCES dbo.ChildMenu(ChildID)
);

/* Level 1: top icons. ParentIcon uses Bootstrap Icons names, e.g. bi-people. */
INSERT INTO dbo.ParentMenu (ParentID, ParentName, ParentURL, ParentIcon, IsActive, DisplayOrder)
VALUES
(1, N'Administration', N'#', N'bi-people', 1, 1),
(2, N'Reports',        N'#', N'bi-bar-chart-line', 1, 2),
(3, N'Settings',       N'#', N'bi-gear', 1, 3);

/* Level 2: rows with ParentChildID = NULL.
   Level 3: rows whose ParentChildID points to their Level 2 row. */
INSERT INTO dbo.ChildMenu
(ChildID, ParentID, ParentChildID, ChildName, ChildURL, IsActive, DisplayOrder)
VALUES
(101, 1, NULL, N'User Management',  N'#',                    1, 1),
(102, 1, NULL, N'Role Management',  N'#',                    1, 2),
(103, 1, 101,  N'Create User',      N'CreateUser.aspx',      1, 1),
(104, 1, 101,  N'View User',        N'ViewUser.aspx',        1, 2),
(105, 1, 102,  N'Create Role',      N'CreateRole.aspx',      1, 1),
(106, 1, 102,  N'Role Permissions', N'RolePermissions.aspx', 1, 2),
(201, 2, NULL, N'Sales Report',     N'SalesReport.aspx',     1, 1),
(202, 2, NULL, N'Purchase Report',  N'PurchaseReport.aspx',  1, 2),
(203, 2, NULL, N'Operations',       N'#',                    1, 3),
(204, 2, 203,  N'Activity Report',  N'SalesReport.aspx',     1, 1),
(205, 2, 203,  N'Audit Report',     N'PurchaseReport.aspx',  1, 2),
(301, 3, NULL, N'Application Setup',N'#',                    1, 1),
(302, 3, 301,  N'General Settings', N'Dashboard.aspx',       1, 1);
