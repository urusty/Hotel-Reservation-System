-- Migration 002: unify legacy room status values

UPDATE Rooms SET Status = 'Booked' WHERE Status IN ('Occupied');
UPDATE Rooms SET Status = 'Maintenance' WHERE Status IN ('Under maintenance');
