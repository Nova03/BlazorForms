CREATE TABLE form_elements_date_attributes (
    element_id           INTEGER NOT NULL,
    is_current_date_default BOOLEAN NOT NULL,
    min_value            DATE NULL DEFAULT NULL,
    max_value            DATE NULL DEFAULT NULL
    CONSTRAINT pk_form_elements_date_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_date_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
