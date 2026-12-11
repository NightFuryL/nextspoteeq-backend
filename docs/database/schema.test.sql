-- Run against a disposable database initialized with schema.sql.
BEGIN;

DO $test$
DECLARE
    listener_id bigint;
    performer_id bigint;
    guest_id bigint;
    record_id bigint;
    category_id integer;
    album_track_id bigint;
    single_track_id bigint;
    mix_id bigint;
    show_id bigint;
    episode_id bigint;
BEGIN
    INSERT INTO users (username, email, password_hash)
    VALUES ('schema_listener', 'Listener@example.test', 'test-hash')
    RETURNING id INTO listener_id;

    INSERT INTO artists (name) VALUES ('Test Artist') RETURNING id INTO performer_id;
    INSERT INTO artists (name) VALUES ('Guest Artist') RETURNING id INTO guest_id;
    INSERT INTO albums (artist_id, title)
    VALUES (performer_id, 'Test Album') RETURNING id INTO record_id;
    INSERT INTO genres (name) VALUES ('Test Genre') RETURNING id INTO category_id;
    INSERT INTO tracks (album_id, genre_id, title, duration_sec, track_number, audio_url)
    VALUES (record_id, category_id, 'Midnight Train', 180, 1, 'https://example.test/track.mp3')
    RETURNING id INTO album_track_id;
    INSERT INTO tracks (title, duration_sec, audio_url)
    VALUES ('Test Single', 150, 'https://example.test/single.mp3')
    RETURNING id INTO single_track_id;
    INSERT INTO track_artists (track_id, artist_id, role)
    VALUES (album_track_id, performer_id, 'main'), (album_track_id, guest_id, 'feat');

    INSERT INTO playlists (user_id, title)
    VALUES (listener_id, 'Test Playlist') RETURNING id INTO mix_id;
    INSERT INTO playlist_tracks (playlist_id, track_id, position)
    VALUES (mix_id, album_track_id, 1), (mix_id, single_track_id, 2);
    INSERT INTO liked_tracks (user_id, track_id) VALUES (listener_id, album_track_id);

    INSERT INTO podcasts (title, author)
    VALUES ('Test Podcast', 'Test Host') RETURNING id INTO show_id;
    INSERT INTO podcast_episodes (podcast_id, title, duration_seconds, audio_url)
    VALUES (show_id, 'Test Episode', 600, 'https://example.test/episode.mp3')
    RETURNING id INTO episode_id;

    IF NOT EXISTS (
        SELECT 1
        FROM playlists p
        JOIN users u ON u.id = p.user_id
        JOIN playlist_tracks pt ON pt.playlist_id = p.id
        JOIN tracks t ON t.id = pt.track_id
        JOIN albums al ON al.id = t.album_id
        JOIN artists ar ON ar.id = al.artist_id
        WHERE p.id = mix_id AND u.id = listener_id AND u.theme = 'dark'
          AND NOT p.is_public AND pt.position = 1 AND t.id = album_track_id
          AND t.title ILIKE '%night%' AND ar.id = performer_id
    ) OR (SELECT count(*) FROM track_artists WHERE track_id = album_track_id) <> 2
      OR NOT EXISTS (
        SELECT 1 FROM podcast_episodes WHERE id = episode_id AND podcast_id = show_id
    ) THEN
        RAISE EXCEPTION 'Catalog, playlist, or podcast relationships did not match';
    END IF;
    RAISE NOTICE 'PASS: catalog, playlist, podcast, and default values';

    BEGIN
        INSERT INTO users (username, email, password_hash)
        VALUES ('schema_duplicate', 'listener@EXAMPLE.TEST', 'test-hash');
        RAISE EXCEPTION 'Case-insensitive duplicate email was accepted';
    EXCEPTION WHEN unique_violation THEN
        NULL;
    END;

    BEGIN
        INSERT INTO tracks (title, duration_sec, audio_url)
        VALUES ('Invalid Track', 0, 'https://example.test/invalid.mp3');
        RAISE EXCEPTION 'Zero track duration was accepted';
    EXCEPTION WHEN check_violation THEN
        NULL;
    END;

    BEGIN
        INSERT INTO albums (artist_id, title) VALUES (-1, 'Orphan Album');
        RAISE EXCEPTION 'Album without an existing artist was accepted';
    EXCEPTION WHEN foreign_key_violation THEN
        NULL;
    END;

    BEGIN
        UPDATE playlist_tracks SET position = 1
        WHERE playlist_id = mix_id AND track_id = single_track_id;
        RAISE EXCEPTION 'Duplicate playlist position was accepted';
    EXCEPTION WHEN unique_violation THEN
        NULL;
    END;

    BEGIN
        INSERT INTO podcasts (title, author) VALUES ('   ', 'Test Host');
        RAISE EXCEPTION 'Blank podcast title was accepted';
    EXCEPTION WHEN check_violation THEN
        NULL;
    END;
    RAISE NOTICE 'PASS: unique, check, and foreign key constraints';

    DELETE FROM genres WHERE id = category_id;
    IF NOT EXISTS (SELECT 1 FROM tracks WHERE id = album_track_id AND genre_id IS NULL) THEN
        RAISE EXCEPTION 'Deleting a genre did not clear the track genre';
    END IF;

    DELETE FROM albums WHERE id = record_id;
    IF EXISTS (SELECT 1 FROM tracks WHERE id = album_track_id)
       OR EXISTS (SELECT 1 FROM track_artists WHERE track_id = album_track_id)
       OR EXISTS (SELECT 1 FROM liked_tracks WHERE track_id = album_track_id)
       OR NOT EXISTS (SELECT 1 FROM tracks WHERE id = single_track_id AND album_id IS NULL)
       OR (SELECT array_agg(track_id ORDER BY position) FROM playlist_tracks WHERE playlist_id = mix_id)
          IS DISTINCT FROM ARRAY[single_track_id] THEN
        RAISE EXCEPTION 'Album cascade did not remove the album track and its links or removed the single';
    END IF;

    DELETE FROM podcasts WHERE id = show_id;
    IF EXISTS (SELECT 1 FROM podcast_episodes WHERE id = episode_id) THEN
        RAISE EXCEPTION 'Deleting a podcast left its episode';
    END IF;

    DELETE FROM users WHERE id = listener_id;
    IF EXISTS (SELECT 1 FROM playlists WHERE id = mix_id)
       OR EXISTS (SELECT 1 FROM playlist_tracks WHERE playlist_id = mix_id) THEN
        RAISE EXCEPTION 'Deleting a user left their playlist or entries';
    END IF;
    RAISE NOTICE 'PASS: cascade deletes and SET NULL behavior';
END;
$test$;

ROLLBACK;
