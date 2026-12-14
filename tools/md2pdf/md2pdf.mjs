#!/usr/bin/env node
// md2pdf: Markdown (GFM + $LaTeX$ maths) -> academic-style PDF, printed by the approved Edge (headless).
//
//   node tools/md2pdf/md2pdf.mjs                  every study-facing .md that is newer than its PDF
//   node tools/md2pdf/md2pdf.mjs --all            rebuild every study-facing .md
//   node tools/md2pdf/md2pdf.mjs a.md b.md        just these files (any path)
//   add --html to keep the intermediate HTML next to the PDF (for debugging the layout)
//
// The PDF is written next to the .md with the same name. PDFs are git-ignored (regenerable).
import { Marked } from "marked";
import markedKatex from "marked-katex-extension";
import hljs from "highlight.js";
import { execFileSync, spawnSync } from "node:child_process";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, "..", "..");
const EDGE_CANDIDATES = [
  "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
  "C:/Program Files/Microsoft/Edge/Application/msedge.exe",
];

// Files that are configuration for agents/tools, not reading material.
const EXCLUDE = [/^CLAUDE\.md$/i, /^\.claude\//, /^tools\//, /^library\//];

const COURSES = {
  CSE_111: "CSE 111 · Introduction to Computer Science",
  CSE_113: "CSE 113 · Structured Programming",
  CSE_114: "CSE 114 · Structured Programming Lab",
  CSE_116: "CSE 116 · System and Software Tools Lab",
  EEE_121: "EEE 121 · Electrical Engineering",
  EEE_122: "EEE 122 · Electrical Engineering Lab",
  MAT_133: "MAT 133 · Discrete Mathematics",
  MAT_135: "MAT 135 · Calculus and Analytic Geometry",
};
const FILE_COURSE = { // assessments/W01/pset-mat135.md -> MAT_135
  "pset-c": "CSE_113", "lab-c": "CSE_114", "pset-cse111": "CSE_111", "lab-cse116": "CSE_116",
  "pset-eee": "EEE_121", "lab-eee": "EEE_122", "pset-mat133": "MAT_133", "pset-mat135": "MAT_135",
};

// ---------- helpers ----------
const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const cssString = (s) => '"' + String(s).replace(/\\/g, "\\\\").replace(/"/g, '\\"') + '"';
const rel = (p) => path.relative(ROOT, p).split(path.sep).join("/");

function courseFor(relPath) {
  const top = relPath.split("/")[0];
  if (COURSES[top]) return COURSES[top];
  const stem = path.parse(relPath).name.replace(/-(solutions?|key)$/i, "");
  if (FILE_COURSE[stem]) return COURSES[FILE_COURSE[stem]];
  return "1st Semester Rebuild";
}

function slugify(text) {
  return text.toLowerCase().replace(/<[^>]+>/g, "").replace(/[^\p{L}\p{N}]+/gu, "-").replace(/^-|-$/g, "");
}

// ---------- Markdown -> HTML ----------
function renderMarkdown(src, mdDir) {
  const headings = [];
  const usedIds = new Map();
  const marked = new Marked({ gfm: true, breaks: false });
  marked.use(markedKatex({ throwOnError: false, nonStandard: true, output: "html", strict: false }));
  marked.use({
    // TeX-style quotes: the Computer Modern face draws a straight " as a closing quote.
    walkTokens(token) {
      if (token.type === "text" && !token.tokens && typeof token.text === "string") {
        token.text = token.text
          .replace(/(^|[\s(\[{—–-])"/g, "$1“").replace(/"/g, "”")
          .replace(/(^|[\s(\[{—–-])'/g, "$1‘").replace(/'/g, "’");
      }
    },
    renderer: {
      heading({ tokens, depth, text }) {
        const inner = this.parser.parseInline(tokens);
        let id = slugify(text) || "section";
        const n = usedIds.get(id) || 0;
        usedIds.set(id, n + 1);
        if (n) id += "-" + n;
        headings.push({ depth, id, html: inner });
        return `<h${depth} id="${id}">${inner}</h${depth}>\n`;
      },
      code({ text, lang }) {
        const language = (lang || "").trim().split(/\s+/)[0].toLowerCase();
        let body;
        if (language && hljs.getLanguage(language)) body = hljs.highlight(text, { language }).value;
        else body = esc(text);
        const label = language && language !== "text" && language !== "plaintext" ? `<span class="lang">${esc(language)}</span>` : "";
        return `<figure class="code">${label}<pre><code class="hljs">${body}</code></pre></figure>\n`;
      },
      link({ href, title, tokens }) {
        const inner = this.parser.parseInline(tokens);
        let h = href || "";
        // A link to another Markdown file points to its PDF twin instead.
        if (!/^[a-z]+:/i.test(h) && !h.startsWith("#")) {
          h = h.replace(/\.md(#.*)?$/i, ".pdf$1");
        }
        const t = title ? ` title="${esc(title)}"` : "";
        return `<a href="${esc(h)}"${t}>${inner}</a>`;
      },
      checkbox({ checked }) {
        return `<span class="box">${checked ? "☑" : "☐"}</span> `;
      },
    },
  });
  let html = marked.parse(src);
  // "| | |" key-value tables (empty header row) -> no header, styled as a fact sheet.
  html = html.replace(/<table>\s*<thead>\s*<tr>(?:\s*<th[^>]*>\s*<\/th>)+\s*<\/tr>\s*<\/thead>/g, '<table class="kv">');
  // Task-list items lose their bullet.
  html = html.replace(/<li><span class="box">/g, '<li class="task"><span class="box">');
  return { html, headings };
}

function buildHtml(mdPath) {
  const src = fs.readFileSync(mdPath, "utf8");
  const relPath = rel(mdPath);
  const { html: bodyRaw, headings } = renderMarkdown(src, path.dirname(mdPath));

  // Title block: the first H1 becomes the document title.
  let title = path.parse(mdPath).name;
  let body = bodyRaw;
  const h1 = body.match(/<h1 id="[^"]*">([\s\S]*?)<\/h1>\n?/);
  if (h1) {
    title = h1[1];
    body = body.replace(h1[0], "");
  }
  const plainTitle = title.replace(/<[^>]+>/g, "").replace(/&amp;/g, "&");
  const course = courseFor(relPath);
  const today = new Date().toISOString().slice(0, 10);

  // Contents list for long documents.
  const h2s = headings.filter((h) => h.depth === 2);
  let toc = "";
  if (h2s.length >= 7 && src.split("\n").length > 150) {
    // Headings that carry their own numbers ("1. Programme") get an unnumbered list.
    const numbered = h2s.every((h) => /^\s*(§\s*)?\d/.test(h.html));
    toc = `<nav class="toc"><div class="toc-title">Contents</div><ol${numbered ? ' class="plain"' : ""}>` +
      h2s.map((h) => `<li><a href="#${h.id}">${h.html.replace(/<a [^>]*>|<\/a>/g, "")}</a></li>`).join("") +
      `</ol></nav>`;
  }

  const katexCss = pathToFileURL(path.join(HERE, "node_modules", "katex", "dist", "katex.min.css")).href;
  const styleCss = pathToFileURL(path.join(HERE, "academic.css")).href;
  const base = pathToFileURL(path.dirname(mdPath) + path.sep).href;

  return `<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8">
<title>${esc(plainTitle)}</title>
<base href="${base}">
<link rel="stylesheet" href="${katexCss}">
<link rel="stylesheet" href="${styleCss}">
<style>
@page {
  @top-left  { content: ${cssString(course)}; }
  @top-right { content: ${cssString(plainTitle.length > 70 ? plainTitle.slice(0, 67) + "…" : plainTitle)}; }
  @bottom-left { content: ${cssString(relPath)}; }
}
@page :first { @top-left { content: none; } @top-right { content: none; } }
</style>
</head><body>
<header class="titleblock">
  <div class="kicker">University of Chittagong · B.Sc. (Engg.) CSE · 1st Semester Rebuild</div>
  <div class="course">${esc(course)}</div>
  <h1>${title}</h1>
  <div class="meta">${esc(relPath)} · typeset ${today}</div>
</header>
${toc}
<main>
${body}
</main>
</body></html>`;
}

// ---------- HTML -> PDF ----------
function findEdge() {
  const e = EDGE_CANDIDATES.find((p) => fs.existsSync(p));
  if (!e) throw new Error("Microsoft Edge not found.");
  return e;
}

const sleep = (ms) => Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, ms);

// The msedge.exe launcher returns at once and the print happens in the background,
// so wait until the PDF exists, its size is stable, and Edge has let go of it.
function printPdf(edge, htmlPath, pdfPath, profileDir) {
  const tmpPdf = pdfPath.replace(/\.pdf$/i, ".__printing.pdf");
  fs.rmSync(tmpPdf, { force: true });
  const r = spawnSync(edge, [
    "--headless", "--disable-gpu", "--no-first-run", "--no-default-browser-check",
    `--user-data-dir=${profileDir}`, "--no-pdf-header-footer", "--run-all-compositor-stages-before-draw",
    "--virtual-time-budget=10000", `--print-to-pdf=${tmpPdf}`, pathToFileURL(htmlPath).href,
  ], { encoding: "utf8", timeout: 120000 });
  const deadline = Date.now() + 90000;
  let lastSize = -1;
  while (Date.now() < deadline) {
    sleep(250);
    if (!fs.existsSync(tmpPdf)) continue;
    const size = fs.statSync(tmpPdf).size;
    if (size > 0 && size === lastSize) {
      try { fs.renameSync(tmpPdf, pdfPath); return; } catch { /* still held by Edge */ }
    }
    lastSize = size;
  }
  fs.rmSync(tmpPdf, { force: true });
  throw new Error(`Edge did not produce a PDF within 90 s (launcher exit ${r.status}). ${(r.stderr || "").trim().slice(-400)}`);
}

// ---------- file selection ----------
function studyMarkdownFiles() {
  // Markdown files, plus the day plans (schedule/day-NN.txt), which are written as Markdown-flavoured plain text
  const out = execFileSync("git", ["ls-files", "--cached", "--others", "--exclude-standard", "*.md", "schedule/day-*.txt"], { cwd: ROOT, encoding: "utf8" });
  return out.split(/\r?\n/).filter(Boolean)
    .filter((f) => !EXCLUDE.some((re) => re.test(f)))
    .map((f) => path.join(ROOT, f));
}

function main() {
  const args = process.argv.slice(2);
  const all = args.includes("--all");
  const keepHtml = args.includes("--html");
  const explicit = args.filter((a) => !a.startsWith("--")).map((a) => path.resolve(a));

  let files = explicit.length ? explicit : studyMarkdownFiles();
  if (!explicit.length && !all) {
    files = files.filter((f) => {
      const pdf = f.replace(/\.(md|txt)$/i, ".pdf");
      return !fs.existsSync(pdf) || fs.statSync(pdf).mtimeMs < Math.max(fs.statSync(f).mtimeMs,
        fs.statSync(path.join(HERE, "academic.css")).mtimeMs, fs.statSync(fileURLToPath(import.meta.url)).mtimeMs);
    });
  }
  if (!files.length) { console.log("All PDFs are up to date."); return; }

  const edge = findEdge();
  const work = fs.mkdtempSync(path.join(os.tmpdir(), "md2pdf-"));
  const profile = path.join(work, "profile");
  let ok = 0, failed = 0;
  for (const md of files) {
    const pdf = md.replace(/\.(md|txt)$/i, ".pdf");
    try {
      if (pdf === md) throw new Error("only .md and .txt files can be converted");
      const html = buildHtml(md);
      const mathErrors = (html.match(/class="katex-error"[^>]*title="([^"]*)"/g) || []);
      const htmlPath = keepHtml ? md.replace(/\.(md|txt)$/i, ".html") : path.join(work, path.parse(md).name + ".html");
      fs.writeFileSync(htmlPath, html, "utf8");
      printPdf(edge, htmlPath, pdf, profile);
      ok++;
      console.log(`ok   ${rel(pdf)}` + (mathErrors.length ? `   (${mathErrors.length} maths error(s): ${mathErrors.join("; ").slice(0, 300)})` : ""));
    } catch (e) {
      failed++;
      console.error(`FAIL ${rel(md)}: ${e.message}`);
    }
  }
  try { fs.rmSync(work, { recursive: true, force: true, maxRetries: 20, retryDelay: 250 }); }
  catch { /* Edge may still be closing; the OS temp cleaner removes it later */ }
  console.log(`\n${ok} PDF(s) written${failed ? `, ${failed} failed` : ""}.`);
  if (failed) process.exitCode = 1;
}

main();
