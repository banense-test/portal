-- 0001_baseline.sql — Portal baseline schema. PostgreSQL 18 (CON-013). Run once, inside one transaction.
BEGIN;

CREATE TABLE worker_category_link (
    ad_user_id  text NOT NULL,
    category    text NOT NULL,
    CONSTRAINT worker_category_link_pk PRIMARY KEY (ad_user_id),
    CONSTRAINT ck_worker_category_link_category
        CHECK (category IN ('Full-time', 'Part-time', 'Contractor', 'Intern'))
);

CREATE TABLE news_item (
    news_item_id     bigint      GENERATED ALWAYS AS IDENTITY,
    title            text        NOT NULL,
    body             text        NOT NULL,
    news_category    text        NOT NULL,
    published_at_utc timestamptz NOT NULL,
    is_published     boolean     NOT NULL DEFAULT false,
    is_featured      boolean     NOT NULL DEFAULT false,
    CONSTRAINT news_item_pk PRIMARY KEY (news_item_id),
    CONSTRAINT ck_news_item_title_not_blank CHECK (btrim(title) <> ''),
    CONSTRAINT ck_news_item_body_not_blank  CHECK (btrim(body) <> ''),
    CONSTRAINT ck_news_item_category
        CHECK (news_category IN ('General', 'HR', 'IT', 'Events')),
    CONSTRAINT ck_news_item_unpublished_not_featured
        CHECK (is_published OR NOT is_featured)
);

CREATE UNIQUE INDEX ux_news_item_featured
    ON news_item (is_featured) WHERE is_featured;
CREATE INDEX ix_news_item_published
    ON news_item (published_at_utc DESC, news_item_id DESC) WHERE is_published;
CREATE INDEX ix_news_item_published_category
    ON news_item (news_category, published_at_utc DESC, news_item_id DESC) WHERE is_published;

CREATE TABLE clocking_record (
    clocking_id            bigint      GENERATED ALWAYS AS IDENTITY,
    employee_account       text        NOT NULL,
    calendar_date          date        NOT NULL,
    kind                   text        NOT NULL,
    pressed_at_utc         timestamptz NOT NULL,
    idempotency_key        uuid        NULL,
    is_correction          boolean     NOT NULL DEFAULT false,
    supersedes_clocking_id bigint      NULL,
    CONSTRAINT clocking_record_pk PRIMARY KEY (clocking_id),
    CONSTRAINT fk_clocking_supersedes FOREIGN KEY (supersedes_clocking_id)
        REFERENCES clocking_record (clocking_id) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT ck_clocking_kind CHECK (kind IN ('ClockIn', 'ClockOut')),
    CONSTRAINT ck_clocking_key_matches_origin
        CHECK ((is_correction AND idempotency_key IS NULL)
            OR (NOT is_correction AND idempotency_key IS NOT NULL)),
    CONSTRAINT ck_clocking_no_self_supersede
        CHECK (supersedes_clocking_id IS DISTINCT FROM clocking_id)
);

CREATE UNIQUE INDEX ux_clocking_idempotency_key
    ON clocking_record (idempotency_key) WHERE idempotency_key IS NOT NULL;
CREATE UNIQUE INDEX ux_clocking_supersedes
    ON clocking_record (supersedes_clocking_id) WHERE supersedes_clocking_id IS NOT NULL;
CREATE UNIQUE INDEX ux_clocking_root
    ON clocking_record (employee_account, calendar_date, kind)
    WHERE supersedes_clocking_id IS NULL;
CREATE INDEX ix_clocking_employee_date
    ON clocking_record (employee_account, calendar_date)
    INCLUDE (kind, pressed_at_utc, is_correction, supersedes_clocking_id);
CREATE INDEX ix_clocking_calendar_date
    ON clocking_record (calendar_date)
    INCLUDE (employee_account, kind, pressed_at_utc, is_correction, supersedes_clocking_id);

