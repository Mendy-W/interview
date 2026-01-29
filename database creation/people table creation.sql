USE [interview]
GO

/****** Object:  Table [dbo].[people]    Script Date: 1/29/2026 12:12:06 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[people](
	[personId] [int] IDENTITY(1,1) NOT NULL,
	[LName] [varchar](50) NULL,
	[FName] [varchar](50) NULL,
	[NickName] [varchar](50) NULL,
	[email] [varchar](50) NULL,
	[Add1] [varchar](50) NULL,
	[City] [varchar](50) NULL,
	[State] [varchar](50) NULL,
	[Zip] [varchar](50) NULL,
 CONSTRAINT [PK_people] PRIMARY KEY CLUSTERED 
(
	[personId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

