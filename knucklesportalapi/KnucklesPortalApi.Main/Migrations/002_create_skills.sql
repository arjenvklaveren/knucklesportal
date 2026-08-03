CREATE TABLE IF NOT EXISTS knucklesportal.skills (
    id text PRIMARY KEY,
    name text NOT NULL,
    description text NOT NULL,
    source text NOT NULL,
    owner text NOT NULL
);

INSERT INTO knucklesportal.skills (id, name, description, source, owner)
VALUES
    ('test1', 'test1', 'test1', 'test1', 'test'),
    ('test2', 'test2', 'test2', 'test2', 'test2'),
    ('test3', 'test3', 'test3', 'test3', 'test3'),
    ('test4', 'test4', 'test4', 'test4', 'test4'),
    ('test5', 'test5', 'test5', 'test5', 'test5'),
    ('test6', 'test6', 'test6', 'test6', 'test6')
ON CONFLICT (id) DO NOTHING;
