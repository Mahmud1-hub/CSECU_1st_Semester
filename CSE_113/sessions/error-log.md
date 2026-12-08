# CSE 113 Error Log

One row per mistake found in practice, quizzes or tutor sessions. Review before each quiz and CT.

| Date | Unit | Mistake | Why | Fix / rule to remember |
|---|---|---|---|---|
| 2026-12-08 | C-1.1 | `hello.c` printed `Hello, World!`, but the spec asked for `hello, world` | Typed the greeting from memory instead of copying it from the spec | Output must match the spec character by character (case, punctuation, spaces). Copy it from the spec. |
| 2026-12-08 | C-1.1 | Missing `"`: thought the error came because "the expression never ended" | Did not know that a string literal cannot continue onto the next line | The lexer hits the end of the line inside the string, so it warns first. The rest of the line is swallowed, and then the parser fails. The column shows where the string **starts**. |
| 2026-12-08 | C-1.1 | Missing `}`: said it made "the function go endlessly" | Mixed up compile time with run time | A compile `error:` means no `.exe` was made and nothing ran. The compiler reached the end of the file inside `main`. The `note: to match this '{'` points to the open brace. |
| 2026-12-08 | C-1.1 | `print`: said it "is not a defined function in ISO C99 or later" | Mixed up *undeclared* with *not defined* | C99+ has no implicit declarations, so calling a name that has no declaration above it is an error. Read the `did you mean` note. |
| 2026-12-08 | C-1.1 | No `#include`: said the header contains the functions, so the compiler "didn't know how to print" | Thought the header holds the code | A header holds **declarations** (prototypes). The function's code comes from the C library (which stage joins it in is viva V1: run the c89 experiment). |
