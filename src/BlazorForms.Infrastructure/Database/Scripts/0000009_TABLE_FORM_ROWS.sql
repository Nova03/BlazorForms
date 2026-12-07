CREATE TABLE form_rows (
    row_id               UUID NOT NULL,
    form_id              UUID NOT NULL,
    is_active            BOOLEAN NOT NULL,
    rule_type            VARCHAR(255) NOT NULL DEFAULT CURRENT_DATE,
    sort_order           INTEGER NOT NULL,
    CONSTRAINT pk_form_rows PRIMARY KEY (row_id)
);
