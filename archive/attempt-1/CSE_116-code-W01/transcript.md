# W01 CSE 116 Transcript

| Field | Value |
|-------|-------|
| Student | `<you>` |
| Environment | Git Bash (MSYS2 UCRT64) on Windows |
| Date | Day 1, Sat 2026-12-05 |
| Units | T-1.5 |
| Time (Part A) | 85 min of focus in 4 sittings (20 + 20 + 25 + 20 min), Day 1 |

## Part A (T-1.5): moving around the filesystem

### - [x] A1. Make the play area and go into it

```bash
<you>@<host> UCRT64 ~
$ cd ~

<you>@<host> UCRT64 ~
$ pwd
/c/Users/<you>

<you>@<host> UCRT64 ~
$ mkdir -p cse116-play/a/b/c

<you>@<host> UCRT64 ~
$ cd cse116-play

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/

<you>@<host> UCRT64 ~/cse116-play
$ pwd
/c/Users/<you>/cse116-play
```

_Shows:_ `pwd` prints the absolute path of the current directory before and after `cd cse116-play`.

### - [x] A2. `ls`, `ls -l`, `ls -la`: what `.` and `..` are

```bash
<you>@<host> UCRT64 ~/cse116-play
$ ls
a/

<you>@<host> UCRT64 ~/cse116-play
$ ls -l
total 0
drwxr-xr-x 1 <you> 197121 0 Dec  5 21:26 a/

<you>@<host> UCRT64 ~/cse116-play
$ ls -la
total 12
drwxr-xr-x 1 <you> 197121 0 Dec  5 21:26 ./
drwxr-xr-x 1 <you> 197121 0 Dec  5 21:26 ../
drwxr-xr-x 1 <you> 197121 0 Dec  5 21:26 a/

<you>@<host> UCRT64 ~/cse116-play
$ ls -a
./  ../  a/
```

Explanation: . is the current directory and .. is the parent directory, -a flag tell us about all the things to list even the . .. things

### - [x] A3. Relative paths: into `a/b/c` and back with `..`

The two `cd -` runs straight after `cd a/b/c/` are shown under A5.

```bash
<you>@<host> UCRT64 ~/cse116-play
$ cd a/b/c/

<you>@<host> UCRT64 ~/cse116-play/a/b/c
$ cd ../../

<you>@<host> UCRT64 ~/cse116-play/a
$ cd -
/c/Users/<you>/cse116-play/a/b/c

<you>@<host> UCRT64 ~/cse116-play/a/b/c
$ cd ../../..

<you>@<host> UCRT64 ~/cse116-play
$ pwd
/c/Users/<you>/cse116-play

<you>@<host> UCRT64 ~/cse116-play
$ cd -
/c/Users/<you>/cse116-play/a/b/c

<you>@<host> UCRT64 ~/cse116-play/a/b/c
$ pwd
/c/Users/<you>/cse116-play/a/b/c

<you>@<host> UCRT64 ~/cse116-play/a/b/c
$ cd ..

<you>@<host> UCRT64 ~/cse116-play/a/b
$ pwd
/c/Users/<you>/cse116-play/a/b

<you>@<host> UCRT64 ~/cse116-play/a/b
$ cd ..

<you>@<host> UCRT64 ~/cse116-play/a
$ pwd
/c/Users/<you>/cse116-play/a

<you>@<host> UCRT64 ~/cse116-play/a
$ cd ..

<you>@<host> UCRT64 ~/cse116-play
$ pwd
/c/Users/<you>/cse116-play
```

_Shows:_ `cd a/b/c/` reaches the deepest folder in one step; `cd ../../..` and three single `cd ..` steps each return to `cse116-play`.

### - [x] A4. Absolute paths to `a/b`

```bash
<you>@<host> UCRT64 ~/cse116-play
$ cd /c/Users/<you>/cse116-play/a/b

<you>@<host> UCRT64 ~/cse116-play/a/b
$ pwd
/c/Users/<you>/cse116-play/a/b

<you>@<host> UCRT64 ~/cse116-play/a/b
$ cd -
/c/Users/<you>/cse116-play

<you>@<host> UCRT64 ~/cse116-play
$ cd ~/cse116-play/a/b

<you>@<host> UCRT64 ~/cse116-play/a/b
$ pwd
/c/Users/<you>/cse116-play/a/b
```

