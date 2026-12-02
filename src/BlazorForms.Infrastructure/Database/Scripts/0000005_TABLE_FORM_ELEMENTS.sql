CREATE TABLE form_elements (
    element_id               UUID NOT NULL,
    form_id                  UUID NOT NULL,
    row_id                   UUID NOT NULL,
    column_id                UUID NOT NULL,
    table_parent_element_id  UUID NOT NULL DEFAULT 0,
    name                     TEXT NOT NULL,
    type                     VARCHAR(20) NOT NULL,
    is_active                SMALLINT NOT NULL DEFAULT 0,
    is_required              SMALLINT NOT NULL DEFAULT 0,
    reset_on_copy            SMALLINT NOT NULL DEFAULT 0,
    rule_type                VARCHAR(20) NOT NULL,
    sort_order               INTEGER NOT NULL DEFAULT 0,
    CONSTRAINT pk_form_elements PRIMARY KEY (element_id)
);
