USE [GuzellikSalonuDB]
GO

ALTER TRIGGER [dbo].[trg_MusteriEkle]
ON [dbo].[Musteriler]
AFTER INSERT
AS
PRINT N'Yeni müşteri kaydı eklendi.';
GO


