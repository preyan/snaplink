CREATE TABLE short_links (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    short_code VARCHAR(16) NOT NULL,
    original_url TEXT NOT NULL,
    custom_alias BOOLEAN NOT NULL,
    created_at TIMESTAMPTZ NOT NULL,
    expires_at TIMESTAMPTZ NULL,
    click_count BIGINT NOT NULL
);

CREATE UNIQUE INDEX ix_short_links_short_code ON short_links (short_code);

CREATE TABLE click_events (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    short_link_id BIGINT NOT NULL,
    clicked_at TIMESTAMPTZ NOT NULL,
    referrer TEXT NULL,
    user_agent TEXT NULL,
    CONSTRAINT fk_click_events_short_links_short_link_id
        FOREIGN KEY (short_link_id)
        REFERENCES short_links (id)
        ON DELETE CASCADE
);

CREATE INDEX ix_click_events_short_link_id_clicked_at
    ON click_events (short_link_id, clicked_at DESC);
