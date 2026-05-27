@echo off

FOR /L %%i IN (1,1,30) DO (
    echo Request %%i

    curl.exe http://localhost:8000/api/games ^
    -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI0MTU3ODZmNy1mODViLTRjMzMtYjg4Zi0xN2QzNzBjMTZkOGIiLCJlbWFpbCI6ImpvZ2Fkb3JAZmNnLmNvbSIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6IlVzZXIiLCJqdGkiOiIxNTIxNDgxNi05MTU1LTQxNjMtYmRjYy1mYzYyOWU1NDRkNjEiLCJuYmYiOjE3Nzk4NDg2NjQsImV4cCI6MTc3OTg1NTg2NCwiaXNzIjoiRkdDLVVzZXJzQVBJIiwiYXVkIjoiRkdDLUNsaWVudHMifQ.UE5GEJLaSoBRC95g91CS36zwt8plRMGzvDqkyQOmt7Y

    timeout /t 1 >nul
)

echo Finalizado
pause