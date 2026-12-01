CREATE TABLE form_managers (
    form_id              INTEGER NOT NULL,
    [user_id]            VARCHAR(255) NOT NULL,
    receive_email        BOOLEAN NOT NULL,
    can_approve          BOOLEAN NOT NULL,
    status_change_notification_default          BOOLEAN NOT NULL,
    CONSTRAINT pk_form_managers PRIMARY KEY (form_id, [user_id]),
    CONSTRAINT fk_form_managers_form_id FOREIGN KEY (form_id) REFERENCES forms(form_id),
    CONSTRAINT fk_form_managers_user_id FOREIGN KEY ([user_id]) REFERENCES users([user_id]),
);
