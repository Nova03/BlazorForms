CREATE TABLE user_filter (
    [user_id] INTEGER NOT NULL,
    filter_type VARCHAR(255) NOT NULL,
    [page] VARCHAR(255) NOT NULL,
    serialized TEXT NOT NULL,
    CONSTRAINT pk_user_filter PRIMARY KEY ([user_id], filter_type, [page]),
    CONSTRAINT fk_user_filter FOREIGN KEY ([user_id]) REFERENCES users([user_id])
);
