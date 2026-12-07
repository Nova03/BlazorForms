CREATE TABLE form_to_user (
    form_id              UUID NOT NULL,
    user_id              INTEGER NOT NULL,
    CONSTRAINT pk_form_to_user PRIMARY KEY (form_id, user_id),
    CONSTRAINT fk_form_to_user_form_id FOREIGN KEY (form_id) REFERENCES forms(form_id),
    CONSTRAINT fk_form_to_user_user_id FOREIGN KEY (user_id) REFERENCES users(user_id)
);
