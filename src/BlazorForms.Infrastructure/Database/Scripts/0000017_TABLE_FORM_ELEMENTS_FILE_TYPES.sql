CREATE TABLE form_elements_file_types (
    element_id           INTEGER NOT NULL,
    content_type         VARCHAR(255) NOT NULL,
    CONSTRAINT pk_form_elements_file_types PRIMARY KEY (element_id, content_type),
    CONSTRAINT fk_form_elements_file_types_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
