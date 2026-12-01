CREATE TABLE form_entry_history_notify (
    history_id                      INTEGER NOT NULL,
    [user_id]                       INTEGER NOT NULL,
    notify                          BOOLEAN NOT NULL DEFAULT FALSE
    CONSTRAINT pk_form_entry_history_notify PRIMARY KEY (history_id),
    CONSTRAINT fk_form_entry_history_notify_history_id FOREIGN KEY (history_id) REFERENCES form_entry_history(history_id),
    CONSTRAINT fk_form_entry_history_notify_user_id FOREIGN KEY ([user_id]) REFERENCES users([user_id])
);
