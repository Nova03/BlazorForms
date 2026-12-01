CREATE TABLE form_elements_number_attributes (
    element_id           INTEGER NOT NULL,
    decimal_places       INTEGER NOT NULL DEFAULT 0,
    min_value            DECIMAL(15,5) NOT NULL DEFAULT 0.00000,
    max_value            DECIMAL(15,5) NOT NULL DEFAULT 0.00000,
    is_summable          BOOLEAN NOT NULL DEFAULT FALSE,
    default_value        DECIMAL(10,0) NOT NULL, DEFAULT 0,
    CONSTRAINT pk_form_elements_number_attributes PRIMARY KEY (element_id),
    CONSTRAINT fk_form_elements_number_attributes_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
