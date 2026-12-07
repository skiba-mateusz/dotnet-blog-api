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

INSERT INTO [dbo].[Posts]
           ([Id]
           ,[Content]
           ,[DeletedAt]
           ,[CreatedAt]
           ,[UserId]
           ,[ThreadId])
     VALUES
           ('B1B2C3D4-0001-4A5B-8C6D-111111111111',
            N'Hello everyone! Feel free to introduce yourselves and share what technologies you work with.',
            NULL,
            DATEADD(DAY, -10, SYSUTCDATETIME()),
            '291D240A-25F6-4959-A8A9-C3A86FD67818', -- Admin
            'A1B2C3D4-0001-4A5B-8C6D-111111111111'
           ),
           ('B1B2C3D4-0002-4A5B-8C6D-222222222222',
            N'Hi! Glad to be here. I mostly focus on .NET and SQL Server.',
            NULL,
            DATEADD(DAY, -9, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984', -- JanK
            'A1B2C3D4-0001-4A5B-8C6D-111111111111'
           ),
           ('B1B2C3D4-0003-4A5B-8C6D-333333333333',
            N'Welcome! Looking forward to some great discussions.',
            NULL,
            DATEADD(DAY, -8, SYSUTCDATETIME()),
            '06078890-241D-49EE-923F-512EBB4B9442', -- MariaW
            'A1B2C3D4-0001-4A5B-8C6D-111111111111'
           ),

           ('B1B2C3D4-0004-4A5B-8C6D-444444444444',
            N'Please be respectful to other members, avoid spam, and keep discussions on topic.',
            NULL,
            DATEADD(DAY, -9, SYSUTCDATETIME()),
            '291D240A-25F6-4959-A8A9-C3A86FD67818', -- Admin
            'A1B2C3D4-0002-4A5B-8C6D-222222222222'
           ),

           ('B1B2C3D4-0005-4A5B-8C6D-555555555555',
            N'I am thinking about picking up something new this year. What do you suggest for backend and frontend?',
            NULL,
            DATEADD(DAY, -6, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984', -- JanK
            'A1B2C3D4-0003-4A5B-8C6D-333333333333'
           ),
           ('B1B2C3D4-0006-4A5B-8C6D-666666666666',
            N'For backend, ASP.NET Core is still super solid and fast. On the frontend, React or Next.js remains a safe bet.',
            NULL,
            DATEADD(DAY, -5, SYSUTCDATETIME()),
            '06078890-241D-49EE-923F-512EBB4B9442', -- MariaW
            'A1B2C3D4-0003-4A5B-8C6D-333333333333'
           ),
           ('B1B2C3D4-0007-4A5B-8C6D-777777777777',
            N'Agreed! Also worth checking out Blazor if you want to stick to C# across the entire stack.',
            NULL,
            DATEADD(DAY, -4, SYSUTCDATETIME()),
            '291D240A-25F6-4959-A8A9-C3A86FD67818', -- Admin
            'A1B2C3D4-0003-4A5B-8C6D-333333333333'
           ),

           ('B1B2C3D4-0008-4A5B-8C6D-888888888888',
            N'What kind of projects helped you land your first developer job? Looking for some inspiration.',
            NULL,
            DATEADD(DAY, -3, SYSUTCDATETIME()),
            '06078890-241D-49EE-923F-512EBB4B9442', -- MariaW
            'A1B2C3D4-0004-4A5B-8C6D-444444444444'
           ),
           ('B1B2C3D4-0009-4A5B-8C6D-999999999999',
            N'Building a full-stack forum or blog engine with authentication, soft deletes, and pagination is actually a great showcase!',
            NULL,
            DATEADD(DAY, -2, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984', -- JanK
            'A1B2C3D4-0004-4A5B-8C6D-444444444444'
           ),

           ('B1B2C3D4-0010-4A5B-8C6D-101010101010',
            N'This is an old post inside a soft-deleted thread for testing query filters.',
            DATEADD(DAY, -1, SYSUTCDATETIME()),
            DATEADD(DAY, -20, SYSUTCDATETIME()),
            'F733D7C9-CED0-4B1F-804D-22D3A64B2984', -- JanK
            'A1B2C3D4-0005-4A5B-8C6D-555555555555'
           )
GO
