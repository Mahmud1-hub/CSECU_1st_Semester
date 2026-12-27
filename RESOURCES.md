# Resources

One list per subject pair, compiled from the source maps in `<COURSE>/research/source-map.md` (2026-12-04).
**Tags:** **Primary** = the thing to work through; **Supplement** = use when stuck or for extra drill; **Reference** = look-ups and depth.
**(official text)** = named in the CU OBE syllabus outline (`library/00_Official/`).
Books live locally in `library/` (git-ignored, never pushed). "PDF = printed + N" gives the page offset; maps hold exact pages per unit.

**When:** "W1, W2, W3" below mean **Set 1, 2, 3** of a course (Block 1 = Sets 1–3, Block 2 = Sets 4–6, Block 3 = Sets 7–9); a set is taken in the week the student chooses it.
**People first:** study from these books, courses and teachers; Claude's sheets only point to them.

| Block 1 week | CSE 111 | CSE 113/114 | CSE 116 | EEE 121/122 | MAT 133 | MAT 135 |
|---|---|---|---|---|---|---|
| W1 | I-1.1–I-1.4 | C-1.1–C-1.3, C-1.4 (start) | T-1.5, T-1.8 | E-1.1–E-1.3, L-1.1 | D-1.1, D-1.2, D-1.3 (start) | M-1.0, M-1.2, M-1.4 (start) |
| W2 | I-1.5–I-1.7 | C-1.4–C-1.5, C-1.6 (start) | T-1.1–T-1.4 | E-1.4–E-1.5, E-1.6 (start), L-1.2 | D-1.3–D-1.4, D-1.5 (start) | M-1.4–M-1.7, M-1.1 |
| W3 | I-1.8–I-1.9 | C-1.6–C-1.9 | T-1.6–T-1.7 | E-1.6–E-1.7, L-1.3 | D-1.5–D-1.8 | M-1.3, M-1.8 |

---

