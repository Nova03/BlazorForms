CREATE TABLE form_columns (
    column_id   UUID NOT NULL,
    form_id     UUID NOT NULL,
    row_id      UUID NOT NULL,
    is_active   SMALLINT NOT NULL DEFAULT 0,
    rule_type   VARCHAR(20) NOT NULL,
    sort_order  INTEGER NOT NULL DEFAULT 0,
    CONSTRAINT pk_form_columns PRIMARY KEY (column_id)
);
