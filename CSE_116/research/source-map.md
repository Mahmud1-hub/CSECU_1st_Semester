# CSE 116 System and Software Tools Lab: Source Map

Prepared by the researcher sub-agent, 2026-12-04. Covers Blocks 1–3 (Sat 2026-12-05 → Tue 2027-02-09).
Depth: Block 1 units have verified PDF page ranges and exercise numbers. Blocks 2–3 are at
chapter/section level; where no page range is given, verify before that block.

## 0. Syllabus outcomes and budget
- **CLO1**: comprehend technical texts and operate in a terminal
- **CLO2**: use version control collaboratively
- **CLO3**: use advanced editors and debuggers to boost productivity and troubleshoot

Learning budget is about 25 pomodoros (8 / 9 / 8). Tiers: **Core** = must do; **Standard** = do if on
schedule; **Enrichment** = optional. Core units alone add up to about 18 pomodoros. The project
(Section 6) is a separate 8–10 pomodoros spread over Blocks 2–3.

### Library files used (paths under `library/`)
| Short name | Path | PDF pages | Offset (printed → PDF) | Notes |
|---|---|---|---|---|
| **K&P** | `CSE_116_Unix_Tools/Kernighan, Pike - The UNIX Programming Environment (1984).pdf` | 369 | PDF = printed + 12 | Scanned with an OCR text layer. Ch 1 uses `ed` and some 1984-era commands (mail, write, news) |
| **Hahn** | `CSE_116_Unix_Tools/Hahn - Harley Hahn's Guide to Unix and Linux (2008).pdf` | 186 | PDF = printed + 35 | **Excerpt only**: printed pp. 1–151 (Ch 1–7, Ch 7 cut off at p. 151). Ch 9 (man pages), Ch 15–22 (redirection, filters, regex) and Ch 24 (vi) are **not** in the local file |
| **Barrett** | `CSE_116_Unix_Tools/Barrett - Efficient Linux at the Command Line (2022).pdf` | 248 | PDF = printed + 16 | Modern bash, clear. No numbered exercises |
| **UnixTut** | `CSE_116_Unix_Tools/Unix Tutorial.pdf` | 65 | Footer page + 1 (its TOC numbers do **not** match its footers) | **Preview only**: ends in Ch 9 (Network Utilities). The vi chapter and all shell-programming chapters are missing |
| **Hoover** | `CSE_113_114_C_Programming/Hoover - System Programming with C and Unix (2010).pdf` | 392 | PDF = printed + 13 | §1.2 (shell/editor/debugger), §1.3 debugging with gdb, §6.1 make |
| **Janssens** | `CSE_116_Unix_Tools/Janssens - Data Science at the Command Line (2nd ed).epub` | epub | n/a (cite by chapter) | Ch 5 Scrubbing Data, Ch 6 Project Management with Make |
| **VimCS** | `CSE_116_Unix_Tools/Vim Commands Cheat Sheet (phoenixNAP).pdf` | 1 | n/a | One-page reference |
| **NvimRef** | `CSE_116_Unix_Tools/Neovim Reference (marconlsantos).pdf` | 3 | n/a | Cheatography sheet; applies to Vim too |
| **VimNotes** | `CSE_116_Unix_Tools/Vim Notes.pdf` | 5 (scanned, handwritten) | n/a | Mixed English and Bengali; 53 numbered items. **Has errors**: item 1 swaps `j`/`k` (in fact `j` = down, `k` = up); item 31 says `D` deletes the line (it deletes to the end of the line); item 37 writes `c` where it means `C`. Use only as a checklist |
| (excluded) | `CSE_116_Unix_Tools/Git and GitHub at a Glance.pdf` | 154 | n/a | Bengali text with no extractable text layer. Excluded because the student wants English-only material. Pro Git replaces it |

## 1. Study units (teaching order)

