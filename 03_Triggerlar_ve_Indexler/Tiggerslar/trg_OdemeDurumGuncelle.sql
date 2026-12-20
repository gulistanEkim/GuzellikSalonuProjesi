USE [GuzellikSalonuDB]
GO

ALTER TRIGGER [dbo].[trg_OdemeDurumGuncelle]
ON [dbo].[Odemeler]
AFTER INSERT, UPDATE
AS
UPDATE r
SET r.Durum = N'Tamamlandı'
FROM dbo.Randevular r
INNER JOIN inserted i ON i.Randevu_ID = r.Randevu_ID
WHERE i.Odeme_durumu = N'Ödendi';
GO


