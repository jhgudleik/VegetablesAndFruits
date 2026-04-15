
-- Использование базы данных
USE VegetablesAndFruits;

-- Создание таблицы
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,  -- Автоинкрементный ID
    Name NVARCHAR(100) NOT NULL,       -- Название
    Type NVARCHAR(50) NOT NULL,        -- Тип: 'Овощ' или 'Фрукт'
    Color NVARCHAR(50) NOT NULL,       -- Цвет
    Calories INT NOT NULL              -- Калорийность (калории на 100г)
);

-- Пример вставка данных для тестирования
INSERT INTO Products (Name, Type, Color, Calories) VALUES
('Яблоко', 'Фрукт', 'Красный', 52),
('Морковь', 'Овощ', 'Оранжевый', 41),
('Банан', 'Фрукт', 'Желтый', 89),
('Помидор', 'Овощ', 'Красный', 18),
('Огурец', 'Овощ', 'Зеленый', 15),
('Лимон', 'Фрукт', 'Желтый', 29);
