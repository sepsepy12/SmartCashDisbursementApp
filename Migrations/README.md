# Database migrations

These scripts are incremental changes to an existing `smart_cash_db` schema. They are not a baseline schema and cannot create the entire application database from an empty MariaDB instance.

## Current scripts

Apply these only after the original schema has created the referenced tables and columns:

1. `Phase1AdministratorDepositAuthorization.sql` — adds/normalizes `users.role` and `users.is_active`.
2. `Phase2EDepositAuthorizationHistory.sql` — adds the administrator reference to `transactions` and its index/foreign key.
3. `Phase2GSystemActivityLogs.sql` — creates `admin_activity_logs` when absent and adds its foreign keys to an existing table when possible. If orphan user IDs exist, the affected constraint is skipped and the migration prints a notice; review those rows before rerunning.

## Prerequisites

The baseline schema must already include at least the `users` table with its primary key and RFID/password/name fields, and the `transactions` table with the columns expected by the application. The exact full baseline definition is not present in this repository, so do not treat these migration files as a complete fresh-install procedure.

Back up the database before applying migrations. Apply scripts in the order above and verify each script completes successfully before continuing.
