CREATE TABLE form_entries_table_elements (
    table_row_number                INTEGER NOT NULL,
    table_parent_element_id         INTEGER NOT NULL,
    entry_id                        INTEGER NOT NULL,
    element_id                      INTEGER NOT NULL,
    value_boolean                   BOOLEAN NOT NULL DEFAULT FALSE,
    value_string                    TEXT NOT NULL DEFAULT '',
    value_number                    DECIMAL(15,5) DEFAULT 0.00000,
    value_date                      DATE NULL DEFAULT NULL,
    CONSTRAINT pk_form_entries_table_elements PRIMARY KEY (table_row_number, table_parent_element_id, entry_id, element_id),
    CONSTRAINT fk_form_entries_table_elements_parent_element_id FOREIGN KEY (table_parent_element_id) REFERENCES form_elements(element_id),
    CONSTRAINT fk_form_entries_table_elements_entry_id FOREIGN KEY (entry_id) REFERENCES form_entries(entry_id),
    CONSTRAINT fk_form_entries_table_elements_element_id FOREIGN KEY (element_id) REFERENCES form_elements(element_id)
);