CREATE TABLE audit_record (
    audit_record_id       bigint      GENERATED ALWAYS AS IDENTITY,
    event                 text        NOT NULL,
    actor_account         text        NOT NULL,
    occurred_at_utc       timestamptz NOT NULL,
    previous_value        text        NULL,
    reason                text        NULL,
    subject_news_item_id  bigint      NULL,
    subject_ad_user_id    text        NULL,
    subject_calendar_date date        NULL,
    CONSTRAINT audit_record_pk PRIMARY KEY (audit_record_id),
    CONSTRAINT fk_audit_news_item FOREIGN KEY (subject_news_item_id)
        REFERENCES news_item (news_item_id) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT ck_audit_event CHECK (event IN
        ('NewsPublished', 'NewsEdited', 'NewsUnpublished', 'CategoryChanged', 'ClockingCorrected')),
    CONSTRAINT ck_audit_subject CHECK (
           (event IN ('NewsPublished', 'NewsEdited', 'NewsUnpublished')
              AND subject_news_item_id IS NOT NULL
              AND subject_ad_user_id IS NULL AND subject_calendar_date IS NULL)
        OR (event = 'CategoryChanged'
              AND subject_ad_user_id IS NOT NULL
              AND subject_news_item_id IS NULL AND subject_calendar_date IS NULL)
        OR (event = 'ClockingCorrected'
              AND subject_ad_user_id IS NOT NULL AND subject_calendar_date IS NOT NULL
              AND subject_news_item_id IS NULL)),
    CONSTRAINT ck_audit_clocking_carries_value_and_reason CHECK (
        (event = 'ClockingCorrected' AND previous_value IS NOT NULL AND reason IS NOT NULL)
     OR (event <> 'ClockingCorrected' AND previous_value IS NULL AND reason IS NULL))
);

CREATE TABLE schema_migration (
    version        text PRIMARY KEY,
    applied_at_utc timestamptz NOT NULL DEFAULT now()
);

-- The day rule and the supersession rule hold for every write path (CON-001, SS-04, SS-12).
CREATE FUNCTION clocking_record_guard() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE
    target clocking_record;
BEGIN
    IF NEW.calendar_date <> (NEW.pressed_at_utc AT TIME ZONE 'Europe/Madrid')::date THEN
        RAISE EXCEPTION 'calendar_date % is not the Europe/Madrid date of %',
            NEW.calendar_date, NEW.pressed_at_utc USING ERRCODE = '23514';
    END IF;

    IF NEW.supersedes_clocking_id IS NOT NULL THEN
        SELECT * INTO target FROM clocking_record WHERE clocking_id = NEW.supersedes_clocking_id;
        IF target.clocking_id IS NULL THEN
            RAISE EXCEPTION 'superseded clocking % does not exist', NEW.supersedes_clocking_id
                USING ERRCODE = '23503';
        END IF;
        IF target.employee_account <> NEW.employee_account
           OR target.calendar_date <> NEW.calendar_date
           OR target.kind <> NEW.kind THEN
            RAISE EXCEPTION 'a correction must supersede a row of the same employee, date and kind'
                USING ERRCODE = '23514';
        END IF;
    END IF;

    IF NOT NEW.is_correction AND NEW.kind = 'ClockOut' THEN
        IF NOT EXISTS (SELECT 1 FROM clocking_record c
                        WHERE c.employee_account = NEW.employee_account
                          AND c.calendar_date    = NEW.calendar_date
                          AND c.kind             = 'ClockIn') THEN
            RAISE EXCEPTION 'a ClockOut requires a ClockIn on the same calendar date (CON-001)'
                USING ERRCODE = '23514';
        END IF;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_clocking_record_guard
    BEFORE INSERT ON clocking_record
    FOR EACH ROW EXECUTE FUNCTION clocking_record_guard();

-- The at-most-one-featured rule holds for every write path (CON-003, SS-06).
CREATE FUNCTION news_item_featured_clear() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF NEW.is_featured AND NOT NEW.is_published THEN
        RAISE EXCEPTION 'an unpublished news item cannot be featured (CON-003)' USING ERRCODE = '23514';
    END IF;

    IF NEW.is_featured AND (TG_OP = 'INSERT' OR NOT OLD.is_featured) THEN
        UPDATE news_item SET is_featured = false
         WHERE is_featured AND news_item_id <> NEW.news_item_id;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_news_item_featured_clear
    BEFORE INSERT OR UPDATE ON news_item
    FOR EACH ROW EXECUTE FUNCTION news_item_featured_clear();

INSERT INTO schema_migration (version) VALUES ('0001_baseline');

-- Least privilege: the application role cannot do what the constraints forbid (CON-002, CON-004, NFR-003).
-- CON-017: the role exists before the GRANTs. Its login credential comes from configuration —
-- Infrastructure at deployment, the CI runner on the ephemeral PostgreSQL 18 (Issue #8, CON-015) —
-- and is never written in this file. Creating the role is idempotent so a re-run is a no-op.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'portal_app') THEN
        CREATE ROLE portal_app LOGIN;
    END IF;
END
$$;
GRANT SELECT, INSERT                 ON clocking_record       TO portal_app;
GRANT SELECT, INSERT, UPDATE         ON news_item            TO portal_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON worker_category_link TO portal_app;
GRANT SELECT, INSERT                 ON audit_record         TO portal_app;

COMMIT;