## CSE 111 Introduction to Computer Science

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| Forouzan, Mosharraf, *Foundations of Computer Science* (official text; library copy is 5e 2023, syllabus names 4e) | `library/CSE_111_Intro_CS/Forouzan - Foundations of Computer Science.pdf`, PDF = printed + 20 | Primary | I-1.2–I-1.9, I-2.1–I-3.5 | Block 1 W1–W3; Blocks 2, 3 | Main reading for representation, Boolean algebra (App. E), organisation, OS, networks, security. Its text layer shows minus signs as "2": read problems on the page image |
| Franchitti, *Introduction to Computer Science* (OpenStax 2024) (official text) | `library/CSE_111_Intro_CS/Franchitti - Introduction to Computer Science (OpenStax, 2024).pdf`, PDF = printed + 10; web: https://openstax.org/details/books/introduction-computer-science | Primary | I-1.1, I-1.3, I-2.4, I-2.6 | Block 1 W1; Block 2 | First read for central ideas and computational thinking; web view is easier on a phone |
| Warford, *Computer Systems* 4e (official text) | `library/CSE_111_Intro_CS/Warford - Computer Systems (4th ed, 2016).pdf`, PDF pages only | Supplement | I-1.4–I-1.8, I-2.1, I-2.7 | Block 1 W1–W3 | Exercise bank (binary, ASCII, UTF-8, IEEE 754); ch.3 Problems 56–73 are C warm-ups for Project P1 |
| Kernighan, *Understanding the Digital World* (official text) | `library/CSE_111_Intro_CS/Kernighan - Understanding the Digital World (2017).pdf`, PDF = printed + 18 | Supplement | I-1.2, I-1.4, I-1.8, I-2.x, I-3.3–I-3.5 | Block 1 W1, W3; Blocks 2, 3 | Short readable second view; device classes, cloud, networks, privacy |
| Justice, *How Computers Really Work* (official text) | `library/CSE_111_Intro_CS/Justice - How Computers Really Work (2020).pdf`, PDF = printed + 24 | Supplement | I-1.4, I-1.9, I-2.1, I-2.4 | Block 1 W1, W3; Block 2 | Gates and adders (ch.4–5) as a second explanation for I-1.9 |
| Denning, Martell, *Great Principles of Computing* (official text) | `library/CSE_111_Intro_CS/Denning, Martell - Great Principles of Computing (2015).pdf`, PDF = printed + 19 | Reference | I-1.1, I-2.1, I-2.2, I-3.1, I-3.3 | Block 1 W1; Blocks 2, 3 | Principles view (depth/enrichment), not first learning |
| Aho, Ullman, *Foundations of Computer Science, C Edition* (official text) | `library/CSE_111_Intro_CS/Aho, Ullman - Foundations of Computer Science, C Edition.pdf`, PDF = printed + 15 | Reference | I-1.9, I-3.2 | Block 1 W3; Block 3 | §12.5–12.6 minterms and K-maps with exercises |
| Norton, *Introduction to Computers* 6e | `library/CSE_111_Intro_CS/Norton - Introduction to Computers (6th ed).pdf`, PDF pages only (offset not checked) | Reference | I-1.7, I-2.3 | Block 1 W2; Block 2 | EBCDIC overview; storage/I-O chapters not yet page-mapped (verify before Block 2) |
| Lesson handout, Ch 2 Number Systems (scanned) | `library/CSE_111_Intro_CS/Computer Fundamentals - Lesson Handout from Ch 2 Number Systems (scanned).pdf` | Reference | I-1.4, I-1.5, I-1.7 | Block 1 W1–W2 | Likely covers base-$r$ complement, EBCDIC zoned/packed, Gray code; inner pages unverified, check visually |
| M.P. Singh, *Computer Fundamentals* (scanned) | `library/CSE_111_Intro_CS/M.P. Singh - Computer Fundamentals (scanned).pdf` | Reference | — | — | Not mapped (images not extractable) |
| Beej's Guide to Learning Computer Science (official text) | https://beej.us/guide/bglcs/ | Reference | I-1.3, I-3.2 | Block 1 W1; Block 3 | Problem-solving habits; chapters not yet mapped |
| Harvard CS50x 2026, Week 0 | https://cs50.harvard.edu/x/weeks/0/ | Primary | I-1.1, I-1.3, I-1.4, I-1.7 | Block 1 W1 (Day 1) | Course hook; watch in 2–3 sittings, notes only on representation and abstraction |
| Crash Course Computer Science (PBS) | https://www.youtube.com/playlist?list=PL8dPuuaLjXtNlUrzyH5r6jN9ulIgZBpdo | Supplement | many (episode list in map §3) | Block 1 W1–W3; Blocks 2, 3 | One 10–12 min episode before each unit's reading (#4 Binary, #3 Logic Gates, …) |
| Computerphile, "Characters, Symbols and the Unicode Miracle" | https://www.youtube.com/watch?v=MijmeoH9LT4 | Primary | I-1.7 | Block 1 W2 | Watch, then encode 4 characters to UTF-8 by hand. ID via mirror |
| Computerphile, "Floating Point Numbers" | YouTube search `Computerphile Floating Point Numbers` | Supplement | I-1.6 | Block 1 W2 | Intuition before Fz §3.2.3. ID not confirmed |
| Computerphile, "Public Key Cryptography" | https://www.youtube.com/watch?v=GSIDS_lvRv4 | Primary | I-3.4 | Block 3 | Watch, then toy RSA by hand. ID via mirror |
| MIT Missing Semester 2020, "Data Wrangling" | https://missing.csail.mit.edu/2020/data-wrangling/ | Primary | I-3.5, I-3.6 | Block 3 | Do the exercises in Git Bash; shared with CSE 116 |
| MIT Missing Semester 2026 | https://missing.csail.mit.edu/ | Supplement | I-2.7, I-3.5 | Blocks 2, 3 | Dev environment and debugging lectures for IDE/LSP/debugger |
| IBM docs: zoned and packed decimal | https://www.ibm.com/support/knowledgecenter/ssw_ibm_i_72/rzasd/zodecfo.htm ; https://www.ibm.com/support/knowledgecenter/en/ssw_ibm_i_73/rzasd/padecfo.htm | Reference | I-1.7 | Block 1 W2 | Sign-nibble rules; confirm exam convention against the handout. Not fetched |
| nand2tetris, Project 1 | https://www.nand2tetris.org | Supplement (Enrichment) | I-1.9 | Block 1 W3 | Build gates from NAND in the simulator. Not checked |
| Ben Eater, 8-bit computer | https://eater.net/8bit | Supplement (Enrichment) | I-2.1 | Block 2 | Bus, ALU, RAM videos only. Not checked |
| Past papers | `library/01_Past_Papers/CSE_111/` | Primary (exam drill) | all | every week | 2–3 past items per unit; recycled items listed in map §4 |

