CREATE TABLE Vehicles (
    RegNo NVARCHAR(20) PRIMARY KEY,
    Model NVARCHAR(100) NOT NULL,
    DailyRate DECIMAL(10,2) NOT NULL,
    IsAvailable BIT NOT NULL,
    VehicleType NVARCHAR(10) NOT NULL,
    Seats INT NULL,
    EngineCC INT NULL
);