@echo off
set "dbInstance=BlogServer"
echo Setting db instance as %dbInstance%
set "dbName=Blog"
echo Setting db name as %dbName%


echo Setting up SQL LocalDB database instance %dbInstance% started...
REM -s is for starting
sqllocaldb create %dbInstance% -s
echo Database instance done

echo Setting up Database %dbName% started...

dotnet build 

dotnet ef database update


echo Seeding data...
REM -i -- input file
sqlcmd -S "(LocalDB)\%dbInstance%" -i ".\DataAccess\Scripts\InsertData.sql"
echo Seeding data done


echo Setting up %dbName% done
