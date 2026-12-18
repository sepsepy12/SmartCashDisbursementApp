# Complete MariaDB Schema Reference

> Documentation only: this file is not a migration and contains no executable SQL statements. Run the existing SQL files in `Migrations` only after reviewing the prerequisites below.

## Database

`smart_cash_db`

## Baseline tables inferred from the application

The original baseline schema is not stored in this repository. The following DDL is a reference model reconstructed from all application queries. Types and lengths may need adjustment to match existing data.

```sql
CREATE DATABASE IF NOT EXISTS smart_cash_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE smart_cash_db;

CREATE TABLE IF NOT EXISTS users (
  id INT NOT NULL AUTO_INCREMENT,
  rfid_uid VARCHAR(64) NOT NULL,
  password_hash VARCHAR(255) NOT NULL,
  full_name VARCHAR(255) NOT NULL,
  role VARCHAR(20) NOT NULL DEFAULT 'user',
  is_active BOOLEAN NOT NULL DEFAULT TRUE,
  PRIMARY KEY (id),
  UNIQUE KEY uq_users_rfid_uid (rfid_uid),
  CONSTRAINT chk_users_role CHECK (role IN ('user', 'admin'))
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS budget_categories (
  bc_id INT NOT NULL AUTO_INCREMENT,
  user_id INT NOT NULL,
  category_name VARCHAR(100) NOT NULL,
  allocated_amount DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (bc_id),
  UNIQUE KEY uq_budget_categories_user_name (user_id, category_name),
  CONSTRAINT fk_budget_categories_user
	FOREIGN KEY (user_id) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS transactions (
  id INT NOT NULL AUTO_INCREMENT,
  user_id INT NOT NULL,
  category_id INT NULL,
  type VARCHAR(20) NOT NULL,
  amount DECIMAL(12,2) NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  authorized_by_user_id INT NULL,
  PRIMARY KEY (id),
  INDEX idx_transactions_user_id (user_id),
  INDEX idx_transactions_category_id (category_id),
  INDEX idx_transactions_type (type),
  INDEX idx_transactions_created_at (created_at),
  INDEX idx_transactions_authorized_by_user_id (authorized_by_user_id),
  CONSTRAINT fk_transactions_user
	FOREIGN KEY (user_id) REFERENCES users(id),
  CONSTRAINT fk_transactions_category
	FOREIGN KEY (category_id) REFERENCES budget_categories(bc_id),
  CONSTRAINT fk_transactions_authorized_by
	FOREIGN KEY (authorized_by_user_id) REFERENCES users(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS goals (
  goals_id INT NOT NULL AUTO_INCREMENT,
  user_id INT NOT NULL,
  category_id INT NOT NULL,
  target_amount DECIMAL(12,2) NOT NULL,
  target_date DATE NOT NULL,
  PRIMARY KEY (goals_id),
  INDEX idx_goals_user_category (user_id, category_id),
  INDEX idx_goals_target_date (target_date),
  CONSTRAINT fk_goals_user
	FOREIGN KEY (user_id) REFERENCES users(id),
  CONSTRAINT fk_goals_category
	FOREIGN KEY (category_id) REFERENCES budget_categories(bc_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS admin_activity_logs (
  id INT NOT NULL AUTO_INCREMENT,
  admin_user_id INT NOT NULL,
  action_type VARCHAR(50) NOT NULL,
  target_user_id INT NULL,
  description VARCHAR(255) NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  INDEX idx_admin_activity_logs_admin_user_id (admin_user_id),
  INDEX idx_admin_activity_logs_target_user_id (target_user_id),
  INDEX idx_admin_activity_logs_created_at (created_at),
  CONSTRAINT fk_admin_activity_logs_admin_user
	FOREIGN KEY (admin_user_id) REFERENCES users(id),
  CONSTRAINT fk_admin_activity_logs_target_user
	FOREIGN KEY (target_user_id) REFERENCES users(id)
) ENGINE=InnoDB;
```

## Incremental column and constraint additions

Use these only when the corresponding baseline table and referenced tables already exist. The repository already contains safer incremental scripts for the administrator, authorization history, and activity-log features.

