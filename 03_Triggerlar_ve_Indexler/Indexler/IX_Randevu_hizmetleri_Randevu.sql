USE [GuzellikSalonuDB]
GO

/****** Object:  Index [IX_Randevu_hizmetleri_Randevu]    Script Date: 19.12.2026 15:21:45 ******/
CREATE NONCLUSTERED INDEX [IX_Randevu_hizmetleri_Randevu] ON [dbo].[Randevu_hizmetleri]
(
	[Randevu_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO


