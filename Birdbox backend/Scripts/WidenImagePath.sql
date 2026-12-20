-- Run once on the Birdbox database so product photos (base64 or URLs) are not truncated.
-- SSMS / Azure Data Studio: connect to your server and execute against Database Birdbox.

USE Birdbox;
GO

ALTER TABLE Products ALTER COLUMN ImagePath NVARCHAR(MAX) NULL;
GO

-- Optional: product option images if you use them later
IF COL_LENGTH('ProductOptions', 'ImagePath') IS NOT NULL
BEGIN
    ALTER TABLE ProductOptions ALTER COLUMN ImagePath NVARCHAR(MAX) NULL;
END
GO