_Shows:_ both `/c/Users/<you>/...` and `~/...` reach the same `a/b` folder from anywhere.

### - [x] A5. `cd -` twice

Run straight after `cd a/b/c/` (A3):

```bash
<you>@<host> UCRT64 ~/cse116-play
$ cd a/b/c/

<you>@<host> UCRT64 ~/cse116-play/a/b/c
$ cd -
/c/Users/<you>/cse116-play

<you>@<host> UCRT64 ~/cse116-play
$ cd -
/c/Users/<you>/cse116-play/a/b/c
```

Explanation: - it toggles between two recent directories.

Extra runs later in the session (after A4):

```bash
<you>@<host> UCRT64 ~/cse116-play/a/b
$ cd ~

<you>@<host> UCRT64 ~
$ cd ~

<you>@<host> UCRT64 ~
$ cd -
/c/Users/<you>

<you>@<host> UCRT64 ~
$ cd -
/c/Users/<you>
```

_Shows:_ after `cd ~` twice, the previous directory is also `~`, so `cd -` prints the home path both times.

### - [x] A6. Create and show `note.txt`

```bash
<you>@<host> UCRT64 ~
$ echo "first note" > ./cse116-play/a/b/note.txt

<you>@<host> UCRT64 ~
$ cat ./cse116-play/a/b/note.txt
first note
```

_Shows:_ `>` writes the `echo` text into a new file; `cat` prints its contents.

### - [x] A7. `cp -r` and why `cp` without `-r` fails

```bash
<you>@<host> UCRT64 ~
$ cd ./cse116-play/

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/

<you>@<host> UCRT64 ~/cse116-play
$ cp a a-copy
cp: -r not specified; omitting directory 'a'

<you>@<host> UCRT64 ~/cse116-play
$ cp -r a a-copy

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/  a-copy/

<you>@<host> UCRT64 ~/cse116-play
$ ls -R a-copy/
a-copy/:
b/

a-copy/b:
c/  note.txt

a-copy/b/c:
```

Explanation: cp without -r flag fails on a directory because, -r flag tells to go recursively into the directory because, a directory consists of other files too.

### - [x] A8. `mv` to rename and to move

```bash
<you>@<host> UCRT64 ~/cse116-play
$ mv a-copy/b/note.txt a-copy/b/readme.txt

<you>@<host> UCRT64 ~/cse116-play
$ ls a-copy/b/
c/  readme.txt

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/  a-copy/

<you>@<host> UCRT64 ~/cse116-play
$ mv a-copy backup

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/  backup/

<you>@<host> UCRT64 ~/cse116-play
$ ls -R backup
backup:
b/

backup/b:
c/  readme.txt

backup/b/c:
```

_Shows:_ the first `mv` renames `note.txt` to `readme.txt`; the second renames the folder `a-copy` to `backup` with its contents intact.

### - [x] A9. `rmdir` on an empty and a non-empty folder

```bash
<you>@<host> UCRT64 ~/cse116-play
$ rmdir backup/b/c/

<you>@<host> UCRT64 ~/cse116-play
$ rmdir backup/
rmdir: failed to remove 'backup/': Directory not empty
```

Explanation: rmdir backup at the end failed because backup still contained b folder, but rmdir can only remove an empty single folder.

### - [x] A10. `rm -ri backup`

```bash
<you>@<host> UCRT64 ~/cse116-play
$ ls
a/  backup/

<you>@<host> UCRT64 ~/cse116-play
$ rm -ri backup/
rm: descend into directory 'backup/'? y
rm: descend into directory 'backup/b'? y
rm: remove regular file 'backup/b/readme.txt'? y
rm: remove directory 'backup/b'? y
rm: remove directory 'backup/'? y

<you>@<host> UCRT64 ~/cse116-play
$ ls
a/
```

_Shows:_ `-i` asks before each step; after answering `y` to all, `backup` is gone and only `a/` remains.

