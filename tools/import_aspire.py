import base64
import hashlib
import os
import re
import struct
import uuid
from collections import defaultdict
from datetime import datetime

import openpyxl
import pyodbc

EXCEL_PATH = r"C:\Users\MahmoudYoussry\Downloads\اسبايرررررررررررر.xlsx"
CLUB_ID = 2
PARENT_ROLE_ID = "ff7195a5-9a71-48d6-9678-6e40109716c0"
CONN_STR = (
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=sql5113.site4now.net;"
    "DATABASE=db_acb936_swimgoprod;"
    "UID=db_acb936_swimgoprod_admin;"
    "PWD=Asd123@#"
)

MALE = 1
FEMALE = 2

FEMALE_FIRST = {
    "سما", "منار", "حنين", "حلا", "زينة", "مني", "تسنيم", "تاليا", "حنان", "تمارا",
    "همس", "كنزي", "هيا", "هلا", "هنا", "مايا", "ليلي", "لارا", "سيلا", "ملك",
    "نور", "سارة", "ريتال", "فريدة", "جنة", "مارية", "فاطمة", "دان", "جودي",
    "كارما", "وهن", "ليلاس", "جيسيكا", "عالية", "ناديا", "سيليا", "نيللي", "سلوي",
    "لي",  # لي لي ...
}

MALE_FIRST = {
    "ياسين", "تميم", "بجاد", "اسر", "سليم", "ادم", "سيف", "عبدالرشيد", "محمد",
    "سند", "علي", "اسماعيل", "خليل", "عبدالرحمن", "يحيي", "يونس", "سالم", "يوسف",
    "عمر", "حمزة", "نوح", "مازن", "مختار", "كريم", "زين", "انطون", "عدي", "عمار",
    "مصطفي", "احمد",
}


def identity_hash(password: str) -> str:
    salt = os.urandom(16)
    iter_count = 100_000
    prf = 2  # HMAC-SHA512
    subkey = hashlib.pbkdf2_hmac(
        "sha512", password.encode("utf-8"), salt, iter_count, dklen=32
    )
    out = bytearray()
    out.append(0x01)
    out += struct.pack(">I", prf)
    out += struct.pack(">I", iter_count)
    out += struct.pack(">I", len(salt))
    out += salt
    out += subkey
    return base64.b64encode(bytes(out)).decode("ascii")


def parse_dob(raw):
    if raw is None:
        return None
    s = str(raw).strip()
    if not s:
        return None
    # special broken value
    if s.replace("\\", "") in ("111984",) or s in ("\\1\\11984", "1\\11984"):
        return datetime(1984, 1, 1)
    s = s.replace("\\\\", "\\")
    parts = [p for p in re.split(r"[\\/\-.]", s) if p != ""]
    if len(parts) != 3:
        return None
    try:
        d, m, y = int(parts[0]), int(parts[1]), int(parts[2])
        if y < 100:
            y += 2000
        return datetime(y, m, d)
    except Exception:
        return None


def infer_gender(full_name: str) -> int:
    first = full_name.split()[0] if full_name.split() else ""
    if first in FEMALE_FIRST:
        return FEMALE
    if first in MALE_FIRST:
        return MALE
    # heuristic: many Arabic female names end with ة / ا / ي soft patterns - default male
    if first.endswith("ة") or first in {"جودي", "كارما", "ليلاس", "ناديا", "عالية"}:
        return FEMALE
    return MALE


def parent_name_from_players(players):
    """players: list of (name, dob)"""
    # if any has 2+ name parts, use rest after first from oldest with 2+ parts
    multi = [(n, d) for n, d in players if len(n.split()) >= 2]
    if multi:
        # prefer consistent rest-after-first; pick from oldest child with multi parts
        multi_sorted = sorted(multi, key=lambda x: x[1] or datetime.max)
        parts = multi_sorted[0][0].split()
        return " ".join(parts[1:])
    # single-name only: ولى امر + older player name
    oldest = sorted(players, key=lambda x: x[1] or datetime.max)[0]
    return f"ولى امر {oldest[0]}"


