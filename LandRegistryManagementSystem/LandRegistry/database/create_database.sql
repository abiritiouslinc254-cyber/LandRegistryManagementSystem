-- Land Registry Management System - Phase One database setup
-- Run in MySQL Workbench as an admin (root) account.
-- The app_user password below must match DB_PASS in your local .env file.

CREATE DATABASE IF NOT EXISTS land_registry
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

-- The password below must match DB_PASS in your .env file.
-- Safe to run more than once: it also resets the password if the user already exists.
CREATE USER IF NOT EXISTS 'app_user'@'localhost'  IDENTIFIED BY 'Abiritious254@';
CREATE USER IF NOT EXISTS 'app_user'@'127.0.0.1'  IDENTIFIED BY 'Abiritious254@';
ALTER USER 'app_user'@'localhost' IDENTIFIED BY 'Abiritious254@';
ALTER USER 'app_user'@'127.0.0.1' IDENTIFIED BY 'Abiritious254@';

GRANT SELECT, INSERT, UPDATE, DELETE ON land_registry.* TO 'app_user'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON land_registry.* TO 'app_user'@'127.0.0.1';

FLUSH PRIVILEGES;

USE land_registry;

-- Users who can log in (login screen is implemented in a later phase)
CREATE TABLE IF NOT EXISTS users (
  user_id       INT AUTO_INCREMENT PRIMARY KEY,
  username      VARCHAR(50)  NOT NULL UNIQUE,
  password_hash VARCHAR(255) NOT NULL,          -- never store plain passwords
  full_name     VARCHAR(100) NOT NULL,
  role          ENUM('Admin','Registrar','Clerk') NOT NULL DEFAULT 'Clerk',
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 1. Parcel records
CREATE TABLE IF NOT EXISTS parcels (
  parcel_id     INT AUTO_INCREMENT PRIMARY KEY,
  parcel_number VARCHAR(30)   NOT NULL UNIQUE,
  owner_name    VARCHAR(100)  NOT NULL,
  location      VARCHAR(150)  NOT NULL,
  land_size_ha  DECIMAL(10,4) NOT NULL,
  land_use      VARCHAR(50)   NULL,
  registered_on DATE          NOT NULL
);

-- 2. Ownership transfers
CREATE TABLE IF NOT EXISTS transfers (
  transfer_id    INT AUTO_INCREMENT PRIMARY KEY,
  parcel_id      INT          NOT NULL,
  previous_owner VARCHAR(100) NOT NULL,
  new_owner      VARCHAR(100) NOT NULL,
  transfer_date  DATE         NOT NULL,
  remarks        VARCHAR(255) NULL,
  FOREIGN KEY (parcel_id) REFERENCES parcels(parcel_id)
);

-- 4. Land disputes
CREATE TABLE IF NOT EXISTS disputes (
  dispute_id     INT AUTO_INCREMENT PRIMARY KEY,
  parcel_id      INT          NOT NULL,
  party_one      VARCHAR(100) NOT NULL,
  party_two      VARCHAR(100) NOT NULL,
  nature         VARCHAR(255) NOT NULL,
  status         ENUM('Pending','Resolved','Rejected') NOT NULL DEFAULT 'Pending',
  date_filed     DATE         NOT NULL,
  FOREIGN KEY (parcel_id) REFERENCES parcels(parcel_id)
);
