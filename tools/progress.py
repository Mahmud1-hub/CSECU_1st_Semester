"""Where every course stands: the table behind the Saturday check-in.

    python -I tools/progress.py            the table and a suggestion
    python -I tools/progress.py --hook     the same, but only when a check-in is due (SessionStart hook)
    python -I tools/progress.py --date 2027-01-09   pretend it is that day

Each course is nine sets of work (Set 1 to 9). A week list (schedule/src/week-NN.md) says which sets it holds in its
front matter, `sets: C 1, MAT 135 1`; the ticks under the course's heading say how much of them is done.
Reads only; standard library only.
"""
import datetime as D, math, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SETS = 9
# name, hours of learning and problem sets in the whole programme (SYLLABUS section 2)
COURSES = [("C", 27), ("MAT 135", 21), ("MAT 133", 19), ("EEE", 19), ("CSE 111", 10.5), ("CSE 116", 10.5)]
START, LAST = D.date(2026, 12, 28), D.date(2027, 3, 4)          # first study day, last study day before the holiday
SATURDAY2 = D.date(2027, 1, 2)                                   # Week 2 begins; every later week begins on a Saturday
WEEKS = 10


def read(p):
    try:
        return open(os.path.join(ROOT, p), encoding="utf8").read().replace("\r", "")
    except OSError:
        return ""


def week_of(day):
    return 1 if day < SATURDAY2 else 2 + (day - SATURDAY2).days // 7


def begins(n):
    return START if n == 1 else SATURDAY2 + D.timedelta(7 * (n - 2))


def course_in(text):
    return [c for c, _ in COURSES if re.search(rf"(?<![A-Za-z0-9]){re.escape(c)}(?![A-Za-z0-9])", text)]


def load(today):
    st = {c: dict(done=0.0, given=set(), last=None) for c, _ in COURSES}
    lists = 0
    for n in range(1, WEEKS + 1):
        t = read(f"schedule/src/week-{n:02d}.md")
        if not t:
            continue
        lists = n
        m = re.search(r"^sets:\s*(.+)$", t, re.M)
        sets = {}
        for c, nums in re.findall(r"\s*([A-Z][A-Za-z]*(?: \d{3})?)((?: \d)+)\s*(?:,|$)", m[1] if m else ""):
            sets[c] = [int(x) for x in nums.split()]
        for head, body in re.findall(r"^## (.+)\n([\s\S]*?)(?=^## |\Z)", t, re.M):
            for c in course_in(head)[:1]:
                yes, no = body.count("| ✅ |"), body.count("| ⬜ |")
                if c in sets and yes + no:
                    st[c]["done"] += len(sets[c]) * yes / (yes + no)
                    st[c]["given"] |= set(sets[c])
    for row in re.findall(r"^\| \d+ \| (\d{4}-\d\d-\d\d)[^|]*\| ([^|]*)\|[^|]*\|[^|]*\| ([^|]*)\|", read("ATTENDANCE.md"), re.M):
        if re.search("present|partial", row[2], re.I):
            for c in course_in(row[1]):
                st[c]["last"] = D.date.fromisoformat(row[0])
    return st, lists


def report(today):
    st, lists = load(today)
    week = week_of(today)
    left = max(1, WEEKS - max(week, 1) + 1)                      # weeks that can still be used, this one included
    out, rank = [], []
    for c, hours in COURSES:
        s = st[c]
        todo = SETS - s["done"]
        behind = (week - 1) * SETS / WEEKS - s["done"]           # sets behind an even pace
        idle = (today - (s["last"] or START)).days
        rank.append((behind * hours / 20 + max(idle, 0) / 14 + hours / 200, c))
        out.append(f"| {c} | {s['done']:.1f} of {SETS} ({100 * s['done'] / SETS:.0f}%) | "
                   f"{'never' if not s['last'] else str(s['last']) + f' ({idle} days ago)'} | {todo / left:.1f} | {todo * hours / SETS / left:.1f} h |")
    todo = sum(SETS - st[c]["done"] for c, _ in COURSES)
    need = todo / left
    k = min(len(COURSES), max(2, math.ceil(need - 0.05)))
    order = [c for _, c in sorted(rank, reverse=True)]
    print(f"Week {week} of {WEEKS} ({begins(week)} to {min(begins(week + 1) - D.timedelta(1), LAST)}); {left} week(s) left before the holiday, this one included; finals 2027-03-14.")
    print("\n| Course | Done | Last taken | Sets needed per week | Study time per week |\n|---|---|---|---|---|\n" + "\n".join(out))
    print(f"\nWork left: {todo:.1f} course-sets, so {need:.1f} a week from now on. Most in need first: {', '.join(order)}.")
    print(f"At that pace, take {k} course(s) this week" + (", and two sets of some of them" if need > 6 else "") + f". If they take fewer, the rate for the {left - 1} week(s) after rises to "
          + "; ".join(f"{(todo - x) / max(1, left - 1):.1f} with {x}" for x in range(2, 7)) + ".")
    due = [f"{c} {name}" for c, _ in COURSES for name, n in (("CT 1", 3), ("Midterm", 6), ("CT 2", 9)) if n - 0.05 <= st[c]["done"] < n + 3]
    if due:
        print("Tests now open to choose (skip any already in GRADEBOOK.md): " + ", ".join(due) + ".")


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf8")
    a = sys.argv[1:]
    today = D.date.fromisoformat(a[a.index("--date") + 1]) if "--date" in a else D.date.today()
    if "--hook" in a:
        w = week_of(today)
        if today < SATURDAY2 or today > LAST or read(f"schedule/src/week-{w:02d}.md"):
            sys.exit(0)
        print(f"WEEKLY CHECK-IN DUE (Week {w}). Before anything else, run .claude/skills/week/SKILL.md: tell the student how each course is going and ask "
              "which courses and tests to take this week. Current state:\n")
    report(today)
