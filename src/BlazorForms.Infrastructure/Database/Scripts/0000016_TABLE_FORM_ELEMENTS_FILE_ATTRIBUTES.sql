CREATE TABLE form_elements_file_attributes (
    element_id           INTEGER NOT NULL,
    min_size             INTEGER NOT NULL,
    max_size             INTEGER NOT NULL,
    allow_multiple_files BOOLEAN NOT NULL
    CONSTRAINT pk_form_elements_file_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_file_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