## CSE 113 + CSE 114 Structured Programming (C)

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| King, *C Programming: A Modern Approach* 2e (official text) | `library/CSE_113_114_C_Programming/King - C Programming, A Modern Approach (2nd ed).pdf`, PDF = printed + 29 | Primary | all C-units | Block 1 W1–W3; Blocks 2, 3 | Read the chapter, then the exercises listed per unit in the map; W-marked answers at knking.com/books/c2 (TLS failed here, check in browser). Never peek before attempting |
| Balagurusamy, *Programming in ANSI C* 6e | `library/CSE_113_114_C_Programming/Balagurusamy - Programming in ANSI C.pdf`, PDF = printed + 12 | Supplement | C-1.2–C-1.7, C-2.x, C-3.x | Block 1 W1–W3; Blocks 2, 3 | Pattern and series drills King lacks (Ch 6); closest to CU question style. Worked answers in the Balagurusamy Exercise Solutions PDF |
| Hall, *Beej's Guide to C Programming* | `library/CSE_113_114_C_Programming/Hall - Beej's Guide to C Programming.pdf`, PDF = printed + 10 | Supplement | C-1.1–C-1.7, C-2.x, C-3.x | Block 1 W1–W3 | Quick friendly re-read |
| Prinz, Crawford, *C in a Nutshell* (official text) | `library/CSE_113_114_C_Programming/Prinz, Crawford - C in a Nutshell.pdf`, PDF = printed + 18 | Reference | C-1.1, C-1.4, C-2.7, C-3.6, C-3.7 | as needed | Precedence table, padding, gcc, make |
| Moffat, *Programming, Problem Solving and Abstraction with C* (official text) | `library/CSE_113_114_C_Programming/Moffat - Programming, Problem Solving and Abstraction with C (Pearson 2013).pdf` (scanned, ≈ +10 inferred) | Reference | C-1.8, C-1.9, C-2.x, C-3.x | as needed | Cite by printed page; not searchable |
| Darnell, *C: A Software Engineering Approach* (official text) | not in library | — | — | — | Not mapped |
| Hoover, *System Programming with C and Unix* | `library/CSE_113_114_C_Programming/Hoover - System Programming with C and Unix (2010).pdf` | Reference (Enrichment) | C-3.4, C-3.7 | Block 3 | Not mapped for C |
| Harvard CS50x 2026, Weeks 1–5 | https://cs50.harvard.edu/x/ | Primary (lecture) | Wk 1: C-1.x; Wk 2–5: C-2.x, C-3.x | Block 1 W1–W3 (Wk 1); Blocks 2, 3 | Watch at 1.25–1.5x split by chapter markers; rewrite examples without `cs50.h` |
| CS50x Problem Set 1 (Mario-less, Cash) | https://cs50.harvard.edu/x/psets/1/ | Supplement | C-1.3, C-1.6 | Block 1 W2–W3 | Pattern and loop practice |
| freeCodeCamp "C Programming Tutorial for Beginners" | https://www.youtube.com/watch?v=KJgsSFOSQv0 | Supplement | C-1.1–C-1.7 | Block 1 W1 | One fast overview at 1.5x, ~2 pom; too shallow for exam depth. Not opened |
| Neso Academy "C Programming & Data Structures" | https://www.youtube.com/playlist?list=PLBlnK6fEyqRhX6r2uhhlubuF5QextdCSM | Supplement | C-1.4, C-1.6, C-2.x | Block 1 W1–W3 (after check) | Operator/trace videos. Channel and contents not verified: check before scheduling |
| MIT OCW 6.087 Practical Programming in C | https://ocw.mit.edu/courses/6-087-practical-programming-in-c-january-iap-2010/pages/lecture-notes/ | Supplement | C-2.4–C-3.7 | Blocks 2, 3 | Compact second view after King |
| MIT OCW 6.S096 (C lectures only) | https://ocw.mit.edu/courses/electrical-engineering-and-computer-science/6-s096-effective-programming-in-c-and-c-january-iap-2014/lecture-notes/MIT6_S096IAP14_Lecture3S.pdf | Reference (Enrichment) | C-3.2, C-3.7 | Block 3 | Optional; skip C++ |
| Exercism C track | https://exercism.org/tracks/c | Supplement | from C-1.7 | Block 1 W3; Blocks 2, 3 | 1–2 exercises per unit; Makefile may need `CC=gcc` (untested) |
| cppreference: C | https://en.cppreference.com/w/c | Reference | all | as needed | Exact behaviour of `scanf`, `fgets`, `realloc`; precedence. Not fetched |
| AddressSanitizer (`-fsanitize=address`) | installed clang | Reference (tool) | C-2.5, C-3.2, C-3.3 | Blocks 2, 3 | Out-of-bounds and use-after-free work; leak detection NOT supported on this Windows build |
| Practice Problem Set, Program Output Practice, Lab Finals | `library/01_Past_Papers/CSE_113_114/` | Primary (CSE 114 checklist) | all | every week | 40-item Practice Set = CSE 114 checklist; Output Practice = tracing drills. Lab Final 2022 has Java/C++ items: treat as C practice only |
| Past finals (2026 full, older sampled) | `library/01_Past_Papers/CSE_113_114/` | Primary (exam drill) | all | every week | Highest yield: pre/post-increment traces, loop conversion |

## CSE 116 System and Software Tools Lab

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| Kernighan, Pike, *The UNIX Programming Environment* (official text) | `library/CSE_116_Unix_Tools/Kernighan, Pike - The UNIX Programming Environment (1984).pdf`, PDF = printed + 12 | Primary | T-1.3, T-1.5–T-1.7, T-2.5, T-2.6, T-3.6 | Block 1 W1–W3; Blocks 2, 3 | Ch 1 + Ex 1-1, 1-4–1-7; skip `ed` and 1984-only commands (Ex 1-2 skipped, Ex 1-3 adapted) |
| Hahn, *Guide to Unix and Linux* (official text) | `library/CSE_116_Unix_Tools/Hahn - Harley Hahn's Guide to Unix and Linux (2008).pdf`, PDF = printed + 35 | Primary | T-1.1, T-1.2 | Block 1 W2 | Excerpt only (printed pp. 1–151); man pages, regex, vi chapters missing |
| Barrett, *Efficient Linux at the Command Line* | `library/CSE_116_Unix_Tools/Barrett - Efficient Linux at the Command Line (2022).pdf`, PDF = printed + 16 | Supplement | T-1.2, T-1.5–T-1.8, T-2.4–T-2.7 | Block 1 W1–W3; Block 2 | Modern bash second view; no exercises |
| Janssens, *Data Science at the Command Line* 2e (official text) | `library/CSE_116_Unix_Tools/Janssens - Data Science at the Command Line (2nd ed).epub` | Supplement | T-2.7, T-3.2 | Blocks 2, 3 | Ch 5 scrubbing, Ch 6 make |
| *UNIX Power Tools* 3e (official text) | not in library | — | — | — | Not available |
| Hoover, *System Programming with C and Unix* | `library/CSE_113_114_C_Programming/Hoover - System Programming with C and Unix (2010).pdf`, PDF = printed + 13 | Primary (Blocks 2–3) | T-2.1, T-2.8, T-3.1, T-3.2 | Blocks 2, 3 | gdb text: translate with the lldb map in source-map §2 |
| Unix Tutorial | `library/CSE_116_Unix_Tools/Unix Tutorial.pdf` | Supplement | T-1.5–T-1.7 | Block 1 W1, W3 | Preview/excerpt only (ends Ch 9); TOC numbers do not match footers |
| Vim cheat sheets (phoenixNAP; Neovim Reference) | `library/CSE_116_Unix_Tools/Vim Commands Cheat Sheet (phoenixNAP).pdf`, `.../Neovim Reference (marconlsantos).pdf` | Reference | T-2.2, T-2.3 | Block 2 | Keep open while drilling |
| Vim Notes (handwritten) | `library/CSE_116_Unix_Tools/Vim Notes.pdf` | Reference | T-2.2, T-2.3 | Block 2 | Checklist only; has errors (items 1, 31, 37) |
| MIT Missing Semester 2020: Shell; Version Control | https://missing.csail.mit.edu/2020/course-shell/ ; https://missing.csail.mit.edu/2020/version-control/ | Primary | T-1.2, T-1.5–T-1.8; T-3.3–T-3.5 | Block 1 W1–W3; Block 3 | Watch, then every exercise in Git Bash; Git lecture first 30 min in Block 1 |
| Missing Semester 2020: Shell Tools, Editors (Vim), Data Wrangling | https://missing.csail.mit.edu/2020/shell-tools/ ; …/editors/ ; …/data-wrangling/ | Primary | T-2.2–T-2.7, T-3.6 | Blocks 2, 3 | Substitute a local text file for the ssh log |
| Missing Semester 2020: Command-line Env., Debugging, Metaprogramming | https://missing.csail.mit.edu/2020/command-line/ ; …/debugging-profiling/ ; …/metaprogramming/ | Supplement | T-1.2, T-3.1, T-3.2 | Block 1 W2; Block 3 | Skip job control, tmux, Linux profilers |
| Missing Semester 2020 YouTube playlist | https://www.youtube.com/playlist?list=PLyzOVJj3bHQuloKGG59rS43e29ro7I57J | Primary | all | all blocks | Videos for the lectures above |
| Missing Semester 2026 index | https://missing.csail.mit.edu/ | Supplement | T-1.1–T-1.2, T-2.1, T-3.1 | Block 1 W2; Blocks 2, 3 | No Vim lecture in 2026: use 2020 |
| `vimtutor` (installed) | run `vimtutor`, `vimtutor -c 2` | Primary | T-2.2, T-2.3 | Block 2 | One full pass, repeat missed lessons |
| *Pro Git* 2e | https://git-scm.com/book/en/v2 | Primary | T-1.8, T-3.3–T-3.5 | Block 1 W1 (1.1–1.7, 2.1–2.3, 2.5); Block 3 | Local Git book is Bengali (excluded); Pro Git replaces it |
| Learn Git Branching | https://learngitbranching.js.org/ | Primary | T-3.3 | Block 3 | Main levels before branching in the real repo |
| GitHub Skills "Introduction to GitHub" | https://github.com/skills/introduction-to-github | Supplement | T-3.5 | Block 3 | Branch → PR → merge on GitHub |
| Shotts, *The Linux Command Line* | https://linuxcommand.org/tlcl.php | Supplement | T-1.3, T-1.5–T-1.7, T-2.4–T-2.6 | Block 1 W1–W3; Block 2 | Fills the Hahn gaps; chapter numbers not checked |
| man7.org man pages | https://man7.org/linux/man-pages/man1/ls.1.html | Reference | T-1.3 onward | Block 1 W2 onward | `man` is missing in Git Bash; read SYNOPSIS first |
| GNU coreutils / grep / sed / gawk / make manuals | https://www.gnu.org/software/coreutils/manual/ (and `/grep/`, `/sed/`, `/gawk/`, `/make/manual/`) | Reference | T-1.5–T-1.7, T-2.4–T-2.6, T-3.2 | as needed | Not fetched (gnu.org refused); standard URLs |
| LLDB GDB-to-LLDB map; LLDB tutorial | https://lldb.llvm.org/use/map.html ; https://lldb.llvm.org/use/tutorial.html | Primary; Supplement | T-3.1 | Block 3 | Keep the map open while debugging; tutorial URL inferred |
| OverTheWire Bandit | https://overthewire.org/wargames/bandit/ | Supplement (Enrichment) | T-3.7 | Block 3 (outside budget) | Levels 0–10; keep own notes |
| CSE 116 quiz | `library/01_Past_Papers/CSE_116/` | Primary (exam drill) | T-1.1, T-1.3, T-2.2 | Block 1 W2; Block 2 | 30 MCQs: 13 reading comprehension, 17 Vim/shell recall |

