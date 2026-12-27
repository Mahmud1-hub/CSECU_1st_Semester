---
layout: sheet
ticks: yes
top: First Semester B.Sc. Engineering, Rebuild Programme
title: CSE 116 (System and Software Tools Lab)
left: Lab Sheet 1
right: Marks: 20
left2: Due: Sunday, 3 January 2027
right2: Units: T-1.5 and T-1.8
instructions: Complete Parts A to D in Git Bash. Copy each command with its real output into your Word file and add one line saying what it showed. Marks: correctness 9, design 4, style 2, viva answers 5.
---

Git Bash differs from the Linux used in the lecture videos. There is no `man`, so use `ls --help` or `help cd`. There is no `tree` or `zip`. `chmod` has no visible effect. Drive `C:\` is `/c`, and `~` is your Windows user folder.

## Part A. Moving around the filesystem

A1. Run `cd ~` and `pwd`, then `mkdir -p cse116-play/a/b/c` and `cd cse116-play`. Show `pwd` again.

A2. Run `ls`, `ls -l` and `ls -la`. Say what `.` and `..` are, and why only `-a` shows them.

A3. Relative paths: from `cse116-play` go to `a/b/c` in one command, then back with `..` in one command. Show `pwd` after each.

A4. Absolute paths: go to `a/b` with a path that starts with `/c/Users/` or `~/`. Show `pwd`.

A5. Run `cd -` twice. Show what it prints each time and explain what it does.

A6. Make a file with `echo "first note" > a/b/note.txt` and show it with `cat a/b/note.txt`.

A7. Run `cp -r a a-copy`, then `ls -R a-copy`. Show the error `cp` gives without `-r`, and explain it.

A8. Use `mv` to rename `a-copy/b/note.txt` to `a-copy/b/readme.txt`, then to move `a-copy` to `backup`. Show `ls -R backup`.

A9. Run `rmdir backup/b/c`, which works, then `rmdir backup`, which fails. Show the error and explain it.

A10. Run `rm -ri backup`, answer the prompts, and show that `backup` is gone.

A11. Run `ls /c`, then `cd "$USERPROFILE"; pwd` and `cd ~; pwd`. Are they the same folder? Explain the two ways of writing the path.

A12. Final state: `ls -R ~/cse116-play` shows `a/b/c` and `a/b/note.txt`.

## Part B. Git in a throwaway repository

Work in `~/cse116-play/git-demo`, outside the programme repository, so that nothing here can reach GitHub.

B1. Run `mkdir git-demo && cd git-demo && git init`. Copy the identity from the programme repository, for this repository only, and show `git config user.name` (not the e-mail).

```bash
git config user.name  "$(git -C /e/1st_Semester config user.name)"
git config user.email "$(git -C /e/1st_Semester config user.email)"
```

B2. Create `notes.txt` with one line. Run `git status` before and after `git add notes.txt`.

B3. Run `git commit -m "Add notes file"`, then `git log --oneline`.

B4. Add a second line. Show `git diff`; then `git add notes.txt` and show `git diff` (now empty) and `git diff --staged`. Commit with a clear message.

B5. Add a junk line and show it with `git diff`. Throw it away with `git restore notes.txt`, and prove it is gone with `cat` and `git status`.

B6. Make at least two more small commits. Show the final `git log --oneline` with four commits or more.

B7. Create `secret.pdf`, and a `.gitignore` containing `*.pdf`. Show `git status` before and after creating `.gitignore`, commit `.gitignore` only, and show `git check-ignore -v secret.pdf`.

B8. If you see `LF will be replaced by CRLF`, note in one line what it means and why it is harmless here.

## Part C. The programme repository

Work in `/e/1st_Semester`.

C1. Run `git remote -v`. Say in one sentence what `origin` is.

C2. At the start of a study day run `git pull` and `git status`.

C3. On two different days run `git add -A`, `git commit -m "Day NN: ..."` and `git push`. Show `git log --oneline -5` once at the end of the week.

C4. Prove that the books are protected: `git check-ignore -v library/`, and `git ls-files library | wc -l`, which must print 0. Say in one sentence why the books must stay local.

C5. On a day when you created files, show `git status` before `git add -A` and say what you checked first.

## Part D. Missing Semester exercises

From "Course overview + the shell", missing.csail.mit.edu/2020/course-shell.

D1. Run `echo $SHELL`. Which shell is it?

D2. Run `mkdir -p /tmp/missing` and `cd` into it.

D3. Use `touch --help | head -5` in place of `man touch`. Say what `touch` does to a file that does not exist, and to one that does.

D4. Create the file `semester` with the two lines `#!/bin/sh` and `echo "hello from semester"`, using `echo` with `>` for the first and `>>` for the second. Show `cat semester`.

D5. Run it as `./semester` and as `sh semester`. Show `ls -l semester` before and after `chmod -x semester`, then run `./semester` again. Explain why this differs from the lecture.

D6. Optional: the `curl --head --silent` and `last-modified.txt` exercise. A network error counts as evidence if you explain it.

## Viva questions

Answer each in two to four sentences, in your own words.

V1. What is the difference between an absolute and a relative path? Give one of each from your own work.

V2. What do `~`, `.`, `..` and `-` mean to `cd`?

V3. Why is `rm -ri` safer than `rm -r`, and why is there no Recycle Bin for `rm`?

V4. Why did `rmdir backup` fail while `rm -ri backup` worked?

V5. Describe Git's three areas and the command that moves a change between each pair.

V6. What do `git diff` and `git diff --staged` show, and when is each one empty?

V7. What did `git restore notes.txt` do to your junk line, and why can Git not bring it back?

V8. What is the difference between `git commit` and `git push`? What does `git pull` do before you start work?

V9. Why is `library/` kept out of the public repository, and which line of `.gitignore` does it? What would you do if a PDF had been committed by mistake? Describe the idea only.

V10. Name one way Git Bash differs from a Linux terminal that you met this week, and how you worked around it.

---

## Submission
One Word file, `lab-cse116.docx`, with Parts A to D and answers V1 to V10. Paste terminal output as text, not as a screenshot. Begin it with three lines: *I worked on this myself, within the stated rules. Hints used: … Time taken: …* Drop it in the `inbox` folder and type `/inbox`. Your Windows user name is removed before anything is published; never paste a password or token.

## Reading
Kernighan and Pike 1.2 and 1.3; Barrett chapter 4; *Pro Git* 1.1 to 1.7, 2.1 to 2.3 and 2.5 (git-scm.com/book).
