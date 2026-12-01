CREATE TABLE form_elements_textarea_attributes (
    element_id           INTEGER NOT NULL,
    regex_pattern        TEXT NOT NULL DEFAULT '',
    regex_validation_message VARCHAR(255) NOT NULL,
    min_length           INTEGER NOT NULL DEFAULT 0,
    max_length           INTEGER NOT NULL DEFAULT 0,
    CONSTRAINT pk_form_elements_textarea_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_textarea_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
