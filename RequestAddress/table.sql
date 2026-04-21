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
    Person_id    INTEGER NOT NULL,
    Is_delete    INT     NOT NULL DEFAULT 0 CHECK (Is_delete == 1 OR Is_delete == 0 ),
    FOREIGN KEY (Person_id) REFERENCES table_persons (id)
);


INSERT INTO table_persons(last_name, first_name)
VALUES ('Doe', 'John');
INSERT INTO table_persons(last_name, first_name)
VALUES ('Smith', 'Jane');

INSERT INTO table_adress(City, Street, House_number, Person_id)
VALUES ('Москва', 'Ленинская', '15', 1);

INSERT INTO table_adress(City, Street, House_number, Person_id)
VALUES ('Санкт-Петербург', 'Невский проспект', '25А', 2);

INSERT INTO table_adress(City, Street, House_number, Person_id)
VALUES ('Воронеж', 'Пушкинская', '10', 1);