import pyodbc

CONN_STR = (
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=sql5113.site4now.net;"
    "DATABASE=db_acb936_swimgoprod;"
    "UID=db_acb936_swimgoprod_admin;"
    "PWD=Asd123@#"
)

# clearly female first names wrongly defaulted to male
FEMALE_FIX = {
    "ايلن",
    "جاسمين",
    "ديالا",
    "شام",
    "عليا",
    "غزل",
    "ليليا",
    "لين",
    "لينا",
    "مريم",
    "مياس",
    "نويا",
    "رقية",  # already F via ة? رقية ends with ة - was F via heuristic
}

conn = pyodbc.connect(CONN_STR, autocommit=False)
cur = conn.cursor()
updated = 0
cur.execute(
    """
    SELECT p.Id, p.FullName, p.Gender
    FROM Players p
    INNER JOIN PlayerClub pc ON pc.PlayerId = p.Id
    WHERE pc.ClubId = 2 AND p.IsDeleted = 0
    """
)
rows = cur.fetchall()
for pid, name, gender in rows:
    first = (name or "").split()[0]
    if first in FEMALE_FIX and gender != 2:
        cur.execute("UPDATE Players SET Gender=2 WHERE Id=?", pid)
        updated += 1
        print("fixed", name, "M->F")

conn.commit()
print("updated", updated)
conn.close()
