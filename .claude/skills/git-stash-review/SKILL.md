---
name: git-stash-review
description: Review staged git changes against the main branch. Use when the user wants a code review of changes already added with git add and wants feedback before committing.
---

# Staged Changes Review

Review staged changes against `main` and report findings in code-review style.

## Default behavior

- Assume the base branch is `main` unless the repository clearly uses another default branch.
- Review the staged diff, meaning changes currently in the git index after `git add`.
- Prefer findings first: bugs, regressions, missing tests, risky migrations, broken assumptions.
- Keep any summary brief and secondary to the findings.

## Workflow

1. Confirm the repository state and whether staged changes exist.
2. Identify the comparison base branch.
3. Inspect the staged patch and the diff versus the base branch.
4. Review the changed files with a code-review mindset.
5. Report concrete findings with file and line references when possible.

## Commands to prefer

Use `rg` for file discovery and these git commands as the primary inspection flow:

```bash
git status --short
git branch --show-current
git diff --cached --name-status
git diff --cached --stat
git diff --cached
git diff --cached main
```

If `main` does not exist, detect the default branch and use that instead.

## Review guidance

- Focus on correctness first, then maintainability and test coverage.
- Call out risky database, API, auth, concurrency, and state-management changes early.
- Check whether the staged changes add behavior without updating tests, fixtures, or types.
- Look for accidental debug code, dead code, secrets, and noisy formatting-only churn.
- If the staged changes include generated files, prioritize the source changes that produced them.

## Output format

Structure the response like a code review:

1. Findings ordered by severity.
2. Open questions or assumptions.
3. Very short change summary.

If there are no findings, say that explicitly and mention any residual risk or testing gaps.

## Edge cases

- If there are no staged changes, stop and say so clearly.
- If there are both staged and unstaged changes, review only the staged diff and mention that unstaged edits were excluded.
- If `main` has drifted significantly from the branch under review, mention any comparison risk when relevant.
