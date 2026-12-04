# CSE 111 Introduction to Computer Science: Source Map

Status: researcher draft, 2026-12-04. Block 1 page ranges verified against the PDFs; Blocks 2–3 at chapter/section level.
Budget: ~25 pomodoros (Block 1 = 8, Block 2 = 9, Block 3 = 8). Calendar: Block 1 Sat 2026-12-05 → Fri 2026-12-25;
Block 2 Mon 2026-12-28 → Sun 2027-01-17; Block 3 Wed 2027-01-20 → Tue 2027-02-09; finals from Fri 2027-02-12.

**Serves CLOs** (OBE outline): (1) foundational principles and data representation; (2) computing systems from
machine organisation to cloud/IoT; (3) paradigms and language tools; (4) computational thinking; (5) digital data,
text processing, files, regex; (6) systems and networks for security and privacy.

**Prerequisites.** None beyond school maths for Block 1. Cross-links: MAT 133 (propositional logic, Boolean algebra:
supports I-1.9); EEE 121 (voltage levels, used lightly in I-1.9); CSE 113/114 (C: needed for the project and for
Warford's C problems); CSE 116 (shell, pipes, Git: I-3.5, I-3.6 and Missing Semester material overlap).

## 0. How to read page references

PDF page = page index in the PDF viewer. Printed page = number on the page. Verified offsets (PDF − printed):

| Book (path under `library/CSE_111_Intro_CS/`) | Offset | Check points |
|---|---|---|
| `Forouzan - Foundations of Computer Science.pdf` (**5th ed., 2023**, not the 4e named in the syllabus) | **+20** | printed 20→PDF 40, 541→561, 571→591 |
| `Franchitti - Introduction to Computer Science (OpenStax, 2024).pdf` | **+10** | printed 5→PDF 15, 210→PDF 220 |
| `Justice - How Computers Really Work (2020).pdf` | **+24** | printed 2→PDF 26, 56→PDF 80 |
| `Kernighan - Understanding the Digital World (2017).pdf` | **+18** | printed 28→PDF 46, 32→PDF 50 |
| `Denning, Martell - Great Principles of Computing (2015).pdf` | **+19** | ch.1 printed 1→PDF 20, ch.11 219→238 |
| `Aho, Ullman - Foundations of Computer Science, C Edition.pdf` | **+15** | printed 643→PDF 658, 667→682 |
| `Warford - Computer Systems (4th ed, 2016).pdf` | n/a | printed numbers not in the text layer; **PDF pages only** |
| `Norton - Introduction to Computers (6th ed).pdf` | not checked | PDF pages only |
| `Computer Fundamentals - Lesson Handout from Ch 2 Number Systems (scanned).pdf` (136 pp) | n/a | Scanned; only p.1 extractable. p.1 = "Chapter 2 Number Systems and Codes": Lesson 1 Number Systems, 2 Conversion of Numbers, 3 Binary Arithmetic, 4 Data Representation and Codes. **Inner pages unverified.** |
| `M.P. Singh - Computer Fundamentals (scanned).pdf` (294 pp) | n/a | Scanned; images not extractable with `tools/pdf_images.py` (1 image for 294 pages). **Not mapped.** |

Forouzan's text layer renders minus signs as "2" (e.g. "2145" = −145): read problems on the page image, not in pdftotext.

## 1. Study units (teaching order)

Tiers: **Core** = examined every year or central to the OBE outline; **Standard** = taught, lighter drill;
**Enrichment** = only if time allows. Pom = 25-min pomodoros.

### Block 1 (Days 1–21, 8 pom)
| ID | Unit | CLO | Tier | Pom | Problem-set exercises |
|----|------|-----|------|-----|----------------------|
| I-1.1 | Central ideas: data vs information vs code, abstraction, modularity, algorithms, programming, creativity | 1 | Core | 0.5 | 3 scenario answers in the 2026 style (IoT classroom: data vs info + one abstraction); abstraction/modularity with a real system |
| I-1.2 | Device classes and infrastructure (mobile, IoT, embedded, cloud clusters); generations, 5th gen, ULSI, technological singularity | 2 | Standard (exam: Core for generations) | 0.5 | Generations comparison table (hardware, software, paradigm); classify 6 devices |
| I-1.3 | Computational thinking: decomposition, pattern recognition, abstraction, algorithm design; flowchart/pseudocode | 4 | Core | 0.5 | Apply the 4 pillars to hostel billing (2026 Q6-OR d); flowchart + pseudocode for prime test |
| I-1.4 | Number systems and conversions: any base ↔ decimal, binary ↔ octal/hex, fractions, invalid-numeral check | 1 | **Core** | 1.5 | 20-item conversion drill incl. $971.78125_{10}$, $61.12_8$, $3D5.F_{16}$, $153_7\to$ base 4; spot 5 invalid numerals |
| I-1.5 | Signed/unsigned integers, sign-magnitude, 1's and 2's complement, overflow; binary add/sub/mul; **complement ("additive") subtraction in any base** incl. base 7, meaning of the end carry | 1 | **Core** | 1.5 | $101101_2-011011_2$, $166_7-201_7$, 5-bit $6-9$ and $-9+4$, $-20$ in S-M and 2's; overflow cases |
| I-1.6 | Floating point: normalisation, excess/bias, IEEE 754 single and double | 1 | Standard | 0.5 | Encode $10$, $-6.75$, $0.1$ by hand in single precision; decode 2 hex patterns |
| I-1.7 | Text: ASCII-7/8 and ordering, Unicode code points, **UTF-8 by hand**, EBCDIC, **BCD, zoned and packed decimal**, Gray code | 1, 5 | **Core** | 1 | EBCDIC zoned+packed for $-128$; ASCII sort "A2, 12, a1, 2A, Aa"; bytes for a string; UTF-8 bytes of "A", "é", a Bengali letter, an emoji; Gray ↔ binary |
| I-1.8 | Images and sound (raster vs vector, pixels, colour/grayscale depth, sampling); logic, shift and arithmetic operations on bit patterns (masks) | 1, 5 | Standard | 0.5 | 2-bit grayscale levels; image size in bytes; set/clear/flip masks; logical vs arithmetic shift |
| I-1.9 | Boolean algebra and gates: laws, De Morgan, minterms/maxterms, SOP/POS, 3–4 variable K-map, **NAND-only and NOR-only circuits**, half/full adder | 1 | **Core** | 1.5 | $F=A\bar B+(\bar C+D)$ in NAND-only and NOR-only; $A\bar B+C(A+BD)$ NAND-only; one K-map; half/full adder |

### Block 2 (Days 22–42, 9 pom)
| ID | Unit | CLO | Tier | Pom | Problem-set exercises |
|----|------|-----|------|-----|----------------------|
| I-2.1 | Machine organisation: anatomy/block diagram, CPU (ALU, CU, registers, `ADD A,B` walk-through), instruction cycle, system bus (address/data/control), multicore and why more processors are not always faster, GPU | 2 | **Core** | 2 | Max memory from a 24-bit address bus; register trace for `ADD A,B`; Amdahl-style example |
| I-2.2 | Memory: hierarchy, RAM/ROM types (SRAM/DRAM, PROM/EPROM/EEPROM), cache, interleaving, cost per bit | 2 | **Core** | 1 | Cost-per-bit (2 GB RAM vs 500 GB HDD); hierarchy diagram |
| I-2.3 | Storage and I/O: HDD geometry and capacity, access time vs transfer rate, SSD vs HDD, optical; I/O devices (keyboard path, scanner, OMR, OCR, LED vs LCD, printers); interrupts and DMA | 2 | **Core** | 2 | Capacity of 4 surfaces × 500 tracks × 20 sectors (state sector size); 1632 cyl × 12 heads × 54 sectors; transfer time |
| I-2.4 | OS role: kernel, drivers, program/process/thread, user vs kernel mode, memory management (uni-/multiprogramming) | 2 | **Core** | 1 | Program/process/thread with one example; kernel vs user mode |
| I-2.5 | Virtualisation (hypervisors, VMs) and containers | 2 | Standard | 0.5 | VM isolation scenario (2026 Q6-OR b); VM vs container table |
| I-2.6 | Directory structures, file systems, physical vs logical drives, partition tables (MBR/GPT), boot process and boot managers | 2, 5 | Standard | 1 | Describe booting; draw a disk with MBR vs GPT |
| I-2.7 | Programming systems: high- vs machine-level, compiler, interpreter, JIT, assembler, linker, loader; errors (syntax/run-time/logic), testing vs debugging; editors, IDEs, LSP, debuggers | 3 | **Core** | 1.5 | "Compiles but fails to link" diagnosis; compile/link a 2-file C program with `gcc -c` + link; one `lldb` breakpoint session |

### Block 3 (Days 43–63, 8 pom)
| ID | Unit | CLO | Tier | Pom | Problem-set exercises |
|----|------|-----|------|-----|----------------------|
| I-3.1 | Programming paradigms: procedural, OO, functional, declarative; language generations | 3 | Core | 1 | Same task in 3 paradigms (pseudocode) |
| I-3.2 | ADTs, algorithm correctness and efficiency, Big-O, linear vs binary search; design an algorithm for a scenario | 1, 4 | Core | 1.5 | Course-registration model + algorithm (2026 Q3d); when binary search wins |
| I-3.3 | Networks: layering, OSI vs TCP/IP, protocols, addressing (MAC/IP/port), IPv4 vs IPv6, DNS/domains, hub/switch/bridge/router/gateway, point-to-point vs end-to-end, wireless (Bluetooth, IR, satellite), Internet/intranet/extranet | 2, 6 | **Core** | 2 | Map 6 protocols to layers; choose a device for 2 dissimilar networks |
| I-3.4 | Security and privacy: malware types, public-key crypto (concept and toy RSA), best practices and tools | 6 | Standard | 1 | Toy RSA with $p=3, q=11$; personal security checklist |
| I-3.5 | Text vs binary files, file formats, pipes and power tools (`grep`, `sort`, `uniq`, `wc`, `cut`), archiving and compression (`tar`, `gzip`, lossless vs lossy) | 5 | Standard | 1 | 5 pipelines on a log file; compare `tar`+`gzip` sizes |
| I-3.6 | Regular expressions (character classes, anchors, quantifiers, groups) | 5 | Standard | 0.5 | 10 regexes with `grep -E` |
| I-3.7 | Mock final under 2026 rules (answer all 6, with ORs) and review | all | Core | 1 | Timed mock from §4 recurring items |

Project work (§5) is extra: ~8–10 pom across Blocks 2–3, counted in the project budget, not above.

## 2. Source map per unit

Abbreviations: **Fz** = Forouzan 5e, **Fr** = Franchitti (OpenStax), **W** = Warford 4e, **J** = Justice, **K** = Kernighan,
**DM** = Denning & Martell, **AU** = Aho & Ullman, **N** = Norton 6e, **HO** = scanned lesson handout. "p." = printed, "PDF" = PDF page.

### Block 1 (verified PDF pages)
| Unit | Primary (first learning) | Secondary / depth | Exercises (local) |
|------|--------------------------|-------------------|-------------------|
| I-1.1 | Fr §1.1 "Computer Science", p.10–19, **PDF 20–29** | DM ch.1 "Computing", PDF 20–37 (principles view: abstraction, information, design); DM ch.10 "Design" PDF 214–237 (modularity, enrichment) | Fr ch.1 Review Questions PDF 45, Conceptual Questions PDF 46 |
| I-1.2 | K §3.4 "Other Kinds of Computers", p.47–49, **PDF 65–67**; K §11.5 "Cloud Computing", p.197–202, PDF 215–220 | Fz §1.4 History, p.9–11, PDF 29–31 (generations); K §9.7 "Internet of Things", p.159, PDF 177; Fr §1.3 p.25–32, PDF 35–42 | No local drill found for generations/singularity: the material generator must write one |
| I-1.3 | Fr §2.1 "Computational Thinking", p.40–52, **PDF 50–62** (decomposition PDF 54, abstraction PDF 56) | Fz §8.3 "Algorithm Representation" (flowchart, pseudocode), p.216–220, PDF 236–240 | Fr ch.2 Review Questions PDF 96–97, Conceptual PDF 98 |
| I-1.4 | Fz ch.2 "Number Systems", §2.2, p.18–34, **PDF 38–54** (binary PDF 41, hex PDF 44, octal PDF 45, conversions PDF 46–54); §2.3 non-positional PDF 55 | W §3.1 unsigned binary PDF 144–152 and §3.4 hexadecimal PDF 170–173; J ch.2 "Binary in Action" p.17–30, PDF 41–54; K §2.3 "Bits, Bytes, and Binary" p.30–36, PDF 48–54; HO Lessons 1–2 (pages unverified) | Fz Q2-1–Q2-10, **P2-1–P2-27**, PDF 58–62; W Ex. 1–12 (PDF 198–200), 28–31 (PDF 206–207) |
| I-1.5 | Fz §3.2.1–3.2.2 storing integers, **PDF 66–74** (unsigned 66–67, sign-magnitude 68–70, two's complement 71–74); Fz §4.3.1 arithmetic on integers, **PDF 106–111** (§4.3.2 reals from PDF 112) | W §3.2–3.3 PDF 153–169; Fr §5.3 integers/two's complement p.208–211, PDF 218–221; Fz App. I sign-magnitude add/sub p.625, PDF 645; HO Lesson 3 Binary Arithmetic (pages unverified) | Fz **P3-9–P3-16** (PDF 93), P3-21–P3-27 (PDF 94), **P3-28–P3-34 nine's/ten's/fifteen's/sixteen's complement** (PDF 95–96, the base-$r$ analogue needed for base-7 questions), P4-17–P4-21 (PDF 119–120); W Ex. 13–27 (PDF 200–206); Fr ch.5 Review Q 11–12 (PDF 247), Practice 6–12 (PDF 250) |
| I-1.6 | Fz §3.2.3 storing reals, **PDF 75–83** (normalisation PDF 78, excess and IEEE PDF 79–83) | W §3.5 PDF 181–194 (IEEE 754 at PDF 193); Fr §5.3 p.212–213, PDF 222–223 | Fz **P3-17** normalise, **P3-18** to 32-bit IEEE, **P3-19** to 64-bit, **P3-20** 32-bit IEEE (PDF 93); W Ex. 44–51, **52–55 IEEE** (PDF 208–210); Fr ch.5 Problem Set B 3 (PDF 252) |
| I-1.7 | Fz §3.3 storing text, **PDF 84–85**; Fz App. A "Unicode" (planes, ASCII table), p.541–546, **PDF 561–566** | W §3.4 ASCII PDF 174–177, Unicode and **UTF-8 PDF 178–180** (Fig. 3.27, Example 3.35); N EBCDIC overview PDF 148, review items PDF 165–166; HO Lesson 4 "Data Representation and Codes" (pages unverified) | W Ex. 36–39 ASCII, **40–41 UTF-8** (PDF 207–208); N PDF 166 Q2 (ASCII vs EBCDIC table). **Gap**: no text-layer book covers EBCDIC zoned/packed decimal or Gray code; use HO Lesson 4 (check visually) and the IBM pages in §3 |
| I-1.8 | Fz §3.4–3.5 audio and images, **PDF 85–89** (raster PDF 87, vector PDF 88); Fz ch.4 §4.1–4.2 logic and shift ops, **PDF 98–105** | K §2.1–2.2 analog/digital and A-D conversion, p.23–29, PDF 41–47; W §3.3 operations in binary PDF 165–169 | Fz Q3-1–Q3-10 (PDF 92); **P4-1–P4-16** masks (PDF 118–119); W Ex. 20–27 (PDF 204–206) |
| I-1.9 | Fz App. E "Boolean Algebra and Logic Circuits", p.571–588, **PDF 591–608** (gates incl. NAND/NOR PDF 592–595, laws PDF 596, Boolean functions/minterms/maxterms PDF 597–598, simplification and K-maps PDF 599–601, combinational circuits and half adder PDF 602–604) | AU §12.5–12.6 Boolean functions → expressions, minterms, K-maps, PDF 670–683; J ch.4 "Digital Circuits" p.53–72, PDF 77–96 and ch.5 "Math with Digital Circuits" (adders) p.73–90, PDF 97–114; W ch.10 "Boolean Algebra and Logic Gates" from PDF 604 | Fz App. E has worked examples, no exercise set; AU end-of-section exercises in §12.5–12.6; past papers (§4) are the best NAND/NOR drill |

### Block 2 (section level; pages computed from verified offsets, "verify before Block 2" where noted)
| Unit | Primary | Secondary / depth | Exercises |
|------|---------|-------------------|-----------|
| I-2.1 | Fz ch.5 "Computer Organization": CPU §5.2 p.102 (PDF 122), interconnection §5.5 p.114 (PDF 134), program execution §5.6 p.119 (PDF 139), simple computer p.127 (PDF 147) | Fr §5.1–5.2 p.196–207 (PDF 206–217), §5.6 processors p.230 (PDF 240); J ch.7 "Computer Hardware" p.117 (PDF 141), ch.8 machine code p.137 (PDF 161); K ch.3 p.37–52 (PDF 55–70); DM ch.8 "Parallelism" PDF 168–189; W ch.4 from PDF 214 (depth) | Fz ch.5 Practice Set p.140 (PDF 160) |
| I-2.2 | Fz §5.3 "Main Memory" p.104–106 (PDF 124–126) | Fr §5.5 "Memory Hierarchy" p.221 (PDF 231); K §3.3 caching p.46 (PDF 64); DM ch.7 "Memory" PDF 142–167 | Fz ch.5 Practice Set |
| I-2.3 | Fz §5.4 "Input/Output Subsystem" p.107–113 (PDF 127–133) | N (storage and I/O chapters; pages: verify before Block 2); M.P. Singh (scanned, not readable with current tools) | Past papers 2019/2022/2026 numeric items (§4) |
| I-2.4 | Fz ch.7 "Operating Systems" p.185–210 (PDF 205–230) | Fr ch.6 §6.1–6.4 p.244–278 (PDF 254–288); J ch.10 p.193 (PDF 217); K §6.1–6.2 p.88–93 (PDF 106–111) | Fz ch.7 Practice Set p.207 (PDF 227); Fr ch.6 review (pages: verify) |
| I-2.5 | Fr §12.1–12.2 cloud-native and deployment technologies (containers) p.666–710 (PDF 676–720; read selectively) | J ch.13 "Modern Computing" p.291 (PDF 315); DM ch.10 Fig. 10.4, OS levels incl. virtual machines (PDF 231) | none local; use §3 |
| I-2.6 | Fr §6.5 "File Systems" p.279 (PDF 289) | K §6.4 p.95 (PDF 113); Fz §14.5 Directories p.364 (PDF 384) | Past-paper booting item (2024 Q1c) |
| I-2.7 | Fz §10.2 "Translation" p.250 (PDF 270) | Fr §4.2 "Building C Programs" p.158 (PDF 168), §7.4 implementation p.346 (PDF 356); W ch.5 Assemblers PDF 262, ch.8 Loaders PDF 497 (depth); K §5.1–5.3 p.68–78 (PDF 86–96); CSE 114 lab practice | Fz ch.10 Practice Set p.273 (PDF 293) |

### Block 3 (section level)
| Unit | Primary | Secondary / depth | Exercises |
|------|---------|-------------------|-----------|
| I-3.1 | Fz §10.3 "Programming Paradigms" p.252–260 (PDF 272–280) | Fr §7.1, §7.3 p.304, 337 (PDF 314, 347); DM ch.5 PDF 102–117 | Fz ch.10 Practice Set |
| I-3.2 | Fz ch.8 "Algorithms" p.211–238 (PDF 231–258), ch.9 "Efficiency" p.239–246 (PDF 259–266), ch.13 ADTs p.321 (PDF 341) | Fr ch.3 p.91–144 (PDF 101–154); K ch.4 p.55–66 (PDF 73–84); AU (depth) | Fz ch.8–9 Practice Sets; Fr ch.3 review PDF 147–153 |
| I-3.3 | Fz ch.6 "Computer Networks" p.143–184 (PDF 163–204) | K ch.8–9 p.126–159 (PDF 144–177); J ch.11 p.233 (PDF 257); DM ch.11 PDF 238–259 | Fz ch.6 Practice Set p.182 (PDF 202) |
| I-3.4 | Fz ch.17 "Security" p.417–444 (PDF 437–464) | K §10.6–10.8 p.171–181 (PDF 189–199), §12.1 cryptography p.204 (PDF 222); Fr §14.2 p.839 (PDF 849, selective) | Fz ch.17 Practice Set p.441 (PDF 461) |
| I-3.5 | Fz §14.6 "Text versus Binary" p.366 (PDF 386); ch.16 "Data Compression" p.395–416 (PDF 415–436) | K §8.7 compression p.135 (PDF 153); MIT Missing Semester "Data Wrangling" (§3) | Fz ch.16 Practice Set p.414 (PDF 434) |
| I-3.6 | MIT Missing Semester "Data Wrangling" (regex part) | W ch.7 "Language Translation Principles" from PDF 419 (grammars, finite-state machines: depth) | Own drills |
| I-3.7 | Past papers (§4) | | |

## 3. External resources (free, English)

Check column: **checked** = page/listing fetched this run; **ID via mirror** = title confirmed, YouTube ID taken from a
mirror/aggregator listing; **not checked** = well-known, not fetched this run (open once before assigning).

| Resource | URL | Units | Tag | Strategy | Check |
|----------|-----|-------|-----|----------|-------|
| Harvard CS50x 2026, Week 0 (Scratch: binary, ASCII/Unicode, RGB, algorithms, abstraction) | https://cs50.harvard.edu/x/weeks/0/ | I-1.1, I-1.3, I-1.4, I-1.7 | **Primary** (Block 1 day 1) | Watch the lecture in 2–3 sittings as the course hook; take notes only on representation and abstraction | checked (course page) |
| Crash Course Computer Science (PBS), playlist | https://www.youtube.com/playlist?list=PL8dPuuaLjXtNlUrzyH5r6jN9ulIgZBpdo | many | **Supplement** | One 10–12 min episode before each unit's reading: #2 Electronic Computing, #3 Boolean Logic & Logic Gates, #4 Binary (I-1.2, I-1.9, I-1.4); #5 ALU, #6 Registers and RAM, #7 CPU, #8 Instructions & Programs, #9 Advanced CPU Designs (I-2.1–2.2); #11 Programming Languages (I-2.7); #13 Intro to Algorithms, #14 Data Structures (I-3.2); #18 Operating Systems, #19 Memory & Storage, #20 Files & File Systems (I-2.3–2.6); #21 Compression (I-3.5); #22 Keyboards & CLI, #23 Screens & 2D Graphics (I-2.3, I-1.8); #28 Computer Networks, #29 The Internet, #30 The WWW (I-3.3); #31 Cybersecurity, #32 Hackers & Cyber Attacks, #33 Cryptography (I-3.4); #40 The Singularity... (I-1.2) | checked (playlist URL from a forum post; episode titles from TheTVDB) |
| Computerphile, "Characters, Symbols and the Unicode Miracle" (Tom Scott) | https://www.youtube.com/watch?v=MijmeoH9LT4 | I-1.7 | **Primary** for UTF-8 | Watch, then encode 4 characters by hand with W Fig. 3.27 | ID via mirror |
| Computerphile, "Floating Point Numbers" (Tom Scott) | YouTube search: `Computerphile Floating Point Numbers` | I-1.6 | Supplement | Watch before Fz §3.2.3 for intuition (why $0.1+0.2\ne0.3$) | title checked, ID not confirmed |
| Computerphile, "Public Key Cryptography" (Robert Miles) | https://www.youtube.com/watch?v=GSIDS_lvRv4 | I-3.4 | **Primary** for the concept | Watch, then do toy RSA by hand; follow-ups "Prime Numbers & RSA Encryption Algorithm", "Secret Key Exchange (Diffie-Hellman)" | ID via mirror |
| MIT The Missing Semester, 2020 "Data Wrangling" | https://missing.csail.mit.edu/2020/data-wrangling/ | I-3.5, I-3.6 | **Primary** | Do the lecture's exercises in Git Bash; shares tools with CSE 116 | checked (search result URL) |
| MIT The Missing Semester, 2026 edition (shell, command-line environment, development environment, debugging, version control) | https://missing.csail.mit.edu/ | I-2.7, I-3.5 | Supplement | "Development Environment and Tools" and "Debugging and Profiling" for IDE/LSP/debugger; coordinate with CSE 116 | checked |
| Beej's Guide to Learning Computer Science | https://beej.us/guide/bglcs/ (HTML: `html/split/`) | I-1.3, I-3.2 | Reference (syllabus text) | Use for problem-solving habits and reading algorithms; chapter titles not visible on the landing page, so map chapters when Block 1 starts | checked (landing page) |
| IBM docs: zoned-decimal and packed-decimal formats | https://www.ibm.com/support/knowledgecenter/ssw_ibm_i_72/rzasd/zodecfo.htm and https://www.ibm.com/support/knowledgecenter/en/ssw_ibm_i_73/rzasd/padecfo.htm | I-1.7 | Reference | Authoritative sign-nibble rules (C/F = +, D = −). Exam convention for −128 (zoned F1 F2 D8, 3 bytes; packed 12 8D, 2 bytes) must be confirmed against HO Lesson 4 | search result (URLs listed by search; not fetched) |
| nand2tetris (Nisan & Schocken), Project 1 Boolean logic | https://www.nand2tetris.org | I-1.9 | **Enrichment** | Build NOT/AND/OR/XOR from NAND in the online simulator: perfect NAND-only practice | not checked |
| Ben Eater, 8-bit breadboard computer series | https://eater.net/8bit | I-2.1 | Enrichment | Watch the bus, ALU and RAM videos only | not checked |
| OpenStax web version of Franchitti | https://openstax.org/details/books/introduction-computer-science | all | Reference | Same as local PDF (CC BY 4.0); the web view is easier on a phone | URL from the PDF's own licence page |

Web budget used: 11 searches/fetches.

## 4. Past-paper analysis

Sampled (11 scanned page images viewed): `library/01_Past_Papers/CSE_111/CSE 111 - Semester Final.pdf`
(**2026 final**, 4 pp, all viewed), `library/01_Past_Papers/CSE_111/CSE 111 - Previous Year Questions.pdf`
(22 pp; viewed image 0–1 = 2024 final, 12–13 = 2019 final, 18 = 2022 final p.1, 20 = 2023 final p.1),
_Mixed: 1st Semester Finals 2025 (p.1 only: the PDF has one extractable image; the CSE 111 page 2 could not be
extracted with `tools/pdf_images.py`, so 2025 Q4–Q8 are unseen). CT collection not sampled (budget).

### Paper formats
| Year | Marks / time | Format |
|------|--------------|--------|
| 2019 (old title "Intro to Computer Systems and Computing Agents") | 54 / 4 h | Any 3 of 4 per section (A, B) |
| 2022, 2023, 2024, 2025 | 54 / 4 h | Any 3 of 4 per section |
| **2026 (OBE syllabus)** | **60 / 3 h** | **Answer all 6; Q2, Q4, Q6 have an OR alternative.** Scenario-based, 1–4 marks per part |

### Questions by topic (year: marks)
| Topic | Evidence | Unit |
|-------|----------|------|
| Number-base conversion incl. fractions and odd bases (7, 6, 4, 15) | 2019: 3; 2022: unseen p.2; 2023: 2; 2024: 2; 2025: 4; 2026: 4 | I-1.4 |
| "Why are these representations wrong?" ($102_2$, $703_6$, $2AF1_{15}$) | 2019: 2; 2025: 2 | I-1.4 |
| Subtraction by complement ("additive"/"complementary" method), base 2 **and base 7**; meaning of end carry | 2019: 2+2; 2024: 2; 2025: 3; 2026: 3 (same $166_7-201_7$ as 2025) | I-1.5 |
| Sign-magnitude / 1's / 2's complement representation and their problems | 2019: 2+2; 2024: 1.5 | I-1.5 |
| IEEE single precision | 2019: 2 ("represent 10 in single precision") only | I-1.6 |
| ASCII / Unicode / EBCDIC / Gray code / bytes for a string / ASCII sort order | 2019: 1+2; 2023: 3+2; 2024: 2; 2025: 3+2 (EBCDIC zoned and packed of $-128$); 2026: 4+3 (ASCII-7 vs Unicode for Bengali; sort "A2, 12, a1, 2A, Aa") | I-1.7 |
| Grayscale / pixels / resolution, refresh calc | 2023: 2; 2024: 1+3 | I-1.8, I-2.3 |
| Boolean: De Morgan, minterms/maxterms, K-map, simplification | 2022: 2+2; 2023: 2; 2024: 1.5; 2025: 1 | I-1.9 |
| Circuit with **only NAND / only NOR** | 2019: 3 (gates/truth tables); 2023: 2; 2024: 2; 2025: 3; 2026: 3 | I-1.9 |
| Half/full adder; complete set of gates | 2024: 2+2 | I-1.9 |
| Data vs information (vs code), abstraction example | 2022: 2; 2025: 2; 2026: 2 | I-1.1 |
| Generations, 5th gen, technological singularity, ULSI, AI, cloud | 2019: 3; 2024: 3.5; 2025: 2; 2026: 3+3 | I-1.2 |
| Computer superior to human; classify by capacity / mode of use | 2019: 2+3; 2022: 2+2; 2024: 1+2.5 | I-1.2 |
| Computational thinking (4 pillars), flowchart/pseudocode, design an algorithm | 2022: 1; 2026: 3+2+2 | I-1.3, I-3.2 |
| Anatomy / block diagram of a computer | 2019: 3; 2022: 2; 2024: 2+2.5; 2025: 3; 2026: 2 | I-2.1 |
| CPU registers (ADD A,B), instruction types, ARM trace, buses (16/24-bit), max memory from address bus | 2019: 3+3+2+1; 2022: 2; 2023: 2+3; 2026: 3 | I-2.1 |
| Memory types (SRAM/DRAM, PROM/EPROM/EEPROM), hierarchy, cost/bit, interleaving | 2019: 2+2+2; 2022: 2+2; 2023: 2+2; 2024: 1.5; 2026: 2 | I-2.2 |
| Disk capacity (surfaces × tracks × sectors), access time vs transfer rate, HDD vs SSD, optical | 2019: 3; 2022: 2+1; 2023: 1; 2024: 1.5+2; 2026: 4+3+3 | I-2.3 |
| I/O devices (keyboard path, OCR/OMR, scanners, monitors LED/LCD, printers, barcode), DMA | 2019: 2+3+2+2; 2022: 2+2+2+1; 2023: 2+2; 2024: 3; 2026: 4+3+3+3 | I-2.3 |
| OS: functions, processes/threads, kernel/user mode, memory management, booting | 2019: 1; 2023: 2+2; 2024: 2.5+2.5+2+2+2.5; 2025: 2; 2026: 3 | I-2.4, I-2.6 |
| Virtual machines | 2026: 3 | I-2.5 |
| Compiler/interpreter/assembler/linker/loader, JIT, errors, testing vs debugging, software classes | 2019: 2+2+2; 2024: 1.5+2+4.5; 2026: 4+2+1 | I-2.7 |
| Multiple processors / multithreading / cores | 2019: 3; 2023: 2; 2026: 2 | I-2.1, I-2.4 |
| Algorithm efficiency, binary vs linear search | 2022: 2; 2023: 1 | I-3.2 |
| Networks: OSI vs TCP/IP, devices (hub/bridge/router/gateway), IPv4/v6, domain names, Internet/intranet/extranet, Bluetooth/IR/satellite, 3G/4G | 2024: 2+3+2+2; 2026: 3+3+2+2 | I-3.3 |
| Virus / antivirus | 2019: 2 | I-3.4 |

### Patterns
- **Every paper** has: base conversions (2–4), a NAND/NOR-only circuit (2–3), computer anatomy (2–3), generations (2–3.5),
  storage/I-O devices (6–13). Complement subtraction appears in 4 of 5 recent papers. These are the exam-heavy units:
  **I-1.4, I-1.5, I-1.7, I-1.9, I-2.1, I-2.3** (then I-2.7, I-3.3).
- Questions recycle verbatim: $971.78125_{10}$ and $61.12_8$ (2019 → 2025), $F=(A\bar B)+(\bar C+D)$ NAND/NOR (2025 → 2026),
  $166_7-201_7$ (2025 → 2026), "anatomy of a computer system showing interrelationships among block units" (2025 → 2026).
- **Old-syllabus topics still examined in 2025–2026**: EBCDIC zoned/packed (2025), minterms/maxterms and NAND/NOR (2025, 2026),
  disk-geometry capacity (2026), I/O device catalogue (OCR/OMR, LED vs LCD, 2026), generations (2026), DMA, interleaving.
  Keep these as Core even though the OBE outline emphasises newer topics.
- **New-syllabus topics now examined (2026)**: abstraction/modularity, computational-thinking pillars, VMs, program/process/thread,
  JIT, linker errors, protocol layering. **Not seen in any sampled paper**: UTF-8 byte encoding, IEEE 754 beyond one 2-mark item,
  containers, partition tables, LSP, public-key crypto, regex, pipes. Treat these as Standard (taught, lighter drill).
- Style: short definitions (1–2 marks), "differentiate X and Y", numeric drills (conversions, complements, capacity),
  draw-a-circuit, and (2026) scenario questions that ask you to *justify a choice*. Difficulty: easy to moderate; marks are won by
  showing steps.

## 5. Project options (build in Blocks 2–3, ~8–10 pom, C, doubles as CSE 113/114 practice)

| Option | Scope | Graded deliverables | Units |
|--------|-------|---------------------|-------|
| **A. `bitsx`: bits explorer** (recommended) | CLI in C. Input an integer, a real or a string. Prints: binary/octal/hex; 8/16/32-bit unsigned, sign-magnitude, 1's and 2's complement (with overflow flag); IEEE 754 single fields (sign, biased exponent, fraction) via `memcpy` into `uint32_t`; UTF-8 bytes and code points of a string; optional base-$r$ complement subtraction showing the end carry | (1) `bitsx.c` + Makefile, compiles with `-Wall -Wextra` clean; (2) test table of 20 cases checked against the book answers (Fz P3-9–P3-20, W Ex. 40, 52); (3) README with usage and 3 screenshots of output; (4) 1-page reflection: one bug found with `lldb` | I-1.4–I-1.7, I-2.7 |
| B. `mgrep`: mini text tool | Line filter in C: literal match, `^`/`$` anchors, `.` and `*` (Kernighan–Pike style matcher), flags `-i -c -n -v`; reads stdin so it works in pipes | (1) source + Makefile; (2) 15 test cases compared with `grep` output via a shell script and `diff`; (3) README explaining the matcher; (4) pipeline demo with `sort`/`uniq`/`wc` | I-3.5, I-3.6, I-2.7 |
| C. `toycrypt`: Caesar + toy RSA | Caesar encrypt/decrypt + brute-force breaker; toy RSA with small primes (key generation with gcd and modular inverse, modular exponentiation with `unsigned long long`) | (1) source + Makefile; (2) worked hand example matching program output; (3) README on why toy RSA is insecure; (4) security/privacy checklist page | I-3.4, I-1.4 |

Warford ch.3 Problems 56–73 (PDF 210–213) are C exercises on binary/hex arithmetic, shifts and base conversion:
good warm-ups for Option A.

## 6. Recommended learning order and gaps

**Order**: follow the unit IDs. Each unit: (1) 10-min video (CS50/Crash Course/Computerphile), (2) Primary reading,
(3) local exercises, (4) 2–3 past-paper items from §4. The exam-heavy units I-1.4, I-1.5, I-1.7, I-1.9 get past-paper
drills again in I-3.7.

**Best for**: first learning = Fz (Block 1, 2, 3), Fr (CT, OS), Crash Course; depth = W, AU, DM, J;
exam practice = past papers (§4), Fz practice sets, W exercises.

**Gaps / not verified**
- Base-$r$ complement subtraction (e.g. $166_7-201_7$, "additive method") is only covered indirectly (Fz P3-28–P3-34
  nine's/ten's complement). Needs a note from the material generator, cross-checked against HO Lesson 3.
- EBCDIC zoned/packed decimal and Gray code: no text-layer book covers them. HO (scanned) probably does (Lesson 4
  title) but its inner pages could not be extracted; M.P. Singh is also unreadable with `tools/pdf_images.py`.
  A better image extractor, or the student photographing the relevant pages, would close this.
- Storage/I-O device catalogue (OCR/OMR, LED vs LCD, printers, disk geometry) is heavily examined but only thinly
  covered in Fz §5.4; Norton chapters not yet page-mapped (verify before Block 2).
- 2025 final page 2 and the CT collection were not sampled.
- Forouzan in the library is the 5th edition (2023); the syllabus names the 4th. Section numbers may differ from
  any class handouts that cite 4e.