### Block 1 (Days 1–21, Sat 2026-12-05 → Fri 2026-12-25), 8 pomodoros
| ID | Title | CLO | Tier | Pom | Hands-on lab task (Git Bash) |
|---|---|---|---|---|---|
| T-1.1 | OS families, Unix history, Unix philosophy | 1 | Core | 1 | Write a one-page timeline: Multics → Unix (PDP-7, 1969) → C rewrite → BSD/System V → GNU/FSF → Linux (1991) → today (macOS, Android, WSL). Then run `uname -a` and `cat /etc/os-release 2>/dev/null; echo $OSTYPE` and explain why Git Bash reports MSYS/Cygwin rather than Linux |
| T-1.2 | Power-user computing: terminals, shells, CLI vs GUI, control keys | 1 | Standard | 0.5 | Try `Ctrl-C` on `sleep 100`, `Ctrl-D` on `cat`, `Ctrl-L`, `Ctrl-R` (history search), Tab completion, `history`, `!!`. Note which shell you are in: `echo $SHELL; echo $BASH_VERSION` |
| T-1.3 | Reading technical texts and manual pages | 1 | Core | 1 | `man` is **not installed in Git Bash**. Use `ls --help \| less`, `help cd` (bash built-ins), `git help log` (opens the HTML page), and man7.org online. Task: for `ls`, `sort`, `wc`, write down NAME, SYNOPSIS (explain `[ ]` and `...`) and 3 options each. Then do the K&P reading-comprehension check (Section 4 style) |
| T-1.4 | Finding information online and judging reliability | 1 | Standard | 0.5 | Use a 4-level rubric: (1) official docs/man pages, (2) well-known books, (3) curated Q&A (high votes, recent, matching version), (4) blogs/AI. Exercise: the 2024 quiz essay says Rob Pike co-created `sed` and `awk`. Check it against K&P p. 131 (PDF 143): sed was by Lee McMahon; awk by Aho, Weinberger and Kernighan. Write down which source wins and why |
| T-1.5 | Filesystem navigation: `pwd ls cd mkdir cp mv rm rmdir`, absolute/relative paths, `.` `..` `~` | 1 | Core | 1.5 | In `~/cse116-play`: build `a/b/c` with `mkdir -p`, move around with relative and absolute paths, `cd -`, `ls -la`, `cp -r`, `mv` (rename and move), `rm -ri`. Then find where `C:\` is mounted (`ls /c`) and `cd "$USERPROFILE"` vs `cd ~` |
| T-1.6 | Viewing and counting: `cat less head tail wc echo`, wildcards | 1 | Core | 1 | On any course `.md` file: `wc -l *.md`, `head -n 5`, `tail -n 3`, `less` (keys `/`, `n`, `q`, `G`), `echo *.md`, `ls *.[ch]` |
| T-1.7 | Redirection and pipes: `>`, `>>`, `<`, `2>`, `\|`, `sort`, `uniq` (preview) | 1 | Core | 1 | `ls -l > list.txt; wc -l < list.txt; ls nosuchfile 2> err.txt; history \| tail -20; cat *.md \| wc -w`. Do K&P Ex 1-4 to 1-7 (Section 2). Count your most-used commands: `history \| awk '{print $2}' \| sort \| uniq -c \| sort -rn \| head` |
| T-1.8 | Basic Git daily workflow: `config init status add commit log diff push`, `.gitignore` intro | 2 | Core | 1.5 | In a throwaway folder: `git init`, create a file, `git status`, `git add`, `git commit -m`, edit, `git diff`, `git diff --staged`, `git log --oneline`, `git restore`. Then use the same steps on the real programme repo every day (`git pull` / `git push`). Never commit `library/` |

### Block 2 (Days 22–42, Mon 2026-12-28 → Sun 2027-01-17), 9 pomodoros
| ID | Title | CLO | Tier | Pom | Hands-on lab task (Git Bash) |
|---|---|---|---|---|---|
| T-2.1 | Programming environments: compiler toolchain, IDE vs editor + terminal, PATH | 3 | Core | 1 | `which gcc lldb mingw32-make vim; echo $PATH \| tr ':' '\n'`; compile in stages: `gcc -E`, `-S`, `-c`, link; `gcc -Wall -Wextra -g -o hello hello.c` |
| T-2.2 | Vim I: modes, motion, edit, save (vimtutor ch. 1) | 3 | Core | 1.5 | `vimtutor` (lessons 1–7). Then edit one C file per day in Vim only. Drill the quiz set: `w e b`, `/pat n N`, `i a A o O`, `x dd dw cc S D C`, `yy p`, `u Ctrl-R`, `:w :wq :x :q!` |
| T-2.3 | Vim II: text objects, visual mode, search and replace, `.vimrc` | 3 | Standard | 1 | `vimtutor -c 2` (chapter 2 is available in the installed vimtutor); `ci(`, `di{`, `yi"`, `V`/`Ctrl-V`, `:%s/old/new/gc`, macros `qa…q @a`; write a 10-line `~/.vimrc` (`set number relativenumber`, `syntax on`, `set expandtab shiftwidth=4`) |
| T-2.4 | GNU core utilities tour, `find`, `xargs` | 1 | Core | 1 | `find . -name '*.md' -mtime -7`, `find . -type f \| wc -l`, `find . -name '*.c' -print0 \| xargs -0 wc -l`, `sort -k2,2n`, `cut -d, -f2`, `tr 'a-z' 'A-Z'`, `diff -u old new` |
| T-2.5 | Regular expressions and `grep` | 1 | Core | 1.5 | `grep -n`, `-i`, `-v`, `-c`, `-r`, `-E 'a\|b'`, anchors `^ $`, classes `[0-9]+`; find all `TODO` lines in the repo; K&P Ex 3-3 (predict grep output) |
| T-2.6 | `sed` and `awk` | 1 | Core | 1.5 | `sed -n '5,10p'`, `sed 's/x/y/g'`, `sed -i.bak`; `awk -F, '{s+=$3} END{print s/NR}'`; total pomodoros from a log file; K&P Ex 4-7 |
| T-2.7 | Pipelines that solve a problem (word frequency, data cleaning) | 1 | Standard | 1 | Classic word count: `tr -cs 'A-Za-z' '\n' < file \| tr A-Z a-z \| sort \| uniq -c \| sort -rn \| head`; Janssens Ch 5 examples on a CSV |
| T-2.8 | Compression and archiving: `tar gzip bzip2 xz unzip` (`zip` missing) | 1 | Core | 0.5 | `tar -czvf notes.tgz notes/; tar -tzf notes.tgz; tar -xzf … -C /tmp/x`; `gzip -k`, `gunzip`; make a .zip with Windows tar: `/c/Windows/System32/tar.exe -a -cf out.zip files…`; read one with `unzip -l` (both tested 2026-12-04) |

### Block 3 (Days 43–63, Wed 2027-01-20 → Tue 2027-02-09), 8 pomodoros
| ID | Title | CLO | Tier | Pom | Hands-on lab task (Git Bash) |
|---|---|---|---|---|---|
| T-3.1 | Debugging with LLDB (instead of gdb) | 3 | Core | 2 | `gcc -g -O0 -Wall -o prog prog.c` then `lldb ./prog.exe`: `b main`, `b prog.c:12`, `run`, `n`, `s`, `finish`, `p x`, `fr v`, `bt`, `wa s v x`, `c`. Debug a planted off-by-one loop and a NULL dereference. Tested 2026-12-04: lldb + LLVM-MinGW gcc stops at breakpoints and shows source and `bt`. Put one statement per line, or stepping becomes coarse |
| T-3.2 | Build systems: GNU make (`mingw32-make`) | 3 | Core | 1.5 | Write a Makefile for a 3-file C program (`main.c util.c util.h`): targets `all`, `clean`, `run`, `debug`; variables `CC CFLAGS`; automatic variables `$@ $< $^`; pattern rule `%.o: %.c`. Show that a second make with no changes rebuilds nothing. Tested: `mingw32-make` runs a Makefile from Git Bash. Recipe lines **must** start with a TAB |
| T-3.3 | Git branching and merging | 2 | Core | 1.5 | Learn Git Branching levels (Main: Intro Sequence 1–4, Ramping Up 1–4); locally: `git switch -c feature`, commit, `git switch main`, `git merge feature`; `git log --oneline --graph --all` |
| T-3.4 | Merge conflicts and undoing things | 2 | Core | 1 | Make a conflict on purpose (both branches edit the same line), resolve it in Vim, `git add`, `git commit`; also `git restore`, `git revert`, `git commit --amend` (local only), `git stash` |
| T-3.5 | Remotes, `.gitignore`, history, pull requests | 2 | Core | 1 | `git remote -v`, `fetch`/`pull`/`push -u`, a feature branch → PR on GitHub → merge → `git pull`; `.gitignore` patterns (`*.exe`, `*.o`, `library/`); `git log -p -- file`, `git blame`, `git show` |
| T-3.6 | Shell scripting basics (variables, `$1`, `if`, `for`, exit status) | 1 | Standard | 1 | Script `stats.sh` that prints word/line counts per notes file. The project builds on this |
| T-3.7 | OverTheWire Bandit, levels 0–10 | 1 | Enrichment | (outside budget) | `ssh bandit0@bandit.labs.overthewire.org -p 2220` (ssh exists in Git Bash) |

## 2. Source map per unit
Format: **Primary** source with location → secondary sources. "p." = printed page; "PDF" = PDF page index.

### Block 1 (verified page ranges)
| Unit | Primary (local) | Secondary (local) | Exercises (verified) |
|---|---|---|---|
| T-1.1 | **Hahn** Ch 2 "What Is Unix? What Is Linux?", pp. 9–36 = PDF 44–71. Key spots: OS/kernel pp. 9–12 (PDF 44–47); FSF/GNU/GPL pp. 14–18 (PDF 49–53); Unix in the 1970s p. 19 (PDF 54); 1980s BSD/System V p. 20 (PDF 55); Linux distributions p. 28 (PDF 63); BSD distributions p. 29 (PDF 64); "What type of Unix should you use?" p. 30 (PDF 65) | Hahn Ch 1 "Introduction to Unix" pp. 1–8 (PDF 36–43): "Why use Unix" p. 2 (PDF 37), "Hints for learning Unix" p. 4 (PDF 39). K&P Preface (PDF ~9–12) and Ch 1 "History and bibliographic notes" pp. 39–40 (PDF 51–52) | Hahn Ch 1 Exercises p. 8 (PDF 43); Hahn Ch 2 Exercises p. 36 (PDF 71). Quiz essay Q1–13 (Section 4) |
| T-1.2 | **Hahn** Ch 3 "The Unix Connection" pp. 37–54 (PDF 72–89): host and terminals p. 41 (PDF 76), client/server p. 49 (PDF 84); Ch 6 "The GUI and the CLI" p. 96 (PDF 131), "Terminal windows" p. 110 (PDF 145) | Hahn Ch 7 keyboard signals pp. 139–151 (PDF 174–186): intr (`^C`) p. 145 (PDF 180), eof (`^D`) p. 148 (PDF 183). Barrett Ch 3 "Rerunning Commands" pp. 35–48 (PDF 51–64): history, `Ctrl-R`, line editing | Hahn Ch 3 Exercises p. 54 (PDF 89); Ch 6 Exercises pp. 128–129 (PDF 163–164) |
| T-1.3 | **K&P** §1.1 "The manual" pp. 10–11 (PDF 22–23) and §1.5 "The rest of the UNIX system" pp. 38–40 (PDF 50–52) | Barrett App. A "Viewing Documentation" p. 206 (PDF 222). Hahn Ch 9 (man/info) and Ch 10 (command syntax) are **not in the local excerpt**; use man7.org and the online Hahn TOC instead | K&P Ex 1-1 p. 7 (PDF 19) (`date\@`). Skip Ex 1-2 (assumes `#` as erase character, which is obsolete) |
| T-1.4 | No dedicated local source found. Use K&P Ch 4 history notes p. 131 (PDF 143) as the fact-check source for the exercise | Missing Semester lectures as a model of reliable sources | Exercise in Section 1 |
| T-1.5 | **K&P** §1.2 "Day-to-day use: files and common commands" pp. 11–21 (PDF 23–33) and §1.3 "More about files: directories" pp. 21–26 (PDF 33–38) | Barrett Ch 4 "Cruising the Filesystem" pp. 49–65 (PDF 65–81) (Tab completion, `cd -`, `pushd/popd`, CDPATH). Barrett App. A "Linux Refresher" pp. 199–207 (PDF 215–223). UnixTut Ch 2 "File Management" PDF 17–24, Ch 3 "Directory Management" PDF 25–29 | K&P Ex 1-3 p. 25 (PDF 37) uses `/usr/games`, which does not exist in Git Bash. Replace it with `ls /usr/bin \| wc -l` |
| T-1.6 | **K&P** §1.2 (cat, pr, wc, tail, cmp, diff) pp. 11–21 (PDF 23–33). Skip its `ed` passages | Barrett Ch 1: "Input, Output, and Pipes" p. 4 (PDF 20); wc p. 6 (PDF 22); head p. 9 (PDF 25). UnixTut Ch 2 (display contents, counting words) PDF 17–24 | K&P "Filename shorthand" p. 26 (PDF 38): try each example |
| T-1.7 | **K&P** §1.4 "The shell" pp. 26–38 (PDF 38–50): filename shorthand p. 26, I/O redirection p. 29 (PDF 41), pipes p. 31 (PDF 43), processes p. 33 (PDF 45) | Barrett Ch 1 pp. 3–18 (PDF 19–34) (pipes plus wc/head/cut/grep/sort/uniq); Barrett Ch 2 "Redirecting Input and Output" p. 27 (PDF 43) and "Disabling Evaluation with Quotes" p. 29 (PDF 45). UnixTut Ch 7 "Pipes and Filters" PDF 48–51 | **K&P Ex 1-4** p. 29 (PDF 41); **Ex 1-5, 1-6** p. 31 (PDF 43); **Ex 1-7** p. 32 (PDF 44) (`who \| sort` vs `who > sort`; `who` exists in Git Bash) |
| T-1.8 | No suitable English local Git book (the Git PDF is Bengali). Primary is external: **Pro Git** Ch 1.1–1.7, 2.1–2.3, 2.5 | Barrett Ch 11 "Apply Version Control to Day-to-Day Files" pp. 197–198 (PDF 213–214) | Pro Git has no exercises. Use the daily commit habit plus the throwaway-repo task |

### Blocks 2–3 (chapter/section level; pages only where cheap)
| Unit | Primary | Secondary |
|---|---|---|
| T-2.1 | Hoover §1.2 "The Three Tools" (shell, editor, debugger, IDE) pp. 5–20 (PDF ~18–33) | Missing Semester 2026 "Development Environment and Tools"; Hoover §6.1.1 object code and linking (PDF ~185) |
| T-2.2 | `vimtutor` (installed) | VimCS, NvimRef; Missing Semester 2020 "Editors (Vim)"; Hoover §1.2.2 text editor (PDF ~24). Hahn Ch 24 (vi) is **not** in the local excerpt, and UnixTut's vi chapter is cut from the preview |
| T-2.3 | `vimtutor -c 2`; Vim `:help text-objects` | NvimRef "Selection" panel; VimNotes items 40–53 (macros, registers, text objects); be aware of its errors |
| T-2.4 | Barrett Ch 5 "Expanding Your Toolbox" pp. 67–94 (PDF 83–110): find p. 71 (PDF 87), diff p. 82 (PDF 98), tr p. 83 (PDF 99) | K&P §4.2 "Other filters" pp. 106–108 (PDF 118–120); Barrett Ch 7 technique #8 xargs p. 120 (PDF 136); GNU coreutils manual |
| T-2.5 | K&P §4.1 "The grep family" pp. 102–106 (PDF 114–118); §3.2 Metacharacters pp. 74–81 (PDF 86–93) | Barrett Ch 5 "grep: A Deeper Look" p. 74 (PDF 90); Barrett Ch 1 grep p. 11 (PDF 27). K&P Ex 3-3 to 3-5 p. 79 (PDF 91), Ex 4-1 p. 105 (PDF 117) |
| T-2.6 | K&P §4.3 sed pp. 108–114 (PDF 120–126); §4.4 awk pp. 114–130 (PDF 126–142) | Barrett Ch 5 "The awk and sed Commands" p. 85 (PDF 101); Missing Semester 2020 "Data Wrangling"; K&P Ex 4-5 to 4-10 (PDF 126–139) |
| T-2.7 | Janssens Ch 5 "Scrubbing Data" (epub; sections Filtering Lines, Extracting Values, Replacing and Deleting Values, Working with CSV) | Barrett Ch 8 "Building a Brash One-Liner" (starts p. 135); K&P §4.5 "Good files and good filters" p. 130 (PDF 142). K&P Ex 4-3, 4-4 p. 108 (PDF 120) |
| T-2.8 | Hoover §6.3.1 "Archives" (PDF ~215) | GNU tar/gzip `--help`. pages: verify before Block 2 |
| T-3.1 | Hoover §1.2.3 "Debugger" (PDF ~26) and §1.3 "How to Debug" pp. 20–31 (PDF ~33–44): crashes, segfaults, partial bugs (written for **gdb**, so translate with the map below) | LLDB tutorial and GDB-to-LLDB command map (external); K&P §6.6 "On bugs and debugging"; Missing Semester "Debugging and Profiling" |
| T-3.2 | Hoover §6.1.3 "Makefiles" (PDF ~195–198) | Janssens Ch 6 "Project Management with Make"; Barrett Ch 11 make example pp. 195–196 (PDF 211–212); Missing Semester 2020 "Metaprogramming"; GNU make manual |
| T-3.3–3.5 | Pro Git Ch 3.1–3.5 (branching, merging, remote branches), 2.4 (undoing), 2.5 (remotes), 6 (GitHub) | Learn Git Branching; GitHub Skills "Introduction to GitHub"; Missing Semester "Version Control (Git)" |
| T-3.6 | K&P §3.3–3.8 pp. 80–98 (PDF 92–110) (creating commands, `$1`, variables, loops) and Ch 5 | Barrett Ch 6–7; Missing Semester 2020 "Shell Tools and Scripting" |

### GDB → LLDB command map (for T-3.1; from lldb.llvm.org "GDB to LLDB command map" + local test)
| gdb | lldb (short form) | | gdb | lldb (short form) |
|---|---|---|---|---|
| `run` | `run` / `r` | | `print x` | `p x` or `frame variable x` (`fr v x`) |
| `break main` | `b main` (`br s -n main`) | | `info locals` | `fr v` (`frame variable --no-args` = `fr v -a`) |
| `break f.c:12` | `b f.c:12` (`br s -f f.c -l 12`) | | `backtrace` | `bt` |
| `next` / `step` | `n` / `s` | | `watch x` | `wa s v x` |
| `finish` | `finish` | | `info breakpoints` | `br l` |
| `continue` | `c` (tested locally) | | `delete 1` | `br del 1` |
| `list` | `list` / `l` (tested locally) | | `display x` | `display x` |
| `quit` | `q` | | | |

## 3. External resources (English, free)
Fetched and checked 2026-12-04 unless marked. Tags: **P** = Primary, **S** = Supplement, **R** = Reference.

| Resource | URL | Units | Tag | Strategy |
|---|---|---|---|---|
| MIT *The Missing Semester of Your CS Education*, 2020 edition: "Course Overview + The Shell" | https://missing.csail.mit.edu/2020/course-shell/ | T-1.2, 1.5–1.7 | P | Watch the lecture, then do every exercise in Git Bash. The best single overview for Block 1 |
| Missing Semester 2020 "Shell Tools and Scripting" | https://missing.csail.mit.edu/2020/shell-tools/ | T-2.4, 3.6 | P | Exercises on `find`, `xargs` and scripts |
| Missing Semester 2020 "Editors (Vim)" | https://missing.csail.mit.edu/2020/editors/ | T-2.2–2.3 | P | Watch after vimtutor; do the `.vimrc` exercise |
| Missing Semester 2020 "Data Wrangling" | https://missing.csail.mit.edu/2020/data-wrangling/ | T-2.5–2.7 | P | Uses `sed`, `awk`, `sort`, `uniq` on real logs. Substitute a local text file for its `ssh` log source |
| Missing Semester 2020 "Command-line Environment" | https://missing.csail.mit.edu/2020/command-line/ | T-1.2 | S | Skip job control and tmux for now (see Section 5) |
| Missing Semester 2020 "Version Control (Git)" | https://missing.csail.mit.edu/2020/version-control/ | T-1.8, 3.3–3.5 | P | First 30 minutes in Block 1 (data model, basic commands); the rest in Block 3 |
| Missing Semester 2020 "Debugging and Profiling" | https://missing.csail.mit.edu/2020/debugging-profiling/ | T-3.1 | S | Debugger part only; profilers are Linux-specific |
| Missing Semester 2020 "Metaprogramming" | https://missing.csail.mit.edu/2020/metaprogramming/ | T-3.2 | S | Make section |
| Missing Semester 2020 YouTube playlist | https://www.youtube.com/playlist?list=PLyzOVJj3bHQuloKGG59rS43e29ro7I57J | all | P | The videos for the lectures above |
| Missing Semester 2026 edition (index) | https://missing.csail.mit.edu/ | T-1.1–1.2, 2.1, 3.1 | S | 2026 lectures: course-shell, command-line-environment, development-environment, debugging-profiling, version-control. There is **no Vim lecture in 2026**, so use 2020 for Vim |
| `vimtutor` (installed in Git Bash; `-c 2` gives chapter 2) | run `vimtutor` | T-2.2–2.3 | P | One full pass, then repeat the lessons you got wrong |
| *Pro Git* 2nd ed. (Chacon and Straub), free, CC BY-NC-SA 3.0 | https://git-scm.com/book/en/v2 | T-1.8, 3.3–3.5 | P | Block 1: 1.1–1.7, 2.1–2.3, 2.5. Block 3: 2.4, 3.1–3.5, Ch 6 |
| Pro Git 3.2 "Basic Branching and Merging" | https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging | T-3.3–3.4 | P | Work through the hotfix/conflict example step by step |
| Learn Git Branching (interactive, in browser) | https://learngitbranching.js.org/ | T-3.3 | P | Do the "Main" levels before touching branches in the real repo |
| GitHub Skills: "Introduction to GitHub" (MIT-licensed template; under 1 hour) | https://github.com/skills/introduction-to-github | T-3.5 | S | Branch → commit → PR → merge on GitHub itself. Use a public copy |
| *The Linux Command Line* (W. Shotts), 7th Internet ed., free PDF, CC BY-NC-ND 3.0 | https://linuxcommand.org/tlcl.php | T-1.3, 1.5–1.7, 2.4–2.6 | S | A modern, free full textbook. Use it where the local Hahn excerpt stops (man pages, redirection, regex). Chapter numbers not checked |
| man7.org Linux man pages (e.g. `ls(1)`, rendered from coreutils 9.11) | https://man7.org/linux/man-pages/man1/ls.1.html | T-1.3 onward | R | Use instead of `man` (not installed). Read SYNOPSIS first |
| GNU Coreutils manual | https://www.gnu.org/software/coreutils/manual/ | T-1.5–1.7, 2.4 | R | Not fetched: gnu.org refused the connection on 2026-12-04. Standard official URL |
| GNU grep / sed / gawk manuals | https://www.gnu.org/software/grep/manual/ , https://www.gnu.org/software/sed/manual/ , https://www.gnu.org/software/gawk/manual/ | T-2.5–2.6 | R | Not fetched (same reason). gawk manual Ch 1 "Getting Started with awk" is a good tutorial |
| GNU make manual | https://www.gnu.org/software/make/manual/ | T-3.2 | R | Not fetched (same reason). Read "An Introduction to Makefiles" only |
| LLDB "GDB to LLDB command map" | https://lldb.llvm.org/use/map.html | T-3.1 | P | Keep open while debugging; table above |
| LLDB tutorial | https://lldb.llvm.org/use/tutorial.html | T-3.1 | S | Linked from the map page; URL inferred from the relative link, not fetched separately |
| OverTheWire Bandit (ssh `bandit.labs.overthewire.org`, port 2220, user `bandit0`) | https://overthewire.org/wargames/bandit/ | T-3.7 | S (Enrichment) | Levels 0–10 drill `ls`, `cat`, `find`, `grep`, `sort`, `uniq` on a real Linux box. Spoiler-free; keep your own notes |

## 4. Past-paper analysis
**Files** (`library/01_Past_Papers/CSE_116/`, both scanned images with no text layer; all 5 page images viewed):
- `CSE 116 - Quiz.pdf` (2 pp.) and `CSE 116 - Quiz 2 (2025).pdf` (3 pp.) are **the same quiz in two shuffled versions**. Headers: `CSE-116-2023-Qz1 … VC-1 … 2024-12-19` and `… VC-2 … 2024-12-19`. So it is Quiz 1 for the 2023 session, held 19 Dec 2024. The "Quiz 2 (2025)" filename is misleading: the "2" is the version code. There is only **one distinct CSE 116 assessment** in the library.
- `_Mixed: CT Questions Collection` (all 33 page images checked on contact sheets): MAT 131/133/135, CSE 111, CSE 113, CSE 114 lab tests and EEE 121 CTs only. **No CSE 116 content.**
- `_Mixed: 1st Semester Finals 2025`: only one image can be extracted (CSE 111 page). No CSE 116 found.

**Structure of the quiz**: 30 MCQs × 1 point, 5 options, no negative marking, "no multiple correct answers".
| Block | Qs | Content | Style | Difficulty |
|---|---|---|---|---|
| Reading comprehension | 13 (Q1–13) | One-page essay on Unix and C: Thompson, Ritchie, Multics → PDP-7, B/BCPL → C, the C rewrite and portability, Kernighan (docs, K&R), Pike (Plan 9), McIlroy (pipelines), the Unix philosophy | Inference and counterfactual questions ("If portability had not been a priority…", "best analogy for pipelines" = relay race) | Easy–medium if you read carefully; tests CLO1 "comprehend technical texts" |
| Vim / Neovim recall | 10 | `w`, `e`, `/pattern`, `A`, `x`, `:wq`, `yy`, `cc`, `u`, `o` | Pick the keystroke | Easy if you have used Vim daily; distractors are look-alikes (`W/w/e/b`, `o/O`, `i/I/A`) |
| Shell recall | 6 | `pwd`, `mv`, `rm -r`, `ls`, `cp`, `cat` | Pick the command; distractors are DOS/made-up names (`deltree`, `ren`, `cwd`) | Easy |
| Toolchain | 1 | "GCC stands for" → GNU Compiler Collection | Recall | Easy |

**Patterns and traps**
- About 43% of marks come from a reading passage, so practise answering inference MCQs on a technical essay (T-1.1, T-1.3, T-1.4).
- Some keys allow two correct answers despite the rubric: save-and-exit offers both `:wq` and `:x`; "delete line and enter Insert" offers both `cc` and `S`; `rm -d` removes only **empty** directories. Know why each is or is not right.
- The essay contains a factual error (Pike credited with co-creating `sed`/`awk`); see T-1.4. Answer from the passage in the exam, but know the truth.
- No lab-test or practical paper for CSE 116 is in the library. The student should expect practical lab evaluation (terminal tasks, Git workflow, Vim) as well; this is an inference, not evidence.

## 5. Windows caveats (Git Bash, checked 2026-12-04)
| Topic | Status in Git Bash | Workaround / decision |
|---|---|---|
| `man`, `info`, `apropos`, `whatis` | **Missing** | `cmd --help`, bash `help`, `git help <cmd>` (HTML), man7.org |
| `zip` | Missing (`unzip` present) | `/c/Windows/System32/tar.exe -a -cf out.zip …` (tested) |
| `make` | Only `mingw32-make` | Use `mingw32-make`, or `alias make=mingw32-make` in `~/.bashrc` |
| `gdb` | Not usable (ignore the copy inside the Inkscape install) | `lldb` (tested with `gcc -g -O0`; executables are `.exe`) |
| `tree`, `top`, `wget`, `tldr` | Missing | `find . -maxdepth 2`; Task Manager / `ps`; `curl -O`; man7 |
| `chmod` / permissions, owners, groups | `chmod 600` and `chmod -x` have **no visible effect** on NTFS (tested) | **Do later on WSL**: K&P §2.4 Permissions pp. 52–57 (PDF 64–69), Ex 2-5; UnixTut Ch 4 PDF 30–36 |
| Inodes, links, `/dev`, devices | Partly emulated | **Do later on WSL**: K&P §2.5–2.7 (PDF 69–81) |
| Processes, signals, job control (`&`, `fg`, `bg`, `kill`, `ps`) | Basic `ps`, `kill`, `&` work, but behaviour differs | `Ctrl-C` only for now; **job control and signals on WSL later**. UnixTut Ch 8 PDF 52–57 |
| Package managers (`apt`) | Not applicable | **Do later on WSL** |
| Line endings (CRLF vs LF) | Can break shell scripts and diffs | `git config --global core.autocrlf input` or `true`. Check the current setting before changing it; `file script.sh` shows "CRLF" |
| Paths | `C:\Users\…` = `/c/Users/…`; spaces need quotes | Always quote `"$path"`; keep the practice folder free of spaces |
| `vimtutor`, `ssh`, `grep/sed/gawk/find/sort/uniq/cut/tr/diff/tar/gzip/bzip2/xz/curl`, `who`, `date` | Present | Use as is |

## 6. Project options (8–10 pomodoros, built in Blocks 2–3)
| Option | Scope | Graded deliverables | Units used |
|---|---|---|---|
| **A. Study-repo toolkit** (recommended: daily use, ties to the programme) | A `tools/` set of bash scripts for this repo: `stats.sh` (lines/words per course in `notes/`, sorted), `pomo.sh` (sum pomodoros per course from `PROGRESS.md`/logs with `awk`), `attendance.sh` (percentage from `ATTENDANCE.md`, warn under 75%), `backup.sh` (`tar -czf` a dated archive of notes, excluding `library/`) | (1) scripts with `--help` and exit codes; (2) a README with sample output; (3) a test run on a copy of the files; (4) Git history on a feature branch merged by PR; (5) a 5-minute demo | T-1.5–1.8, T-2.4–2.8, T-3.3–3.6 |
| **B. C project build and debug kit** (pairs with CSE 113/114) | Take one multi-file C program from CSE 113/114 work: write a Makefile (`all clean run debug test`), a `test.sh` that diffs program output against expected files, and a debugging log with 3 planted bugs found with lldb (breakpoint, watchpoint, backtrace) | (1) Makefile with incremental builds working; (2) `make test` passes; (3) a debug log with lldb transcripts; (4) work on `feature/*` branches with at least one resolved merge conflict; (5) a `.gitignore` for `*.o *.exe` | T-2.1–2.2, T-3.1–3.5 |
| **C. Text-processing pipeline** | Pick a public plain-text dataset (e.g. a Project Gutenberg book or a CSV): pipelines for word frequency, longest lines, per-chapter counts and simple CSV statistics with `awk`, wrapped in a script plus a Makefile that rebuilds the reports when the data changes (Janssens Ch 6 style) | (1) `report.sh` and a Makefile; (2) generated report `.md`; (3) a one-paragraph explanation per pipeline stage; (4) Git history | T-2.4–2.8, T-3.2, T-3.6 |

## 7. Summary for the Head Agent
- **File**: `E:\1st_Semester\CSE_116\research\source-map.md`.
- **Units**: 8 in Block 1 (8 pomodoros), 8 in Block 2 (9), 6 + 1 Enrichment in Block 3 (8). Basic Git is in Block 1 (T-1.8).
- **Block 1 pages are verified**, with offsets: K&P PDF = p + 12; Hahn PDF = p + 35; Barrett PDF = p + 16. Exercises chosen: K&P Ex 1-1, 1-4 to 1-7 (Ex 1-3 changed, Ex 1-2 skipped); Hahn Ch 1/2/3/6 exercise sets.
- **Gaps**: the Hahn PDF is only printed pp. 1–151 (no man-page, redirection, regex or vi chapters). The Unix Tutorial is a 64-page preview (no vi or shell scripting). The local Git book is Bengali and was excluded. Pro Git (free) is the Git Primary, and Shotts's free *The Linux Command Line* fills the Hahn gaps. *UNIX Power Tools* is not in the library.
- **Past papers**: only one CSE 116 quiz exists (two shuffled versions; the "Quiz 2 (2025)" name is misleading): 30 × 1-point MCQs, 13 reading comprehension + 17 Vim/shell recall. Neither the CT collection nor the Finals file contains CSE 116.
- **Tested in Git Bash**: no `man`, `zip`, `make` or `tree`; `mingw32-make` and `lldb` work together; Windows `tar.exe` makes zip files; `chmod` has no visible effect, so permissions, processes/job control and packages are deferred to WSL.
- **Unverified**: gnu.org manuals were unreachable (URLs are the standard ones). LLDB tutorial URL inferred from the map page. Hoover and Block 2–3 PDF pages marked "~" are approximate (±1).
