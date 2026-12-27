# md2pdf: Markdown → academic PDF

Every study-facing Markdown file in this programme has a PDF twin beside it: the `.md` is for editing,
the `.pdf` for reading, printing and checking. This tool makes them.

```bash
cd /e/1st_Semester
node tools/md2pdf/md2pdf.mjs                    # rebuild only the PDFs older than their .md
node tools/md2pdf/md2pdf.mjs --all              # rebuild every PDF
node tools/md2pdf/md2pdf.mjs SYLLABUS.md a/b.md # just these files
node tools/md2pdf/md2pdf.mjs --html x.md        # also keep x.html next to it, to debug the layout
```

First run on a fresh clone: `cd tools/md2pdf && npm install`.

## Two looks
- **Papers and sheets** (`paper.css`): files whose front matter says `layout: paper` or `layout: sheet` are set like a CU semester-final
  question paper: boxed small-caps heading, italic instructions, Q1 / a) / i. labels, marks in the right-hand margin. They live in `src/`
  folders and print one level up, so `schedule/` and `assessments/Wnn/` show only PDFs. Conventions: CLAUDE.md, "Papers and PDFs".
- **Everything else** (`academic.css`): an article-style page beside the `.md`. `pdf: no` in the front matter means never printed.

## What it does
1. Parses GitHub-flavoured Markdown with `marked`; `$...$` and `$$...$$` maths with KaTeX;
   code blocks are highlighted with `highlight.js` (muted print colours).
2. Wraps it in `academic.css`: A4, Computer Modern text (the KaTeX font, so text and maths match),
   title block with a double rule, booktabs-style tables, running header (course · title),
   footer (source path · "Page X of Y"), a contents list for long documents.
3. Prints the page to PDF with the approved Edge in headless mode.

It reports maths errors per file; fix the Markdown until there are none.
Links to other `.md` files point to their `.pdf` twins. Which files count as study-facing: all tracked
or new `.md` except `CLAUDE.md`, `.claude/`, `tools/` and `library/`.

PDFs are git-ignored (the repo ignores `*.pdf`); they can always be rebuilt from the Markdown.