## EEE 121 + EEE 122 Electrical Engineering (theory + lab)

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| Floyd, Buchla, *Principles of Electric Circuits* 10e (official text) | `library/EEE_121_122_Circuits/Floyd, Buchla - Principles of Electric Circuits (10th ed).pdf`, PDF = printed + 1 | Primary | all E-units | Block 1 W1–W3; Blocks 2, 3 | First learning; odd answers PDF 1006–1019 |
| Boylestad, Olivari, *Introductory Circuit Analysis* 14e | `library/EEE_121_122_Circuits/Boylestad, Olivari - Introductory Circuit Analysis (14th ed).pdf`, PDF = printed + 2 | Primary (exam practice) | all E-units | Block 1 W1–W3; Blocks 2, 3 | CU exam figures come from here: drill its examples and odd problems after Floyd |
| Nilsson, Riedel, *Electric Circuits* 12e (official text names 10e) | `library/EEE_121_122_Circuits/Nilsson, Riedel - Electric Circuits (12th ed).pdf`, PDF = printed + 26 | Reference | E-1.x, E-2.x, E-3.x | as needed | Derivations and harder problems. Its solutions manual is an earlier edition: match by statement, never by number |
| Ch 12 AC handout | `library/EEE_121_122_Circuits/Chapter 12 - Fundamentals of Alternating Current (handout).pdf` | Supplement | E-3.1, E-3.3 | Block 3 | Worked phasor examples 12-5 to 12-17; source book unidentified |
| Falstad CircuitJS | https://www.falstad.com/circuit/ | Primary (lab) | labs; E-1.3–E-3.7 | Block 1 W1–W3; Blocks 2, 3 | Build every textbook example first |
| LTspice | https://www.analog.com/ltspice | Primary (lab) | L-1.3, L-2.x, L-3.2, L-3.3, P4 | Block 1 W3; Blocks 2, 3 | `.op`, `.tran`, `.ac`, `.step` for exact numbers |
| "Get up and running with LTspice" | https://www.analog.com/en/analog-dialogue/articles/get-up-and-running-with-ltspice.html | Supplement | before L-1.3 | Block 1 W3 | Read once. Not fetched |
| Tinkercad Circuits | https://www.tinkercad.com/circuits | Supplement (lab) | L-1.1 | Block 1 W1 | Meter technique only; function-generator amplitude is peak-to-peak |
| EveryCircuit | https://everycircuit.com/ | Reference | optional | — | Phone toy; 5-component limit, not for graded labs |
| MIT OCW 6.002 (Spring 2007) | https://ocw.mit.edu/courses/6-002-circuits-and-electronics-spring-2007/ | Reference | E-1.3–E-1.7, E-2.1, E-2.2, E-2.5, E-2.6 | Block 1 W3; Block 2 | Depth after the textbook pass |
| Khan Academy, Circuit analysis (McAllister) | https://www.khanacademy.org/science/electrical-engineering/ee-circuit-analysis-topic | Primary (video) | E-1.2–E-1.7, E-2.5, E-3.3–E-3.5 | Block 1 W1–W3; Blocks 2, 3 | One short video per method. Page did not load for the checker: confirm |
| Spinning Numbers | https://spinningnumbers.org/ | Supplement | as Khan | as Khan | Written articles when a video is slow |
| ALL ABOUT ELECTRONICS (YouTube) | https://www.youtube.com/@ALLABOUTELECTRONICS | Supplement | E-1.x–E-3.x | all blocks | Worked numericals; playlists unverified, search in channel |
| Fiore, *DC Electrical Circuit Analysis* | https://eng.libretexts.org/Bookshelves/Electrical_Engineering/Electronics/DC_Electrical_Circuit_Analysis_-_A_Practical_Approach_%28Fiore%29 | Supplement | Blocks 1–2 units | Block 1; Block 2 | Extra problems after Floyd's odd ones run out |
| Fiore, *AC Electrical Circuit Analysis* | https://eng.libretexts.org/Bookshelves/Electrical_Engineering/Electronics/AC_Electrical_Circuit_Analysis:_A_Practical_Approach_(Fiore) | Supplement | E-3.x | Block 3 | Phasors, ac power, resonance problems |
| Past papers (CT 1, CT 2, Midterm, Finals, PYQ) | `library/01_Past_Papers/EEE_121/` | Primary (exam drill) | all | every week; full PYQ pass in Block 3 | Figures recur (Boylestad) |
| Lab report template | `EEE_122/lab-report-template.md` | Primary (lab) | L-1.1–L-3.3 | every lab | One report per lab |

