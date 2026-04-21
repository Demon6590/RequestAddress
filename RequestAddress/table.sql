CREATE TABLE table_persons
(
    id         INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    last_name  TEXT    NOT NULL,
    first_name TEXT    NOT NULL
);

CREATE TABLE table_adress
(
    id           INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    City         TEXT    NOT NULL CHECK ( City != ' ' and City != ''),
    Street       TEXT    NOT NULL CHECK ( Street != ' ' and Street != ''),
    House_number TEXT    NOT NULL CHECK ( House_number != ' ' and House_number != ''),
    Is_delete    INT     NOT NULL DEFAULT 0 CHECK (Is_delete == 1 OR Is_delete == 0 )
);
CREATE TABLE table_persons_addresses
(
    id         INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    person_id  INT     NOT NULL,
    address_id INT     NOT NULL,
    FOREIGN KEY (person_id) REFERENCES table_persons (id),
    FOREIGN KEY (address_id) REFERENCES table_adress (id)
);
INSERT INTO table_persons(last_name, first_name)
VALUES ('Doe', 'John'), 
       ('Smith', 'Jane');

INSERT INTO table_adress(City, Street, House_number)
VALUES
    ('Москва',        'Ленинская улица',      '15'),
    ('Санкт-Петербург','Невский проспект',   '25А'),
    ('Воронеж',       'Пушкинская улица',    '10'),
    ('Екатеринбург',  'Ленина',              '8'),
    ('Казань',        'Баумана',             '7');

INSERT INTO table_persons_addresses(person_id, address_id)
VALUES
    (1, 1),
    (1, 3),  
    (2, 2), 
    (2, 5),  
    (1, 4);


CREATE VIEW view_person_addresses AS
SELECT
    p.id         AS person_id,
    p.last_name  AS last_name,
    p.first_name AS first_name,
    a.City       AS city,
    a.Street     AS street,
    a.House_number AS house_number,
    a.Is_delete  AS is_deleted
FROM table_persons p
         INNER JOIN table_persons_addresses pa ON p.id = pa.person_id
         INNER JOIN table_adress a ON pa.address_id = a.id
WHERE a.Is_delete = 0;