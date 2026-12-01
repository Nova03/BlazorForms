CREATE TABLE form_entries_elements (
    entry_id             INTEGER NOT NULL,
    form_id              INTEGER NOT NULL,
    element_id           INTEGER NOT NULL,
    value_boolean        BOOLEAN NOT NULL DEFAULT FALSE,
    value_string         TEXT NOT NULL DEFAULT '',
    value_number         DECIMAL(15,5) DEFAULT 0.00000,
    value_date           DATE NULL DEFAULT NULL,
    value_data           BYTEA NULL DEFAULT NULL,
    CONSTRAINT pk_form_entries_elements PRIMARY KEY (entry_id, form_id, element_id),
    CONSTRAINT fk_form_entries_elements_entry_id FOREIGN KEY (entry_id) REFERENCES form_entries(entry_id),
    CONSTRAINT fk_form_entries_elements_form_id FOREIGN KEY (form_id) REFERENCES forms(form_id),
    CONSTRAINT fk_form_entries_elements_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
