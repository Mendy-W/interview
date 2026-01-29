USE [interview]
GO

/****** Object:  Table [dbo].[groupPeople]    Script Date: 1/29/2026 12:12:44 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[groupPeople](
	[groupId] [int] NOT NULL,
	[personId] [int] NOT NULL,
 CONSTRAINT [PK_groupPeople] PRIMARY KEY CLUSTERED 
(
	[groupId] ASC,
	[personId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[groupPeople]  WITH CHECK ADD  CONSTRAINT [FK_groupPeople_groups] FOREIGN KEY([groupId])
REFERENCES [dbo].[groups] ([groupId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[groupPeople] CHECK CONSTRAINT [FK_groupPeople_groups]
GO

ALTER TABLE [dbo].[groupPeople]  WITH CHECK ADD  CONSTRAINT [FK_groupPeople_people] FOREIGN KEY([personId])
REFERENCES [dbo].[people] ([personId])
GO

ALTER TABLE [dbo].[groupPeople] CHECK CONSTRAINT [FK_groupPeople_people]
GO

