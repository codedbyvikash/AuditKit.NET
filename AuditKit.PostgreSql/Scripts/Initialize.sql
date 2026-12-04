-- Create the audit schema.
CREATE SCHEMA IF NOT EXISTS audit;

-- Create the entity audit log table.
CREATE TABLE IF NOT EXISTS audit.audit_logs
(
    id UUID PRIMARY KEY,
    entity_name VARCHAR(256) NOT NULL,
    table_name VARCHAR(256),
    schema_name VARCHAR(128),
    entity_id TEXT,
    operation INTEGER NOT NULL,

    old_values JSONB,
    new_values JSONB,
    changed_properties JSONB,

    user_id VARCHAR(256),
    user_name VARCHAR(256),
    tenant_id VARCHAR(256),
    correlation_id VARCHAR(256),
    ip_address VARCHAR(64),
    application_name VARCHAR(256),

    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Create indexes for audit log searches.
CREATE INDEX IF NOT EXISTS ix_audit_logs_created_at
    ON audit.audit_logs (created_at DESC);

CREATE INDEX IF NOT EXISTS ix_audit_logs_entity_name
    ON audit.audit_logs (entity_name);

CREATE INDEX IF NOT EXISTS ix_audit_logs_user_id
    ON audit.audit_logs (user_id);

CREATE INDEX IF NOT EXISTS ix_audit_logs_correlation_id
    ON audit.audit_logs (correlation_id);


-- Create the API request and response log table.
CREATE TABLE IF NOT EXISTS audit.api_logs
(
    id UUID PRIMARY KEY,
    method VARCHAR(32) NOT NULL,
    path TEXT NOT NULL,
    query_string TEXT,

    request_headers JSONB,
    request_body TEXT,
    response_headers JSONB,
    response_body TEXT,

    status_code INTEGER NOT NULL,
    duration_ms BIGINT NOT NULL,
    is_success BOOLEAN NOT NULL,
    error_message TEXT,

    user_id VARCHAR(256),
    user_name VARCHAR(256),
    tenant_id VARCHAR(256),
    ip_address VARCHAR(64),
    user_agent TEXT,
    correlation_id VARCHAR(256),
    application_name VARCHAR(256),

    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Create indexes for API log searches.
CREATE INDEX IF NOT EXISTS ix_api_logs_created_at
    ON audit.api_logs (created_at DESC);

CREATE INDEX IF NOT EXISTS ix_api_logs_status_code
    ON audit.api_logs (status_code);

CREATE INDEX IF NOT EXISTS ix_api_logs_user_id
    ON audit.api_logs (user_id);

CREATE INDEX IF NOT EXISTS ix_api_logs_correlation_id
    ON audit.api_logs (correlation_id);