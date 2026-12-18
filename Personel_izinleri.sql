USE [GuzellikSalonuDB]
GO

/****** Object:  Table [dbo].[Personel_izinleri]    Script Date: 18.12.2026 21:52:26 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Personel_izinleri](
	[İzin_ID] [int] IDENTITY(1,1) NOT NULL,
	[Personel_ID] [int] NOT NULL,
	[Baslangıc_tarihi] [date] NOT NULL,
	[Bitis_tarihi] [date] NOT NULL,
	[Acıklama] [nvarchar](250) NULL,
 CONSTRAINT [PK_Personel_izinleri] PRIMARY KEY CLUSTERED 
(
	[İzin_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Personel_izinleri]  WITH CHECK ADD  CONSTRAINT [FK_PersonelIzinleri_Personeller] FOREIGN KEY([Personel_ID])
REFERENCES [dbo].[Personeller] ([Personel_ID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[Personel_izinleri] CHECK CONSTRAINT [FK_PersonelIzinleri_Personeller]
GO


