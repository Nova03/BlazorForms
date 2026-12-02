CREATE TABLE forms (
    form_id            UUID NOT NULL,
    name               VARCHAR(50) NOT NULL,
    description        TEXT NOT NULL,
    logo               BYTEA,
    image              BYTEA,
    login_required     SMALLINT NOT NULL DEFAULT 0,
    is_active          SMALLINT NOT NULL DEFAULT 0,
    default_status_id  INTEGER NOT NULL,
    language_id        INTEGER NOT NULL,
    default_name       VARCHAR(50) NOT NULL,
    CONSTRAINT pk_form PRIMARY KEY (form_id)
);
