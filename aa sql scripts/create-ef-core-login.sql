
-- create login to be used from ef core projects

CREATE LOGIN ef_user_001 WITH PASSWORD = 'efcore@3000';
go

ALTER SERVER ROLE dbcreator ADD MEMBER ef_user_001;
go

SELECT r.name AS RoleName, m.name AS MemberName
FROM sys.server_role_members rm
JOIN sys.server_principals r ON rm.role_principal_id = r.principal_id
JOIN sys.server_principals m ON rm.member_principal_id = m.principal_id
WHERE m.name = 'ef_user_001';
go
