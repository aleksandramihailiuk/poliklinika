USE master;
GO

IF EXISTS(SELECT * FROM sys.databases WHERE name='Polyclinic')
    DROP DATABASE Polyclinic;
GO

CREATE DATABASE Polyclinic;
GO

USE Polyclinic;
GO

CREATE TABLE [Role] (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE [User] (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    Login nvarchar(50) NOT NULL UNIQUE,
    Password nvarchar(50) NOT NULL,
    IDRole int NOT NULL REFERENCES [Role](ID)
);

CREATE TABLE SocialStatus (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE PatientStatus (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE Specialization (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE Qualification (
    ID int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);

CREATE TABLE Patient (
    ID int IDENTITY(1,1) PRIMARY KEY,
    LastName nvarchar(50) NOT NULL,
    FirstName nvarchar(50) NOT NULL,
    MiddleName nvarchar(50) NULL,
    BirthDate date NOT NULL,
    IDSocialStatus int NOT NULL REFERENCES SocialStatus(ID),
    IDPatientStatus int NOT NULL REFERENCES PatientStatus(ID)
);

CREATE TABLE Doctor (
    ID int IDENTITY(1,1) PRIMARY KEY,
    LastName nvarchar(50) NOT NULL,
    FirstName nvarchar(50) NOT NULL,
    MiddleName nvarchar(50) NULL,
    IDSpecialization int NOT NULL REFERENCES Specialization(ID),
    IDQualification int NOT NULL REFERENCES Qualification(ID),
    IDUser int NULL REFERENCES [User](ID)
);

CREATE TABLE Diagnosis (
    ID int IDENTITY(1,1) PRIMARY KEY,
    IDPatient int NOT NULL REFERENCES Patient(ID),
    IDDoctor int NOT NULL REFERENCES Doctor(ID),
    DiseaseName nvarchar(100) NOT NULL,
    IsAmbulatoryTreatment bit NOT NULL DEFAULT 0,
    DisabilityPeriod int NULL,
    IsDispensaryObservation bit NOT NULL DEFAULT 0,
    TreatmentStartDate date NOT NULL,
    TreatmentEndDate date NULL
);

INSERT INTO [Role] (Name) VALUES ('Администратор'), ('Врач');
INSERT INTO SocialStatus (Name) VALUES ('Учащийся'), ('Работающий'), ('Временно неработающий'), ('Инвалид'), ('Пенсионер');
INSERT INTO PatientStatus (Name) VALUES ('Лечится'), ('Вылечился'), ('Направлен в стационар'), ('Умер');
INSERT INTO Specialization (Name) VALUES ('Терапевт'), ('Невропатолог'), ('Хирург'), ('Стоматолог'), ('Кардиолог');
INSERT INTO Qualification (Name) VALUES ('1-я категория'), ('2-я категория'), ('3-я категория');

INSERT INTO [User] (Name, Login, Password, IDRole) VALUES 
('Яна', 'admin', '12345', 1),
('Александра', 'doctor', '12345', 2);

INSERT INTO Doctor (LastName, FirstName, MiddleName, IDSpecialization, IDQualification, IDUser) VALUES 
('Петров', 'Иван', 'Сергеевич', 1, 1, 2),
('Михайлюк', 'Александра', 'Сергеевна', 2, 2, NULL);

INSERT INTO Patient (LastName, FirstName, MiddleName, BirthDate, IDSocialStatus, IDPatientStatus) VALUES 
('Иванов', 'Сергей', 'Петрович', '1980-05-15', 2, 1),
('Смирнова', 'Ольга', 'Ивановна', '1975-12-20', 5, 2);

INSERT INTO Diagnosis (IDPatient, IDDoctor, DiseaseName, IsAmbulatoryTreatment, DisabilityPeriod, IsDispensaryObservation, TreatmentStartDate) VALUES 
(1, 1, 'Грипп', 1, 7, 0, '2024-01-10'),
(2, 2, 'Язва желудка', 1, 14, 1, '2024-01-05');