CREATE OR REPLACE FUNCTION update_status_id()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE form_entries
    SET
        status_id = NEW.status_id,
        last_change_user_id = NEW.user_id,
        last_change = CURRENT_TIMESTAMP
    WHERE entry_id = NEW.entry_id;

    RETURN NEW;
END;
$$;

CREATE TRIGGER update_status_id
AFTER INSERT ON form_entry_history
FOR EACH ROW
EXECUTE FUNCTION update_status_id();
