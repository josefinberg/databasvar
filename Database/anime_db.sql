DROP TABLE IF EXISTS anime_genre, watch_list, genre, anime_list CASCADE;

CREATE TABLE anime_list (
    anime_id          INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title             VARCHAR(100) NOT NULL UNIQUE,
    total_nr_episodes INT CHECK (total_nr_episodes > 0)
);

CREATE TABLE genre (
    genre_id   INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    genre_name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE anime_genre (
    anime_id INT REFERENCES anime_list(anime_id) ON DELETE CASCADE,
    genre_id INT REFERENCES genre(genre_id) ON DELETE CASCADE,
    PRIMARY KEY (anime_id, genre_id)
);

CREATE TABLE watch_list (
    watchlist_id     INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    anime_id         INT NOT NULL REFERENCES anime_list(anime_id) ON DELETE CASCADE,
    episodes_watched INT NOT NULL DEFAULT 0 CHECK (episodes_watched >= 0),
    CONSTRAINT unique_anime UNIQUE (anime_id)
);

INSERT INTO anime_list (title, total_nr_episodes) VALUES
    ('Jujutsu Kaisen', 47),
    ('Attack on Titan', 87),
    ('Death Note', 37),
    ('Demon Slayer', 63),
    ('Fullmetal Alchemist: Brotherhood', 64),
    ('Naruto', 220),
    ('Chainsaw Man', 12),
    ('Spy x Family', 37);

INSERT INTO genre (genre_name) VALUES
    ('Action'),
    ('Adventure'),
    ('Fantasy'),
    ('Drama'),
    ('Thriller'),
    ('Comedy'),
    ('Supernatural');

INSERT INTO anime_genre (anime_id, genre_id) VALUES
    (1, 1), (1, 3), (1, 7),
    (2, 1), (2, 2), (2, 4),
    (3, 4), (3, 5),
    (4, 1), (4, 3), (4, 7),
    (5, 1), (5, 2), (5, 3),
    (6, 1), (6, 2),
    (7, 1), (7, 7),
    (8, 2), (8, 6);

INSERT INTO watch_list (anime_id, episodes_watched) VALUES
    (1, 24),
    (2, 87),
    (3, 37),
    (4, 63),
    (7, 12);

SELECT COUNT(*) FROM anime_genre;
SELECT * FROM anime_genre WHERE anime_id IN (5, 6, 8);