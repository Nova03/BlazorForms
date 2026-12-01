CREATE TABLE form_status_description (
    status_id            INTEGER NOT NULL,
    [name]               VARCHAR(255) NOT NULL,
    [description]        VARCHAR(255) NOT NULL,
    CONSTRAINT pk_form_status_description PRIMARY KEY (status_id),
    CONSTRAINT fk_form_status_description_status_id FOREIGN KEY (status_id) REFERENCES form_status(status_id),
);