### - [x] A11. Windows drives and the home folder

```bash
<you>@<host> UCRT64 ~/cse116-play
$ ls /c
'$Recycle.Bin'/
 AGENTS.md
'Documents and Settings'@
 DumpStack.log.tmp
 OneDriveTemp/
 PerfLogs/
'Program Files'/
'Program Files (x86)'/
 ProgramData/
 Recovery/
'System Volume Information'/
 Users/
 Windows/
 appverifUI.dll*
 inetpub/
 nvm4w/
 pagefile.sys
 swapfile.sys
 tmp/
 vfcompat.dll*

<you>@<host> UCRT64 ~/cse116-play
$ cd "$USERPROFILE"

<you>@<host> UCRT64 ~
$ pwd
/c/Users/<you>

<you>@<host> UCRT64 ~
$ cd "$USERPROFILE"; pwd
/c/Users/<you>

<you>@<host> UCRT64 ~
$ cd ~;pwd
/c/Users/<you>
```

Explanation: They are the same folder, as in one, I used a environment variable and other I gone directly. But I don't know the usage of ; and also why the USERPROFILE was in double quoute. the difference between `C:\Users\<you>` and `/c/Users/<you>` is that the first one is the convention of Windows as windows creates different roots for different drives and the second one is the convention of gitbash, which mounts the c drive in /c and also forward slash is used here, whereas backward slash is used in windows.

### - [x] A12. Final state

```bash
<you>@<host> UCRT64 ~
$ ls -r ~/cse116-play/
a/

<you>@<host> UCRT64 ~
$ ls -R ~/cse116-play/
/c/Users/<you>/cse116-play/:
a/

/c/Users/<you>/cse116-play/a:
b/

/c/Users/<you>/cse116-play/a/b:
c/  note.txt

/c/Users/<you>/cse116-play/a/b/c:

<you>@<host> UCRT64 ~
$
```

_Shows:_ `ls -r` (lower-case) lists in reverse order without descending; `ls -R` lists every level, with `a/b/c` and `a/b/note.txt` still present.

## Part B (T-1.8): Git in a throwaway repository

_Not done yet — moved to Day 2 (late start on Day 1)._

## Open questions (for the tutor)

1. From A11: "But I don't know the usage of ; and also why the USERPROFILE was in double quoute."
2. Note: using --help on ls didn't work but worked on cd why?

```bash
<you>@<host> UCRT64 ~
$ ls --help
bash: $'\302\203ls': command not found

<you>@<host> UCRT64 ~
$ help ls
bash: help: no help topics match `ls'.  Try `help help' or `man -k ls' or `info ls'.

<you>@<host> UCRT64 ~
$ cd --help
cd: cd [-L|[-P [-e]]] [-@] [dir]
    Change the shell working directory.

    Change the current directory to DIR.  The default DIR is the value of the
    HOME shell variable. If DIR is "-", it is converted to $OLDPWD.

    The variable CDPATH defines the search path for the directory containing
    DIR.  Alternative directory names in CDPATH are separated by a colon (:).
    A null directory name is the same as the current directory.  If DIR begins
    with a slash (/), then CDPATH is not used.

    If the directory is not found, and the shell option `cdable_vars' is set,
    the word is assumed to be  a variable name.  If that variable has a value,
    its value is used for DIR.

    Options:
      -L        force symbolic links to be followed: resolve symbolic
                links in DIR after processing instances of `..'
      -P        use the physical directory structure without following
                symbolic links: resolve symbolic links in DIR before
                processing instances of `..'
      -e        if the -P option is supplied, and the current working
                directory cannot be determined successfully, exit with
                a non-zero status
      -@        on systems that support it, present a file with extended
                attributes as a directory containing the file attributes

    The default is to follow symbolic links, as if `-L' were specified.
    `..' is processed by removing the immediately previous pathname component
    back to a slash or the beginning of DIR.

    Exit Status:
    Returns 0 if the directory is changed, and if $PWD is set successfully when
    -P is used; non-zero otherwise.

<you>@<host> UCRT64 ~
$
```

Answers: see `CSE_116/sessions/2026-12-05-P1-feedback.md`.
