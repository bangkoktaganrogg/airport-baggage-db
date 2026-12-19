-- База данных «Багажное отделение аэропорта»
-- Схема соответствует модели MySQL Workbench (models/schema.mwb) и коду приложения.

CREATE DATABASE IF NOT EXISTS `mydb`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `mydb`;

DROP TABLE IF EXISTS `Данные`;
DROP TABLE IF EXISTS `Багаж`;
DROP TABLE IF EXISTS `Пассажир`;
DROP TABLE IF EXISTS `Аэропорт`;

CREATE TABLE `Аэропорт` (
  `id_Аэропорт` INT NOT NULL,
  `Страна` VARCHAR(45) NOT NULL,
  `Город` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`id_Аэропорт`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Пассажир` (
  `id_пассажир` INT NOT NULL,
  `Фамилия` VARCHAR(45) NOT NULL,
  `Имя` VARCHAR(45) NOT NULL,
  `Отчество` VARCHAR(45) NOT NULL,
  `Телефон` VARCHAR(20) NOT NULL,
  `Паспорт` VARCHAR(20) NULL,
  PRIMARY KEY (`id_пассажир`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Багаж` (
  `id_Багаж` INT NOT NULL,
  `id_пассажир` INT NOT NULL,
  `id_аэропорт_вылет` INT NOT NULL,
  `id_аэропорт_прилет` INT NOT NULL,
  `Дата вылета` DATETIME NOT NULL,
  `Дата прилета` DATETIME NOT NULL,
  PRIMARY KEY (`id_Багаж`),
  INDEX `fk_Багаж_Пассажир1_idx` (`id_пассажир`),
  INDEX `fk_Багаж_Аэропорт_вылет_idx` (`id_аэропорт_вылет`),
  INDEX `fk_Багаж_Аэропорт_прилет_idx` (`id_аэропорт_прилет`),
  CONSTRAINT `fk_Багаж_Пассажир1`
    FOREIGN KEY (`id_пассажир`) REFERENCES `Пассажир` (`id_пассажир`)
    ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_Багаж_Аэропорт_вылет`
    FOREIGN KEY (`id_аэропорт_вылет`) REFERENCES `Аэропорт` (`id_Аэропорт`)
    ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_Багаж_Аэропорт_прилет`
    FOREIGN KEY (`id_аэропорт_прилет`) REFERENCES `Аэропорт` (`id_Аэропорт`)
    ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Данные` (
  `id_Багаж` INT NOT NULL,
  `Тип_упаковки` VARCHAR(45) NOT NULL,
  `Вес` INT NOT NULL,
  PRIMARY KEY (`id_Багаж`),
  CONSTRAINT `fk_Данные_Багаж1`
    FOREIGN KEY (`id_Багаж`) REFERENCES `Багаж` (`id_Багаж`)
    ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
