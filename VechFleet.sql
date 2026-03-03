create database Fleet
use Fleet

--creating tables--
create table Users
(uname varchar(15) primary key,
 upw varchar(10))

 insert into Users values
 ('Admin','123'),
 ('Staff','456')
  
  select *from Users

  create table Drivers
  (Driverid char(5) primary key,
  Dname varchar (20),
  Age int ,
  Phone int)

  insert into Drivers values
  ('D0001','Kamal Perera',34,077123450),
  ('D0002','Sunil Perera',44,077123451),
  ('D0003','Nimal Silva',24,077123452)
  select * from Drivers

  create table Vechicles
  (Vehicleno varchar(8) primary key,
   Brand char (10),
   Type  char(10),
   driverid CHAR(5)
foreign key (driverid) references Drivers(Driverid)


CREATE TABLE Vehicles 
(    Vehicleno VARCHAR(8) PRIMARY KEY,
    Brand CHAR(10),
    Type CHAR(10),
    Driverid CHAR(5), 
    FOREIGN KEY (Driverid) REFERENCES Drivers(Driverid) )

select *from vehicles

INSERT INTO Vehicles VALUES
('AA-2335', 'Toyota', 'Doublecab', 'D0001'),
('AB-3445', 'Nissan', 'Car', 'D0002'),
('PJ-0363', 'Isuzu', 'Van', 'D0003'),
('KI-3245', 'Honda', 'Van', 'D0001'),
('CAJ-5676', 'Mitsubishi', 'Car', 'D0002')

create table Movements
(Mid varchar(5) primary key,
Mtype varchar(20)) 

create table Travels
(Startime time,
 Endtime time,
 TDate date,
 Location char (20),
 Mid varchar(5),
 Vehicleno VARCHAR(8),

 Foreign Key (Mid) References Movements (Mid),
 Foreign Key (Vehicleno) References Vehicles (Vehicleno))

 
  
select * from movements
  ((Memid char(5) primary key,
Mname varchar(20),
Age int,
Address varchar(15))

select * from Drivers
select * from Movements
select * from Travels
select * from Users
select * from Vehicles