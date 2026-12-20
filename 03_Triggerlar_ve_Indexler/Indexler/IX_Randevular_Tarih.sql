USE [GuzellikSalonuDB]
GO

/****** Object:  Index [IX_Randevular_Tarih]    Script Date: 19.12.2026 15:23:30 ******/
CREATE NONCLUSTERED INDEX [IX_Randevular_Tarih] ON [dbo].[Randevular]
(
	[Randevu_tarihi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO


