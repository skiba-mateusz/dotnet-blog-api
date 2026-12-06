USE [Blog]
GO

INSERT INTO [dbo].[Users]
           ([Id]
           ,[Username]
		   ,[Email]
           ,[PasswordHash]
		   ,[DeletedAt]
		   ,[CreatedAt])
     VALUES
           ('291D240A-25F6-4959-A8A9-C3A86FD67818',
			'Admin', --admin123
			'admin@example.com',
			'0192023A7BBD73250516F069DF18B500',
			NULL,
			SYSUTCDATETIME()
           ),
		   ('F733D7C9-CED0-4B1F-804D-22D3A64B2984',
			'JanK', --jank123
			'jan.k@example.com',
			'88536F4C70EFCAFD8A2DE77810E3286D',
			NULL,
			SYSUTCDATETIME()
		   ),
		   ('06078890-241D-49EE-923F-512EBB4B9442',
			'MariaW', --marw123
			'maria.w@example.com',
			'5E3EB60CF502E2BCDDC36F2B7D567F55',
			NULL,
			SYSUTCDATETIME()
		   )
GO

INSERT INTO [dbo].[Threads]
           ([Id]
           ,[Title]
           ,[DeletedAt]
           ,[CreatedAt]
           ,[UserId])
     VALUES
           ('A1B2C3D4-0001-4A5B-8C6D-111111111111',
            'Welcome to the forum!',
            NULL,
            DATEADD(DAY, -10, SYSUTCDATETIME()),
            '291D240A-25F6-4959-A8A9-C3A86FD67818' -- Admin
           ),
           ('A1B2C3D4-0002-4A5B-8C6D-222222222222',
            'Forum rules and guidelines',
            NULL,
            DATEADD(DAY, -9, SYSUTCDATETIME()),
            '291D240A-25F6-4959-A8A9-C3A86FD67818' -- Admin
           ),
           ('A1B2C3D4-0003-4A5B-8C6D-333333333333',
            'Which framework would you recommend learning in 2026?',
            NULL,
            DATEADD(DAY, -6, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984' -- JanK
           ),
           ('A1B2C3D4-0004-4A5B-8C6D-444444444444',
            'Portfolio project ideas',
            NULL,
            DATEADD(DAY, -3, SYSUTCDATETIME()),
            '06078890-241D-49EE-923F-512EBB4B9442' -- MariaW
           ),
           ('A1B2C3D4-0005-4A5B-8C6D-555555555555',
            'Old thread (deleted)',
            DATEADD(DAY, -1, SYSUTCDATETIME()),
            DATEADD(DAY, -20, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984' -- JanK
           )
GO