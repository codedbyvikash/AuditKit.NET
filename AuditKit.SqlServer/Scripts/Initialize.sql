-- Create the audit schema if it does not exist.
IF SCHEMA_ID(N'audit') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA audit');
END;

-- Create the entity audit log table.
IF OBJECT_ID(N'audit.AuditLogs', N'U') IS NULL
BEGIN
    CREATE TABLE audit.AuditLogs
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        EntityName NVARCHAR(256) NOT NULL,
        TableName NVARCHAR(256) NULL,
        SchemaName NVARCHAR(128) NULL,
        EntityId NVARCHAR(MAX) NULL,
        Operation INT NOT NULL,

        OldValues NVARCHAR(MAX) NULL,
        NewValues NVARCHAR(MAX) NULL,
        ChangedProperties NVARCHAR(MAX) NULL,

        UserId NVARCHAR(256) NULL,
        UserName NVARCHAR(256) NULL,
        TenantId NVARCHAR(256) NULL,
        CorrelationId NVARCHAR(256) NULL,
        IpAddress NVARCHAR(64) NULL,
        ApplicationName NVARCHAR(256) NULL,

        CreatedAt DATETIMEOFFSET NOT NULL
            DEFAULT SYSDATETIMEOFFSET()
    );

    -- Improve audit log search performance.
    CREATE INDEX IX_AuditLogs_CreatedAt
        ON audit.AuditLogs (CreatedAt DESC);

    CREATE INDEX IX_AuditLogs_EntityName
        ON audit.AuditLogs (EntityName);

    CREATE INDEX IX_AuditLogs_UserId
        ON audit.AuditLogs (UserId);

    CREATE INDEX IX_AuditLogs_CorrelationId
        ON audit.AuditLogs (CorrelationId);
END;

-- Create the API request and response log table.
IF OBJECT_ID(N'audit.ApiLogs', N'U') IS NULL
BEGIN
    CREATE TABLE audit.ApiLogs
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        Method NVARCHAR(32) NOT NULL,
        Path NVARCHAR(MAX) NOT NULL,
        QueryString NVARCHAR(MAX) NULL,

        RequestHeaders NVARCHAR(MAX) NULL,
        RequestBody NVARCHAR(MAX) NULL,
        ResponseHeaders NVARCHAR(MAX) NULL,
        ResponseBody NVARCHAR(MAX) NULL,

        StatusCode INT NOT NULL,
        DurationMs BIGINT NOT NULL,
        IsSuccess BIT NOT NULL,
        ErrorMessage NVARCHAR(MAX) NULL,

        UserId NVARCHAR(256) NULL,
        UserName NVARCHAR(256) NULL,
        TenantId NVARCHAR(256) NULL,
        IpAddress NVARCHAR(64) NULL,
        UserAgent NVARCHAR(MAX) NULL,
        CorrelationId NVARCHAR(256) NULL,
        ApplicationName NVARCHAR(256) NULL,

        CreatedAt DATETIMEOFFSET NOT NULL
            DEFAULT SYSDATETIMEOFFSET()
    );

    -- Improve API log search performance.
    CREATE INDEX IX_ApiLogs_CreatedAt
        ON audit.ApiLogs (CreatedAt DESC);

    CREATE INDEX IX_ApiLogs_StatusCode
        ON audit.ApiLogs (StatusCode);

    CREATE INDEX IX_ApiLogs_UserId
        ON audit.ApiLogs (UserId);

    CREATE INDEX IX_ApiLogs_CorrelationId
        ON audit.ApiLogs (CorrelationId);
END;