## MAT 133 Discrete Mathematics

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| Rosen, *Discrete Mathematics and Its Applications* 8e (official text names 7e) | `library/MAT_133_Discrete_Math/Rosen - Discrete Mathematics and Its Applications (8th ed).pdf`, PDF = printed + 23 | Primary | most D-units | Block 1 W1–W3; Blocks 2, 3 | CU finals copy Rosen exercises almost verbatim: do the bold exercises per section (map §2) |
| Rosen even-numbered solutions | `library/MAT_133_Discrete_Math/Rosen - Discrete Mathematics - Even-numbered Solutions.pdf`, PDF = printed + 3 | Supplement | all | every week | Check evens after attempting |
| Lehman, Leighton, Meyer, *Mathematics for Computer Science* (MCS) (official text) | `library/MAT_133_Discrete_Math/Lehman, Leighton, Meyer - Mathematics for Computer Science (MIT, 2018).pdf`, PDF = printed + 8 | Supplement (Block 1); Primary for D-2.4, D-2.5, D-2.8 | all | Block 1 W1–W3 (second read); Blocks 2, 3 | Rigour after Rosen; element-wise set proofs (§4.1) |
| Stein, Drysdale, Bogart (official text) | `library/MAT_133_Discrete_Math/` | Reference | counting, induction, number theory | Blocks 2, 3 | Not page-mapped |
| Lovász, Pelikán, Vesztergombi (official text) | `library/MAT_133_Discrete_Math/` | Reference (Enrichment) | counting, graphs | Blocks 2, 3 | Not page-mapped |
| Kimberly Brehm, "Discrete Math I (Rosen)" (channel shown as SawFin Mathematics, 2026-12-27) | https://www.youtube.com/playlist?list=PLl-gb0E4MII28GykmtuBXNUNoej-vY5Rz | Primary (video) | Blocks 1–3 | every week | Numbered by Rosen section: watch before reading that section |
| Trefor Bazett, Discrete Math full course | https://www.youtube.com/playlist?list=PLHXZ9OQGMqxersk8fUxiUMSIx0DBqsKZS | Supplement | Blocks 1–2 units | Block 1; Block 2 | When a Brehm video does not click; video list not fetched |
| MIT OCW 6.042J Fall 2010 videos | https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-fall-2010/video_galleries/video-lectures/ | Supplement | mapped lectures (map §3) | Blocks 2, 3 | After the Rosen drill, off-day slot |
| MIT OCW 6.1200J Spring 2024 | https://ocw.mit.edu/courses/6-1200j-mathematics-for-computer-science-spring-2024/ | Supplement / Reference | D-2.4, D-2.5 | Block 2 | Warm-up problems and problem sets |
| MIT OCW 6.042J Spring 2015 | https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/ | Reference | MCS-keyed | as needed | Extra problems; not explored |
| Past papers | `library/01_Past_Papers/MAT_133/` | Primary (exam drill) | all | every week | Logic, number theory, graphs every year; ~30 PYQ pages not yet viewed |

