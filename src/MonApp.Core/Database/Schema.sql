PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS employee (
   card_number CHAR(6) NOT NULL,
   first_name VARCHAR(50) NOT NULL,
   last_name VARCHAR(50) NOT NULL,
   login VARCHAR(50),
   PRIMARY KEY (card_number)
);

CREATE TABLE IF NOT EXISTS authorization_to_work (
   id INTEGER PRIMARY KEY,
   name VARCHAR(50) NOT NULL,
   UNIQUE (name)
);

CREATE TABLE IF NOT EXISTS events (
   id INTEGER PRIMARY KEY,
   name VARCHAR(50) NOT NULL,
   present_at_work LOGICAL NOT NULL,
   included_as_staff LOGICAL NOT NULL,
   partial LOGICAL NOT NULL,
   UNIQUE (name)
);

CREATE TABLE IF NOT EXISTS team_schedule (
   id INTEGER PRIMARY KEY,
   name_cycle VARCHAR(50) NOT NULL,
   pattern VARCHAR(50) NOT NULL,
   date_origin VARCHAR(50),
   UNIQUE (name_cycle)
);

CREATE TABLE IF NOT EXISTS authorizations (
   card_number CHAR(6) NOT NULL,
   id INT NOT NULL,
   date_of_issue DATE NOT NULL,
   level INT NOT NULL,
   PRIMARY KEY (card_number, id),
   FOREIGN KEY (card_number) REFERENCES employee(card_number),
   FOREIGN KEY (id) REFERENCES authorization_to_work(id)
);

CREATE TABLE IF NOT EXISTS list_events (
   card_number CHAR(6) NOT NULL,
   id INT NOT NULL,
   date_event DATE NOT NULL,
   created_date DATE NOT NULL,
   canceled_date DATE,
   maker VARCHAR(50) NOT NULL,
   PRIMARY KEY (card_number, id),
   FOREIGN KEY (card_number) REFERENCES employee(card_number),
   FOREIGN KEY (id) REFERENCES events(id)
);

CREATE TABLE IF NOT EXISTS Travaille (
   card_number CHAR(6) NOT NULL,
   id INT NOT NULL,
   start_date VARCHAR(50) NOT NULL,
   end_date VARCHAR(50),
   PRIMARY KEY (card_number, id),
   FOREIGN KEY (card_number) REFERENCES employee(card_number),
   FOREIGN KEY (id) REFERENCES team_schedule(id)
);

CREATE TABLE IF NOT EXISTS occupied_workstation (
   card_number CHAR(6) NOT NULL,
   Jour DATE,
   id INT NOT NULL,
   PRIMARY KEY (card_number),
   UNIQUE (id),
   FOREIGN KEY (card_number) REFERENCES employee(card_number),
   FOREIGN KEY (id) REFERENCES authorization_to_work(id)
);

CREATE INDEX IF NOT EXISTS IX_authorizations_card_number ON authorizations(card_number);
CREATE INDEX IF NOT EXISTS IX_list_events_card_number ON list_events(card_number);
CREATE INDEX IF NOT EXISTS IX_Travaille_card_number ON Travaille(card_number);
CREATE INDEX IF NOT EXISTS IX_occupied_workstation_card_number ON occupied_workstation(card_number);
