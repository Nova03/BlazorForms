CREATE TABLE form_entries_manager_content (
    entry_id             INTEGER NOT NULL,
    work_user_id         INTEGER NULL DEFAULT NULL,
    note                 VARCHAR(255) NOT NULL,
    CONSTRAINT pk_form_entries_manager_content PRIMARY KEY (entry_id),
    CONSTRAINT fk_form_entries_manager_content_user_id FOREIGN KEY (work_user_id) REFERENCES users([user_id]),
);
