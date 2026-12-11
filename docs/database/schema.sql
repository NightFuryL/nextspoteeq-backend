-- NextSpoteeq: структура бази даних (PostgreSQL 14+)
BEGIN;


CREATE EXTENSION IF NOT EXISTS pg_trgm;
-- пошук за частиною назви
--  Користувачі 
CREATE TABLE users (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    email VARCHAR(255) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
-- тільки хеш, не пароль
    theme VARCHAR(5) NOT NULL DEFAULT 'dark' CHECK (theme IN ('dark', 'light')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX users_email_uq ON users (lower(email));
--  Музика 
CREATE TABLE artists (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
name VARCHAR(150) NOT NULL,
    bio TEXT,
    image_url TEXT
);
CREATE TABLE albums (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    artist_id BIGINT NOT NULL REFERENCES artists(id) ON DELETE CASCADE,
    title VARCHAR(200) NOT NULL,
    release_date DATE,
    cover_url TEXT
);
CREATE TABLE genres (
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
name VARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE tracks (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    album_id BIGINT REFERENCES albums(id) ON DELETE CASCADE,
-- NULL = сингл
    genre_id INT REFERENCES genres(id) ON DELETE SET NULL,
    title VARCHAR(200) NOT NULL,
    duration_sec INT NOT NULL CHECK (duration_sec > 0),
    track_number INT CHECK (track_number > 0),
    audio_url TEXT NOT NULL,
    UNIQUE (album_id, track_number)
);
-- Трек може мати кількох виконавців (feat.)
CREATE TABLE track_artists (
    track_id BIGINT NOT NULL REFERENCES tracks(id) ON DELETE CASCADE,
    artist_id BIGINT NOT NULL REFERENCES artists(id) ON DELETE CASCADE,
role VARCHAR(10) NOT NULL DEFAULT 'main' CHECK (role IN ('main', 'feat')),
PRIMARY KEY (track_id, artist_id)
);
--  Плейлисти та вподобання 
CREATE TABLE playlists (
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    title VARCHAR(100) NOT NULL,
    is_public BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE TABLE playlist_tracks (
    playlist_id BIGINT NOT NULL REFERENCES playlists(id) ON DELETE CASCADE,
    track_id BIGINT NOT NULL REFERENCES tracks(id) ON DELETE CASCADE,
    position INT NOT NULL CHECK (position > 0),
    added_at TIMESTAMPTZ NOT NULL DEFAULT now(),
PRIMARY KEY (playlist_id, track_id),
    UNIQUE (playlist_id, position) DEFERRABLE INITIALLY IMMEDIATE
);
-- Збереження треку в один клік
CREATE TABLE liked_tracks (
user_id BIGINT NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    track_id BIGINT NOT NULL REFERENCES tracks(id) ON DELETE CASCADE,
    liked_at TIMESTAMPTZ NOT NULL DEFAULT now(),
PRIMARY KEY (user_id, track_id)
);
--  Подкасти    
CREATE TABLE podcasts (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title text NOT NULL CHECK (btrim(title) <> ''),
    author text NOT NULL CHECK (btrim(author) <> ''),
description text
);
CREATE TABLE podcast_episodes (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    podcast_id bigint NOT NULL REFERENCES podcasts (id) ON DELETE CASCADE,
    title text NOT NULL CHECK (btrim(title) <> ''),
    published_at timestamptz,
    duration_seconds integer NOT NULL CHECK (duration_seconds > 0),
    audio_url text NOT NULL CHECK (btrim(audio_url) <> '')
);
CREATE INDEX artists_name_idx ON artists (lower(name));
CREATE INDEX albums_artist_id_idx ON albums (artist_id);
CREATE INDEX track_artists_artist_id_idx ON track_artists (artist_id);
CREATE INDEX tracks_title_idx ON tracks USING gin (title gin_trgm_ops);
CREATE INDEX tracks_genre_id_idx ON tracks (genre_id);
CREATE INDEX playlists_user_id_idx ON playlists (user_id);
CREATE INDEX playlist_tracks_track_id_idx ON playlist_tracks (track_id);
CREATE INDEX podcast_episodes_podcast_id_idx ON podcast_episodes (podcast_id);
COMMIT;