-- 0001_baseline_down.sql — rollback of the baseline. Drops in reverse dependency order.
BEGIN;
DROP TRIGGER IF EXISTS trg_news_item_featured_clear ON news_item;
DROP FUNCTION IF EXISTS news_item_featured_clear();
DROP TRIGGER IF EXISTS trg_clocking_record_guard ON clocking_record;
DROP FUNCTION IF EXISTS clocking_record_guard();
DROP TABLE IF EXISTS audit_record;
DROP TABLE IF EXISTS clocking_record;
DROP TABLE IF EXISTS news_item;
DROP TABLE IF EXISTS worker_category_link;
DROP TABLE IF EXISTS schema_migration;
COMMIT;
