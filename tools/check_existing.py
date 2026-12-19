import pyodbc
import openpyxl
import re
from collections import defaultdict
from datetime import datetime

conn = pyodbc.connect(
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=sql5113.site4now.net;"
    "DATABASE=db_acb936_swimgoprod;"
    "UID=db_acb936_swimgoprod_admin;"
    "PWD=Asd123@#"
)
cur = conn.cursor()

cur.execute(
    """
    SELECT p.Id, p.FullName, p.Phone, p.ParentId, p.UserId, p.Gender, p.BirthDate
    FROM Players p
    INNER JOIN PlayerClub pc ON pc.PlayerId = p.Id
    WHERE pc.ClubId = 2 AND p.IsDeleted = 0
    """
)
existing = cur.fetchall()
print("club2 players", len(existing))
print("without parent", sum(1 for r in existing if r[3] is None))
print("without user", sum(1 for r in existing if r[4] is None))

cur.execute("SELECT Id, FullName, Phone, UserId FROM Parent WHERE IsDeleted=0")
parents = cur.fetchall()
print("all parents", parents)

# excel names
wb = openpyxl.load_workbook(r"C:\Users\MahmoudYoussry\Downloads\اسبايرررررررررررر.xlsx")
rows = list(wb.active.iter_rows(values_only=True))[1:]
excel_names = []
for r in rows:
    name = str(r[1]).strip() if r[1] else ""
    phone = str(r[3]).strip() if r[3] else ""
    dob = r[2]
    excel_names.append((name, phone, dob))

existing_names = {r[1].strip() for r in existing if r[1]}
missing = [x for x in excel_names if x[0] not in existing_names]
print("excel rows", len(excel_names))
print("already exist by exact name", len(excel_names) - len(missing))
print("missing", len(missing))
for m in missing:
    print(" MISSING", m)

# phones of existing parents
parent_phones = { (p[2] or "").strip() for p in parents }
excel_phones = sorted({x[1] for x in excel_names if x[1]})
print("unique excel phones", len(excel_phones))
print("phones already have parent", sum(1 for p in excel_phones if p in parent_phones))
print("phones needing parent", sum(1 for p in excel_phones if p not in parent_phones))

conn.close()
