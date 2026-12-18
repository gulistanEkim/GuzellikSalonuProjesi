USE [GuzellikSalonuDB]
GO


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Randevular](
	[Randevu_ID] [int] IDENTITY(1,1) NOT NULL,
	[Musteri_ID] [int] NOT NULL,
	[Personel_ID] [int] NOT NULL,
	[Randevu_tarihi] [datetime] NOT NULL,
	[Durum] [nvarchar](50) NOT NULL,
	[Notlar] [nvarchar](250) NULL,
 CONSTRAINT [PK_Randevular] PRIMARY KEY CLUSTERED 
(
	[Randevu_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD  CONSTRAINT [FK_Randevular_Musteriler] FOREIGN KEY([Musteri_ID])
REFERENCES [dbo].[Musteriler] ([MusteriID])
GO

ALTER TABLE [dbo].[Randevular] CHECK CONSTRAINT [FK_Randevular_Musteriler]
GO

ALTER TABLE [dbo].[Randevular]  WITH CHECK ADD  CONSTRAINT [FK_Randevular_Personeller] FOREIGN KEY([Personel_ID])
REFERENCES [dbo].[Personeller] ([Personel_ID])
GO

ALTER TABLE [dbo].[Randevular] CHECK CONSTRAINT [FK_Randevular_Personeller]
GO


