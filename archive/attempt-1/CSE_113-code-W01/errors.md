# errors.md: breaking hello.c on purpose (C-1.1)

| Field | Value |
|-------|-------|
| Course | CSE 113/114 |
| Unit | C-1.1 |
| Date | Day 4 (2026-12-08), P3 |
| Task source | `assessments/W01/lab-c.md` Task 1 item 2 |
| Build command | `gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c` |
| Working file | `brokenhello.c` (copy of `hello.c`, broken one way at a time and fixed before the next) |

## (a) Missing ;

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c
brokenhello.c:4:29: error: expected ';' after expression
    4 |     printf("Hello, World\n")
      |                             ^
      |                             ;
1 error generated.
```

**My explanation:** it said that a semicolon was expected after the expression of printf , so I went back and fixed the syntax.

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c

<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ ./brokenhello.exe
Hello, World
```

- [x] Done

## (b) Missing closing "

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c
brokenhello.c:4:12: warning: missing terminating '"' character [-Winvalid-pp-token]
    4 |     printf("Hello, World\n);
      |            ^
brokenhello.c:4:12: error: expected expression
1 warning and 1 error generated.
```

**My explanation:** It said that at line 4 at the 12th character, there should've beena  terminating double quote to terminate the initialized double quote, it was a warning. but then, because it expected the expression to end which it never did, it gave an error and I went back and fixed it.

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c

<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ ./brokenhello.exe
Hello, World
```

- [x] Done

## (c) Missing final }

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c
brokenhello.c:5:14: error: expected '}'
    5 |     return 0;
      |              ^
brokenhello.c:3:15: note: to match this '{'
    3 | int main(void){
      |               ^
1 error generated.
```

**My explanation:** In here the closing curly brace was missing, making the function go endlessly. I fixed that and it ran perfectly again.

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c

<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ ./brokenhello.exe
Hello, World
```

- [x] Done

## (d) printf misspelt as print

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c
brokenhello.c:4:5: error: call to undeclared function 'print'; ISO C99 and later do not support
      implicit function declarations [-Wimplicit-function-declaration]
    4 |     print("Hello, World\n");
      |     ^
brokenhello.c:4:5: note: did you mean 'printf'?
C:/Program Files/WinGet/Packages/MartinStorsjo.LLVM-MinGW.UCRT_Microsoft.Winget.Source_8wekyb3d8bbwe/llvm-mingw-20261117-ucrt-x86_64/include/stdio.h:400:15: note:
      'printf' declared here
  400 |   int __cdecl printf(const char * __restrict__ _Format,...);
      |               ^
1 error generated.
```

**My explanation:** I can see that print is not a defined function in ISO C99 or later so IO went back and used the defined one which is printf.

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c

<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ ./brokenhello.exe
Hello, World
```

- [x] Done

## (e) #include removed

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c
brokenhello.c:4:5: error: call to undeclared library function 'printf' with type
      'int (const char *, ...)'; ISO C99 and later do not support implicit function declarations
      [-Wimplicit-function-declaration]
    4 |     printf("Hello, World\n");
      |     ^
brokenhello.c:4:5: note: include the header <stdio.h> or explicitly provide a declaration for
      'printf'
1 error generated.
```

**My explanation:** In here, I can see that because I didn't provided the directive which is a header file containing the functions that I used in the program, It didn't knew how to print, just like it didn't knew how to print when I didn't use a define printf function, so I went back and added the preprocessing directive again.

```bash
<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ gcc -Wall -Wextra -std=c17 -o brokenhello brokenhello.c

<you>@<host> UCRT64 /e/1st_Semester/CSE_113/code/W01 (main)
$ ./brokenhello.exe
Hello, World
```

- [x] Done

## Files

- `brokenhello.c`: working copy (final state = fixed)
- `hello.c`: the original, untouched
