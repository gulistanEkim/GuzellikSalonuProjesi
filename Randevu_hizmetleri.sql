USE [GuzellikSalonuDB]
GO

/****** Object:  Table [dbo].[Randevu_hizmetleri]    Script Date: 18.12.2026 21:51:43 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Randevu_hizmetleri](
	[Hizmet_ID] [int] NOT NULL,
	[Randevu_ID] [int] NOT NULL,
	[Birim_Fiyat] [decimal](10, 2) NOT NULL,
	[Sure(dakika)] [int] NOT NULL,
 CONSTRAINT [PK_Randevu_hizmetleri] PRIMARY KEY CLUSTERED 
(
	[Hizmet_ID] ASC,
	[Randevu_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Randevu_hizmetleri]  WITH CHECK ADD  CONSTRAINT [FK_RandevuHizmetleri_Hizmetler] FOREIGN KEY([Hizmet_ID])
REFERENCES [dbo].[Hizmetler] ([Hizmet_ID])
GO

ALTER TABLE [dbo].[Randevu_hizmetleri] CHECK CONSTRAINT [FK_RandevuHizmetleri_Hizmetler]
GO

ALTER TABLE [dbo].[Randevu_hizmetleri]  WITH CHECK ADD  CONSTRAINT [FK_RandevuHizmetleri_Randevular] FOREIGN KEY([Randevu_ID])
REFERENCES [dbo].[Randevular] ([Randevu_ID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[Randevu_hizmetleri] CHECK CONSTRAINT [FK_RandevuHizmetleri_Randevular]
GO


