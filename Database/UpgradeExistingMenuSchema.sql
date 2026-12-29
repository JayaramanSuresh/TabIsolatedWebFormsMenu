/* Run this only if ParentMenu and ChildMenu already exist and ParentIcon is missing. */
IF COL_LENGTH('dbo.ParentMenu', 'ParentIcon') IS NULL
BEGIN
    ALTER TABLE dbo.ParentMenu
    ADD ParentIcon NVARCHAR(80) NOT NULL
        CONSTRAINT DF_ParentMenu_ParentIcon DEFAULT (N'bi-grid');
END;
GO

/* Optional examples: assign an icon to each existing Level 1 menu. */
UPDATE dbo.ParentMenu SET ParentIcon = N'bi-people' WHERE ParentID = 1;
UPDATE dbo.ParentMenu SET ParentIcon = N'bi-bar-chart-line' WHERE ParentID = 2;
UPDATE dbo.ParentMenu SET ParentIcon = N'bi-gear' WHERE ParentID = 3;
GO
