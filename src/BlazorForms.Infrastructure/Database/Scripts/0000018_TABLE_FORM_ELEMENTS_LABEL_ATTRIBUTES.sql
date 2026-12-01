CREATE TABLE form_elements_label_attributes (
    element_id           INTEGER NOT NULL,
    [description]        TEXT NOT NULL,
    show_on_pdf          BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_form_elements_label_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_label_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
