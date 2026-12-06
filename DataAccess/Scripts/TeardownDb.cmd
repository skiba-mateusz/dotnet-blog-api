@echo off

set "dbInstance=BlogServer"
echo Setting db instance as %dbInstance%
set "dbName=Blog"
echo Setting db name as %dbName%


echo Dropping database %dbName%...
REM -S -- server connection
REM -Q -- query to be executed
sqlcmd -S "(LocalDB)\%dbInstance%" -Q "use master; if exists (select 1 from master.dbo.sysdatabases where name = N'%dbName%') begin drop database [%dbName%] end"
echo Dropped database %dbName%

echo Stopping %dbInstance% server...
sqllocaldb stop %dbInstance%
echo Deleting %dbInstance% server...
sqllocaldb delete %dbInstance%

echo Deleting %dbName% database files...
if exist "%userprofile%\%dbName%.mdf" del "%userprofile%\%dbName%.mdf"
if exist "%userprofile%\%dbName%_log.ldf" del "%userprofile%\%dbName%_log.ldf"
echo Deleted %dbName% database files

echo Delete %dbName% done
