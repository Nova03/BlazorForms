CREATE TABLE form_elements_checkbox_attributes (
    element_id           INTEGER NOT NULL,
    CONSTRAINT pk_form_elements_checkbox_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_checkbox_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
