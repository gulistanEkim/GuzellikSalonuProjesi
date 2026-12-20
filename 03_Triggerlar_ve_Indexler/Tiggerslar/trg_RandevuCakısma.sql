USE [GuzellikSalonuDB]
GO

ALTER TRIGGER [dbo].[trg_RandevuCakisma]
ON [dbo].[Randevular]
AFTER INSERT, UPDATE
AS
SELECT N'Uyarı: Bu personelin aynı tarih ve saatte başka bir randevusu var.' AS Uyari
FROM inserted i
INNER JOIN dbo.Randevular r
    ON r.Personel_ID = i.Personel_ID
   AND r.Randevu_tarihi = i.Randevu_tarihi
   AND r.Randevu_ID <> i.Randevu_ID
WHERE i.Durum <> N'İptal Edildi'
  AND r.Durum <> N'İptal Edildi';
GO


