CREATE TABLE dbo.ParentMenu
(
    ParentID     INT            NOT NULL PRIMARY KEY,
    ParentName   NVARCHAR(100)  NOT NULL,
    ParentURL    NVARCHAR(250)  NULL,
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

    CONSTRAINT FK_ChildMenu_ParentMenu
        FOREIGN KEY (ParentID) REFERENCES dbo.ParentMenu(ParentID),

    CONSTRAINT FK_ChildMenu_ParentChild
        FOREIGN KEY (ParentChildID) REFERENCES dbo.ChildMenu(ChildID)
);

-- Example data
INSERT INTO dbo.ParentMenu (ParentID, ParentName, ParentURL, IsActive, DisplayOrder)
VALUES
(1, N'Administration', N'#', 1, 1),
(2, N'Reports',        N'#', 1, 2);

INSERT INTO dbo.ChildMenu
(ChildID, ParentID, ParentChildID, ChildName, ChildURL, IsActive, DisplayOrder)
VALUES
(101, 1, NULL, N'User Management',  N'#',               1, 1),
(102, 1, NULL, N'Role Management',  N'#',               1, 2),
(103, 1, 101,  N'Create User',      N'CreateUser.aspx', 1, 1),
(104, 1, 101,  N'View User',        N'ViewUser.aspx',   1, 2),
(105, 1, 102,  N'Create Role',      N'CreateRole.aspx', 1, 1),
(106, 1, 105,  N'Role Permissions', N'RolePermissions.aspx', 1, 1),
(201, 2, NULL, N'Sales Report',     N'SalesReport.aspx', 1, 1),
(202, 2, NULL, N'Purchase Report',  N'PurchaseReport.aspx', 1, 2);
