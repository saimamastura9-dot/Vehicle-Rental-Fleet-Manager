-- =====================================================================
-- Database schema: Vehicle Rental Fleet Manager (OOP2 Lab 06)
--
-- The application keeps its data in memory (Fleet class, BindingList<Vehicle>),
-- so there is no live database connection. This file is the equivalent
-- relational schema of the data model: one table for the Vehicle hierarchy
-- (Car and Bike are stored together, separated by the VehicleType column).
-- =====================================================================

CREATE TABLE Vehicles (
    RegNo         VARCHAR(20)   NOT NULL PRIMARY KEY,       -- Vehicle.RegNo (unique, upper-case)
    Model         VARCHAR(60)   NOT NULL,                   -- Vehicle.Model
    DailyRate     DECIMAL(10,2) NOT NULL CHECK (DailyRate > 0),  -- Vehicle.DailyRate
    IsAvailable   BIT           NOT NULL DEFAULT 1,         -- Vehicle.IsAvailable
    VehicleType   VARCHAR(4)    NOT NULL CHECK (VehicleType IN ('Car', 'Bike')),  -- Vehicle.Type
    Seats         INT           NULL CHECK (Seats BETWEEN 2 AND 12),              -- Car.Seats
    EngineCC      INT           NULL CHECK (EngineCC BETWEEN 50 AND 2000),        -- Bike.EngineCC

    -- a Car must have Seats and no EngineCC; a Bike must have EngineCC and no Seats
    CONSTRAINT CK_Vehicles_Type CHECK (
        (VehicleType = 'Car'  AND Seats IS NOT NULL AND EngineCC IS NULL) OR
        (VehicleType = 'Bike' AND EngineCC IS NOT NULL AND Seats IS NULL)
    )
);

-- Starting data used by the program (7 vehicles, 5 available)
INSERT INTO Vehicles (RegNo, Model, DailyRate, IsAvailable, VehicleType, Seats, EngineCC) VALUES
('DHA-1001', 'Toyota Axio',    3500, 1, 'Car',  4,    NULL),
('DHA-1002', 'Toyota Noah',    5000, 1, 'Car',  7,    NULL),
('DHA-1003', 'Honda Civic',    4500, 0, 'Car',  4,    NULL),
('DHA-1004', 'Toyota Hiace',   6500, 1, 'Car',  12,   NULL),
('BKE-2001', 'Yamaha R15',     1200, 1, 'Bike', NULL, 155),
('BKE-2002', 'Honda CBR',      1500, 0, 'Bike', NULL, 150),
('BKE-2003', 'Suzuki Gixxer',  1000, 1, 'Bike', NULL, 155);

-- Query used for the "Available: X of Y vehicles" label
-- SELECT SUM(CASE WHEN IsAvailable = 1 THEN 1 ELSE 0 END) AS Available, COUNT(*) AS Total FROM Vehicles;