## MAT 135 Calculus and Analytic Geometry

| Resource | Where | Tag | Units | When | Strategy |
|---|---|---|---|---|---|
| Thomas, *Calculus, Early Transcendentals* 13e | `library/MAT_135_Calculus/Calculus/Thomas - Calculus, Early Transcendentals (13th ed).pdf`, PDF = printed + 14 | Primary | M-1.1–M-1.8, M-2.x | Block 1 W1–W3; Block 2 | Spine for Blocks 1–2; odd answers PDF 1099–1171 |
| Strang, Herman, *Calculus Vol 1* (OpenStax) | `library/MAT_135_Calculus/Calculus/Strang, Herman - Calculus Volume 1 (OpenStax).pdf`, PDF = printed + 8 | Primary (M-1.0); Supplement | M-1.0, M-1.2, M-1.4–M-1.6, M-2.x | Block 1 W1–W2; Block 2 | Gentle first read; second exercise bank (answers PDF 783 ff) |
| Stewart, Kokoska, *Calculus: Concepts and Contexts* 5e | `library/MAT_135_Calculus/Calculus/Stewart, Kokoska - Calculus, Concepts and Contexts.pdf`, PDF = printed + 28 | Reference | M-1.3, M-1.6, M-1.8, M-2.x | as needed | Second source. The Stewart solutions manual in the library is for a different book |
| Edwards, Penney, Calvis, *Differential Equations* 5e (official text) | `library/MAT_135_Calculus/Differential_Equations/Edwards, Penney, Calvis - ... (5th ed).pdf`, PDF = printed + 13 | Primary | M-3.1–M-3.4 | Block 3 | ODE spine; use the "(5th ed)" file |
| Eisenhart, *Coordinate Geometry* (official text) | `library/MAT_135_Calculus/Analytic_Geometry/Eisenhart - Coordinate Geometry.pdf`, PDF ≈ printed + 18 | Primary | M-3.5–M-3.8 | Block 3 | 2D and 3D analytic geometry |
| Pair of Straight Lines solved problems | `library/MAT_135_Calculus/Analytic_Geometry/Pair of Straight Lines (2D) - Solved Problems.pdf` | Supplement | M-3.5 | Block 3 | Exam-style worked problems |
| McCrea, *Analytical Geometry of Three Dimensions* (official text); Goyal; Chatterjee | `library/MAT_135_Calculus/Analytic_Geometry/` (scanned) | Reference | M-3.5–M-3.8 | Block 3 | Not page-checked |
| Differential Calculus 19e (scanned) | `library/MAT_135_Calculus/Calculus/Differential Calculus (19th ed, scanned)` | Reference | M-1.7 | Block 1 W2 | Full Leibniz chapter; not opened (image format), check by hand |
| Gamma and Beta Functions notes (scanned); Modeling with DEs Ch 8 handout | `library/MAT_135_Calculus/Calculus/Gamma and Beta Functions (scanned notes)`; `library/MAT_135_Calculus/Differential_Equations/Mathematical Modeling with Differential Equations - Chapter 8 (handout).pdf` | Reference | M-2.4; M-3.4 | Block 2; Block 3 | Not opened |
| CLP Calculus texts (UBC) (official text) | https://personal.math.ubc.ca/~CLP/ | Reference / Supplement | CLP-1: M-1.x; CLP-2: M-1.3, M-2.1–M-2.6, M-3.1; CLP-3: M-2.7–M-2.8 | all blocks | Free text + problem books; library holds only CLP-4 (not needed) |
| Crowell, Slesnick, *Calculus with Analytic Geometry* (official text) | https://github.com/dansrogers/calculus | Reference | M-1.2, M-1.3, M-2.2 | as needed | Rigorous second read; dated notation |
| Callahan, *Calculus in Context* (official text) | not mapped | — | — | — | Not mapped by the researcher |
| MIT OCW 18.01SC | https://ocw.mit.edu/courses/18-01sc-single-variable-calculus-fall-2010/ | Primary (video) | M-1.0, M-1.4–M-1.8, M-2.1–M-2.6 | Block 1 W1–W3; Block 2 | One recitation video per unit, problem set as self-test |
| MIT OCW 18.02SC Part 3A | https://ocw.mit.edu/courses/18-02sc-multivariable-calculus-fall-2010/pages/3.-double-integrals-and-line-integrals-in-the-plane/part-a-double-integrals | Supplement | M-2.7 | Block 2 | Sessions 47–50 only |
| MIT OCW 18.03SC Unit I | https://ocw.mit.edu/courses/18-03sc-differential-equations-fall-2011/ | Primary (video) | M-3.1–M-3.3 | Block 3 | Unit I only |
| Herbert Gross, *Calculus Revisited* (MIT RES.18-006), Part I | https://ocw.mit.edu/courses/res-18-006-calculus-revisited-single-variable-calculus-fall-2010/resources/lecture-3-inverse-functions/ | Primary (video) | M-1.0, M-1.2 | Set 1 | Lecture 3 inverses (one-to-one and restricting the domain by 21:00), 4 derivatives and limits, 5 rigorous limits. Opened 2026-12-27 |
| 3Blue1Brown, *Essence of Calculus* | https://www.3blue1brown.com/topics/calculus | Supplement | M-1.0, M-1.4, M-1.8, M-2.2 | Block 1 W1, W3; Block 2 | Ch 1–4 on refresher day 1. Playlist not opened |
| Paul's Online Math Notes | https://tutorial.math.lamar.edu/ | Supplement (drill) | all | all blocks | Best free worked-solution drill bank |
| Trench, *Introduction to Real Analysis* | https://digitalcommons.trinity.edu/mono/7/ | Primary (M-1.1) | M-1.1 | Block 1 W2 | §1.1 and §1.3; no local book covers neighbourhoods/open sets. Content from memory, verify |
| Lebl, *Basic Analysis I* | https://www.jirka.org/ra/ | Supplement | M-1.1, M-1.3 | Block 1 W2–W3 | §0.3 cardinality; §2.3 lim sup/inf |
| OpenStax Calculus Vol 2 and 3 | https://openstax.org/details/books/calculus-volume-2 ; https://openstax.org/details/books/calculus-volume-3 | Supplement | M-1.3, M-1.8, M-2.6–M-2.8, M-3.1 | Block 1 W3; Blocks 2, 3 | If Thomas feels dense. Not checked |
| Bell, *Coordinate Geometry of Three Dimensions* (1910) | https://archive.org/details/elementarytreati033329mbp | Reference | M-3.6–M-3.8 | Block 3 | Exam-style classical treatment; verify scan |
| Professor Leonard (YouTube) | search "Professor Leonard Calculus" | Supplement | any | as needed | Long lectures; only when a topic does not click. Not checked |
| Past papers (2026, 2025, CT, MAT 131 PYQ) | `library/01_Past_Papers/MAT_135/` | Primary (exam drill) | all | every week | 2026 OBE paper counts most |

