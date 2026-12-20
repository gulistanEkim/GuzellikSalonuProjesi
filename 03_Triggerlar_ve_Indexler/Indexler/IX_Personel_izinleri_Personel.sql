USE [GuzellikSalonuDB]
GO

/****** Object:  Index [IX_Personel_izinleri_Personel]    Script Date: 19.12.2026 15:20:19 ******/
CREATE NONCLUSTERED INDEX [IX_Personel_izinleri_Personel] ON [dbo].[Personel_izinleri]
(
	[Personel_ID] ASC,
	[Baslangıc_tarihi] ASC,
	[Bitis_tarihi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO