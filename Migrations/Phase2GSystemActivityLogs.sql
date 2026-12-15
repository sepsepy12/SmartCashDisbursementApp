CREATE TABLE IF NOT EXISTS admin_activity_logs (
	id INT AUTO_INCREMENT PRIMARY KEY,
	admin_user_id INT NOT NULL,
	action_type VARCHAR(50) NOT NULL,
	target_user_id INT NULL,
	description VARCHAR(255) NOT NULL,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	INDEX idx_admin_activity_logs_admin_user_id (admin_user_id),
	INDEX idx_admin_activity_logs_target_user_id (target_user_id),
	INDEX idx_admin_activity_logs_created_at (created_at),
	CONSTRAINT fk_admin_activity_logs_admin_user
		FOREIGN KEY (admin_user_id) REFERENCES users(id),
	CONSTRAINT fk_admin_activity_logs_target_user
		FOREIGN KEY (target_user_id) REFERENCES users(id)
) ENGINE=InnoDB;

-- Existing installations may already have this table without its foreign keys.
-- Add each constraint only when it is absent and all existing rows have a valid user.
SET @admin_user_orphans = (
	SELECT COUNT(*)
	FROM admin_activity_logs log
	LEFT JOIN users u ON u.id = log.admin_user_id
	WHERE u.id IS NULL
);
SET @admin_fk_exists = (
	SELECT COUNT(*)
	FROM information_schema.KEY_COLUMN_USAGE
	WHERE TABLE_SCHEMA = DATABASE()
	  AND TABLE_NAME = 'admin_activity_logs'
	  AND CONSTRAINT_NAME = 'fk_admin_activity_logs_admin_user'
);
SET @sql = IF(
	@admin_fk_exists = 0 AND @admin_user_orphans = 0,
	'ALTER TABLE admin_activity_logs ADD CONSTRAINT fk_admin_activity_logs_admin_user FOREIGN KEY (admin_user_id) REFERENCES users(id)',
	' SELECT ''Admin user FK skipped: constraint exists or orphan admin_user_id values need review.'' AS migration_notice'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SET @target_user_orphans = (
	SELECT COUNT(*)
	FROM admin_activity_logs log
	LEFT JOIN users u ON u.id = log.target_user_id
	WHERE log.target_user_id IS NOT NULL AND u.id IS NULL
);
SET @target_fk_exists = (
	SELECT COUNT(*)
	FROM information_schema.KEY_COLUMN_USAGE
	WHERE TABLE_SCHEMA = DATABASE()
	  AND TABLE_NAME = 'admin_activity_logs'
	  AND CONSTRAINT_NAME = 'fk_admin_activity_logs_target_user'
);
SET @sql = IF(
	@target_fk_exists = 0 AND @target_user_orphans = 0,
	'ALTER TABLE admin_activity_logs ADD CONSTRAINT fk_admin_activity_logs_target_user FOREIGN KEY (target_user_id) REFERENCES users(id)',
	' SELECT ''Target user FK skipped: constraint exists or orphan target_user_id values need review.'' AS migration_notice'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;
