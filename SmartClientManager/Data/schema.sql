-- Smart Client Manager (CRS) MySQL Database Schema
-- Run automatically by DatabaseInitializer on startup, or execute manually in MySQL Workbench / phpMyAdmin.

CREATE DATABASE IF NOT EXISTS smart_client_manager
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE smart_client_manager;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id VARCHAR(32) NOT NULL UNIQUE,
    full_name VARCHAR(100) NOT NULL,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(128) NOT NULL,
    password_salt VARCHAR(64) NOT NULL,
    role VARCHAR(20) NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS clients (
    storage_order INT AUTO_INCREMENT PRIMARY KEY,
    client_id VARCHAR(20) NOT NULL UNIQUE,
    client_name VARCHAR(100) NOT NULL,
    address VARCHAR(250) NOT NULL,
    phone_number VARCHAR(30) NOT NULL,
    email VARCHAR(150) NOT NULL,
    category VARCHAR(40) NOT NULL,
    registered_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_clients_name (client_name),
    INDEX idx_clients_category (category)
) ENGINE=InnoDB;
