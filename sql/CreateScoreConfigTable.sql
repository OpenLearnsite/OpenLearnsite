CREATE TABLE [dbo].[ScoreConfig](
    [SCid] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [SCname] [nvarchar](50) NOT NULL,
    [AttitudeWeight] [decimal](5, 2) NOT NULL DEFAULT 0.30,
    [WorkWeight] [decimal](5, 2) NOT NULL DEFAULT 0.40,
    [ExamWeight] [decimal](5, 2) NOT NULL DEFAULT 0.20,
    [SignInWeight] [decimal](5, 2) NOT NULL DEFAULT 0.10,
    [SCreatetime] [datetime] NOT NULL,
    [SUpdatetime] [datetime] NOT NULL
)

INSERT INTO [dbo].[ScoreConfig] ([SCname], [AttitudeWeight], [WorkWeight], [ExamWeight], [SignInWeight], [SCreatetime], [SUpdatetime])
VALUES ('默认配置', 0.30, 0.40, 0.20, 0.10, GETDATE(), GETDATE())