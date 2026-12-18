USE [GuzellikSalonuDB]
GO

/****** Object:  Table [dbo].[Odemeler]    Script Date: 18.12.2026 21:49:21 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Odemeler](
	[Odeme_ID] [int] IDENTITY(1,1) NOT NULL,
	[Randevu_ID] [int] NOT NULL,
	[Odeme_tarihi] [datetime] NOT NULL,
	[Tutar] [decimal](10, 2) NOT NULL,
	[Odeme_yontemi] [nvarchar](30) NOT NULL,
	[Odeme_durumu] [nvarchar](30) NOT NULL,
 CONSTRAINT [PK_Odemeler] PRIMARY KEY CLUSTERED 
(
	[Odeme_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Odemeler]  WITH CHECK ADD  CONSTRAINT [FK_Odemeler_Randevular] FOREIGN KEY([Randevu_ID])
REFERENCES [dbo].[Randevular] ([Randevu_ID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[Odemeler] CHECK CONSTRAINT [FK_Odemeler_Randevular]
GO


