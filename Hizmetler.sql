USE [GuzellikSalonuDB]
GO


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Hizmetler](
	[Hizmet_ID] [int] IDENTITY(1,1) NOT NULL,
	[Hizmet_adı] [nvarchar](100) NOT NULL,
	[Aciklama] [nvarchar](250) NULL,
	[Sure(dakika)] [int] NOT NULL,
	[Fiyat] [decimal](10, 0) NOT NULL,
	[Aktif_mi] [bit] NULL,
 CONSTRAINT [PK_Hizmetler] PRIMARY KEY CLUSTERED 
(
	[Hizmet_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


