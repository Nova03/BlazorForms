CREATE TABLE form_elements_table_attributes (
    element_id           INTEGER NOT NULL,
    allow_add_rows       BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT pk_form_elements_table_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_table_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
