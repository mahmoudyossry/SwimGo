import pyodbc

conn = pyodbc.connect(
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=sql5113.site4now.net;"
    "DATABASE=db_acb936_swimgoprod;"
    "UID=db_acb936_swimgoprod_admin;"
    "PWD=Asd123@#"
)
cur = conn.cursor()

for t in ["Parent", "Players", "PlayerClub", "Users", "UserRoles", "Roles"]:
    cur.execute(
        "SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE "
        "FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME=? ORDER BY ORDINAL_POSITION",
        t,
    )
    print("---", t)
    for r in cur.fetchall():
        print(r)

cur.execute("SELECT COUNT(*) FROM Parent WHERE IsDeleted=0")
print("parents", cur.fetchone()[0])
cur.execute("SELECT COUNT(*) FROM Players WHERE IsDeleted=0")
print("players", cur.fetchone()[0])

cur.execute(
    "SELECT TOP 3 Id, FullName, Phone, UserId, ParentId, Gender, BirthDate "
    "FROM Players WHERE IsDeleted=0 ORDER BY Id DESC"
)
print("sample players", cur.fetchall())

cur.execute(
    "SELECT TOP 3 Id, FullName, Phone, UserId, BirthDate FROM Parent WHERE IsDeleted=0 ORDER BY Id DESC"
)
print("sample parents", cur.fetchall())

cur.execute("SELECT Id, Name FROM Roles WHERE Name IN (N'Parent', N'Player')")
print("roles", cur.fetchall())

cur.execute(
    "SELECT TOP 5 Id, UserName, PhoneNumber, Type, FullName, IsActive, LEN(PasswordHash) "
    "FROM Users ORDER BY Id DESC"
)
print("users", cur.fetchall())

cur.execute("SELECT Type, COUNT(*) FROM Users GROUP BY Type")
print("types", cur.fetchall())

# existing password hash sample for parent/player
cur.execute(
    "SELECT TOP 1 PasswordHash FROM Users WHERE Type IN (5,7) AND PasswordHash IS NOT NULL"
)
row = cur.fetchone()
print("hash_sample", row[0] if row else None)

# existing names in club 2
cur.execute(
    """
    SELECT p.FullName
    FROM Players p
    INNER JOIN PlayerClub pc ON pc.PlayerId = p.Id
    WHERE pc.ClubId = 2 AND p.IsDeleted = 0
    """
)
names = [r[0] for r in cur.fetchall()]
print("club2 players count", len(names))
print("club2 sample", names[:20])

conn.close()