---

## Cross-course

**Tools**
| Tool | Use |
|---|---|
| LLVM-MinGW `gcc` (clang), `lldb`, `mingw32-make` | All C work (CSE 113/114, projects); `make` is `mingw32-make`; lldb replaces gdb |
| Git Bash | Shell, vim, grep/sed/awk, tar/gzip; no `man`, `zip`, `tree` |
| Falstad, LTspice, Tinkercad | EEE 122 labs (see EEE section) |

**Past papers.** `library/01_Past_Papers/<COURSE>/` and `_Mixed/` supply quizzes, CTs and exams per SYLLABUS §4.5 (about 60% CU-style).

**Known library caveats**
- Nilsson solutions manual is an earlier edition (2015): its problem numbers do not match the 12e text.
- Stewart, Clegg Student Solutions Manual is for Stewart *Calculus* 9e, not the Concepts and Contexts 5e in the library.
- CSE 116 "Quiz 2 (2025)" is a shuffled copy of Quiz 1 (2023 session, held 2024-12-19); only one distinct CSE 116 assessment exists.
- MAT 135 "Semester Final.pdf" is a second copy of the 2026 paper; "Semester Final 2025.pdf" has both pages (Q1–Q8).
- _Mixed: 1st Semester Finals 2025 (13 pages) and the scanned CSE 111 books (lesson handout, M.P. Singh) extract fully with `tools/pdf_images.py` since its 2026-12-04 fix; earlier runs saw only page 1.
- Hahn (printed pp. 1–151) and the Unix Tutorial are excerpts.
- Forouzan is 5e and Rosen 8e; the syllabus names 4e and 7e.
- Lab Final 2022 (CSE 114) includes Java and C++ items.