```sql
ALTER TABLE users
  ADD COLUMN IF NOT EXISTS role VARCHAR(20) NOT NULL DEFAULT 'user',
  ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE;

ALTER TABLE transactions
  ADD COLUMN IF NOT EXISTS authorized_by_user_id INT NULL;

ALTER TABLE transactions
  ADD INDEX IF NOT EXISTS idx_transactions_authorized_by_user_id (authorized_by_user_id);

ALTER TABLE transactions
  ADD CONSTRAINT IF NOT EXISTS fk_transactions_authorized_by_user_id
  FOREIGN KEY (authorized_by_user_id) REFERENCES users(id);
```

## Data normalization

```sql
UPDATE users
SET role = 'user'
WHERE role IS NULL
   OR role NOT IN ('user', 'admin');

UPDATE users
SET is_active = TRUE
WHERE is_active IS NULL;

ALTER TABLE users
  MODIFY COLUMN role VARCHAR(20) NOT NULL DEFAULT 'user',
  MODIFY COLUMN is_active BOOLEAN NOT NULL DEFAULT TRUE;
```

## Application operations required

The application also requires the following SQL operation types:

```sql
-- Login and RFID lookup
SELECT id, password_hash, full_name, role, is_active
FROM users
WHERE rfid_uid = ?;

-- Account creation
INSERT INTO users (rfid_uid, password_hash, full_name, role, is_active)
VALUES (?, ?, ?, ?, ?);

-- Account activation/deactivation
UPDATE users
SET is_active = ?
WHERE id = ? AND BINARY role = BINARY 'user';

-- Budget category lookup and creation
SELECT bc_id
FROM budget_categories
WHERE user_id = ? AND category_name = ?;

INSERT INTO budget_categories (user_id, category_name, allocated_amount)
VALUES (?, ?, 0);

-- Deposit and withdrawal category balance updates
UPDATE budget_categories
SET allocated_amount = allocated_amount + ?
WHERE user_id = ? AND bc_id = ?;

UPDATE budget_categories
SET allocated_amount = allocated_amount - ?
WHERE user_id = ? AND bc_id = ? AND allocated_amount >= ?;

-- Transaction creation
INSERT INTO transactions
  (user_id, category_id, type, amount, authorized_by_user_id)
VALUES (?, ?, ?, ?, ?);

-- Goal lookup, update, and creation
SELECT goals_id
FROM goals
WHERE user_id = ? AND category_id = ?
ORDER BY goals_id DESC
LIMIT 1
FOR UPDATE;

UPDATE goals
SET target_amount = ?, target_date = ?
WHERE goals_id = ? AND user_id = ? AND category_id = ?;

INSERT INTO goals (user_id, category_id, target_amount, target_date)
VALUES (?, ?, ?, ?);

-- Administrator activity log
INSERT INTO admin_activity_logs
  (admin_user_id, action_type, target_user_id, description)
VALUES (?, ?, ?, ?);
```

## Recommended indexes for application queries

```sql
CREATE INDEX IF NOT EXISTS idx_users_role ON users(role);
CREATE INDEX IF NOT EXISTS idx_users_is_active ON users(is_active);
CREATE INDEX IF NOT EXISTS idx_budget_categories_user ON budget_categories(user_id);
CREATE INDEX IF NOT EXISTS idx_goals_user ON goals(user_id);
CREATE INDEX IF NOT EXISTS idx_goals_category ON goals(category_id);
```

## Pre-deployment checks

- Back up `smart_cash_db` before making schema changes.
- Confirm the existing primary and foreign-key types match (`INT` for all referenced user and category IDs).
- Remove or resolve orphaned foreign-key rows before adding foreign-key constraints.
- Apply the existing scripts in `Phase1AdministratorDepositAuthorization.sql`, `Phase2EDepositAuthorizationHistory.sql`, and `Phase2GSystemActivityLogs.sql` after the baseline prerequisites are confirmed.
- Use the existing `.sql` migration files for actual changes; this document is for review and documentation only.
