import pyodbc

CONN_STR = (
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=sql5113.site4now.net;"
    "DATABASE=db_acb936_swimgoprod;"
    "UID=db_acb936_swimgoprod_admin;"
    "PWD=Asd123@#"
)

NAMES = [
    "ايلن احمد سعيد عبدالغني",
    "جاسمين هيثم فهمي",
    "ديالا علي سلامة",
    "شام يوسف سالم",
    "عليا احمد محمد",
    "غزل خالد الطنبولي",
    "ليليا احمد عبدالله",
    "لين محمد علي",
    "لينا بسام ناجي",
    "مريم عمرو عبدالحميد عبدالعظيم",
    "مياس محمد العجلة",
    "نويا ايمن العطار",
    "خليل",
    "اسماعيل",
    "عبدالرشيد محمد عبدالرشيد",
    "لي لي علاء عصام الدين",
]

conn = pyodbc.connect(CONN_STR)
cur = conn.cursor()
for n in NAMES:
    cur.execute(
        "SELECT Id, FullName, Gender, ParentId, Phone, BirthDate FROM Players WHERE FullName=? AND IsDeleted=0",
        n,
    )
    print(cur.fetchone())

cur.execute("SELECT FullName, Phone FROM Parent WHERE Phone='01039139105'")
print("parent single", cur.fetchone())
cur.execute(
    "SELECT COUNT(*) FROM Parent WHERE IsDeleted=0 AND CreateUserName=N'import'"
)
print("imported parents", cur.fetchone()[0])
cur.execute(
    "SELECT COUNT(*) FROM Players WHERE IsDeleted=0 AND CreateUserName=N'import'"
)
print("imported players", cur.fetchone()[0])
conn.close()