def main():
    wb = openpyxl.load_workbook(EXCEL_PATH)
    rows = list(wb.active.iter_rows(values_only=True))[1:]

    excel = []
    by_phone = defaultdict(list)
    for r in rows:
        name = str(r[1]).strip() if r[1] else ""
        phone = str(r[3]).strip() if r[3] else ""
        if phone.endswith(".0"):
            phone = phone[:-2]
        dob = parse_dob(r[2])
        if not name or not phone:
            print("SKIP incomplete", r)
            continue
        if dob is None:
            print("WARN bad dob, defaulting 2000-01-01", name, r[2])
            dob = datetime(2000, 1, 1)
        gender = infer_gender(name)
        excel.append({"name": name, "phone": phone, "dob": dob, "gender": gender})
        by_phone[phone].append((name, dob))

    parent_plan = {}
    for phone, kids in by_phone.items():
        parent_plan[phone] = parent_name_from_players(kids)

    print(f"excel rows={len(excel)} unique phones={len(parent_plan)}")
    print("single-name parent:", parent_plan.get("01039139105"))

    conn = pyodbc.connect(CONN_STR, autocommit=False)
    cur = conn.cursor()

    # existing parents by phone
    cur.execute("SELECT Id, Phone, FullName, UserId FROM Parent WHERE IsDeleted=0")
    parents_by_phone = {}
    for pid, phone, full, uid in cur.fetchall():
        if phone:
            parents_by_phone[phone.strip()] = {"id": pid, "name": full, "userId": uid}

    # existing club-2 players by name
    cur.execute(
        """
        SELECT p.Id, p.FullName, p.ParentId
        FROM Players p
        INNER JOIN PlayerClub pc ON pc.PlayerId = p.Id
        WHERE pc.ClubId = ? AND p.IsDeleted = 0
        """,
        CLUB_ID,
    )
    players_by_name = {}
    for pid, full, parent_id in cur.fetchall():
        if full:
            players_by_name[full.strip()] = {"id": pid, "parentId": parent_id}

    now = datetime.utcnow()
    created_parents = 0
    reused_parents = 0
    created_players = 0
    skipped_players = 0
    linked_players = 0
    unknown_gender_names = set()

    try:
        # 1) ensure parents
        phone_to_parent_id = {}
        for phone, pname in parent_plan.items():
            if phone in parents_by_phone:
                phone_to_parent_id[phone] = parents_by_phone[phone]["id"]
                reused_parents += 1
                continue

            user_id = str(uuid.uuid4())
            username = str(uuid.uuid4())
            pwd_hash = identity_hash(phone)
            security = str(uuid.uuid4()).replace("-", "").upper()
            concurrency = str(uuid.uuid4())

            cur.execute(
                """
                INSERT INTO Users
                (Id, FullName, ExternalUserId, Type, DeviceToken, ImgProfilePath, IsActive, IsDeleted,
                 UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
                 PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
                 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
                VALUES (?, ?, NULL, 7, NULL, NULL, 1, 0,
                        ?, ?, NULL, NULL, 0,
                        ?, ?, ?, ?, 0,
                        0, NULL, 1, 0)
                """,
                user_id,
                pname,
                username,
                username.upper(),
                pwd_hash,
                security,
                concurrency,
                phone,
            )
            cur.execute(
                "INSERT INTO UserRoles (UserId, RoleId) VALUES (?, ?)",
                user_id,
                PARENT_ROLE_ID,
            )
            cur.execute(
                """
                INSERT INTO Parent
                (CreateUser, CreateUserName, UpdateUser, UpdateUserName, CreateDate, UpdateDate,
                 IsDeleted, DeleteUserId, UserId, FullName, Phone, Email, NationalId, IsActive,
                 BirthDate, ImagePath)
                OUTPUT INSERTED.Id
                VALUES (NULL, N'import', NULL, NULL, ?, NULL,
                        0, NULL, ?, ?, ?, NULL, NULL, 1,
                        ?, NULL)
                """,
                now,
                user_id,
                pname,
                phone,
                datetime(1, 1, 1),
            )
            parent_id = cur.fetchone()[0]
            phone_to_parent_id[phone] = parent_id
            parents_by_phone[phone] = {"id": parent_id, "name": pname, "userId": user_id}
            created_parents += 1

        # 2) players
        for row in excel:
            name = row["name"]
            phone = row["phone"]
            parent_id = phone_to_parent_id[phone]
            first = name.split()[0]
            if first not in FEMALE_FIRST and first not in MALE_FIRST:
                unknown_gender_names.add(name)

            existing = players_by_name.get(name)
            if existing:
                skipped_players += 1
                if existing["parentId"] != parent_id:
                    cur.execute(
                        "UPDATE Players SET ParentId=?, UpdateDate=?, UpdateUserName=N'import' WHERE Id=?",
                        parent_id,
                        now,
                        existing["id"],
                    )
                    existing["parentId"] = parent_id
                    linked_players += 1
                continue

            cur.execute(
                """
                INSERT INTO Players
                (CreateUser, CreateUserName, UpdateUser, UpdateUserName, CreateDate, UpdateDate,
                 IsDeleted, DeleteUserId, FullName, Phone, EmergencyContact, Email, NationalId,
                 MedicalNotes, SkillLevel, Gender, IsActive, BirthDate, ImagePath,
                 Backstroke, Breathing, Butterfly, Floating, Freestyle, LevelNote,
                 ParentId, Starts, UserId)
                OUTPUT INSERTED.Id
                VALUES (NULL, N'import', NULL, NULL, ?, NULL,
                        0, NULL, ?, NULL, ?, NULL, NULL,
                        NULL, 0, ?, 1, ?, NULL,
                        0, 0, 0, 0, 0, NULL,
                        ?, 0, NULL)
                """,
                now,
                name,
                phone,  # emergency contact = parent phone
                row["gender"],
                row["dob"],
                parent_id,
            )
            player_id = cur.fetchone()[0]
            cur.execute(
                "INSERT INTO PlayerClub (PlayerId, ClubId) VALUES (?, ?)",
                player_id,
                CLUB_ID,
            )
            players_by_name[name] = {"id": player_id, "parentId": parent_id}
            created_players += 1

        conn.commit()
        print("DONE")
        print(f"created_parents={created_parents} reused_parents={reused_parents}")
        print(f"created_players={created_players} skipped_existing={skipped_players} linked_existing={linked_players}")
        if unknown_gender_names:
            print("gender heuristic fallback names:")
            for n in sorted(unknown_gender_names):
                print(" ", n, "->", "F" if infer_gender(n) == FEMALE else "M")

        # verify
        cur.execute(
            """
            SELECT COUNT(*) FROM Players p
            INNER JOIN PlayerClub pc ON pc.PlayerId=p.Id
            WHERE pc.ClubId=? AND p.IsDeleted=0
            """,
            CLUB_ID,
        )
        print("club2 players now", cur.fetchone()[0])
        cur.execute(
            """
            SELECT COUNT(*) FROM Players p
            INNER JOIN PlayerClub pc ON pc.PlayerId=p.Id
            WHERE pc.ClubId=? AND p.IsDeleted=0 AND p.ParentId IS NOT NULL
            """,
            CLUB_ID,
        )
        print("club2 with parent", cur.fetchone()[0])
        cur.execute("SELECT COUNT(*) FROM Parent WHERE IsDeleted=0")
        print("parents now", cur.fetchone()[0])

    except Exception:
        conn.rollback()
        raise
    finally:
        conn.close()


if __name__ == "__main__":
    main()
