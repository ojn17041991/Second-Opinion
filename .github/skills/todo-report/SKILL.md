---
name: todo-report
description: Find TODO and OJN comments in the repository and report them briefly.
disable-model-invocation: true
---

# TODO and OJN report

OJN is the user's initials and is used synonymously with TODO, so both count as task markers.

1. Search the repository for comment markers that match `TODO` or `OJN` (case-insensitive). Match them as whole words in comments, such as `// TODO:`, `// OJN:`, or `/* TODO */`.
2. Ignore build and dependency output, including `bin`, `obj`, `node_modules`, and `.git`.
3. If the user supplies a scope, such as a service, directory, or file, search only that scope. Otherwise search the whole repository.
4. Do not change any files.
5. Report the results briefly:
   - Give the total count, then list each match with its file link, line number, and comment text.
   - Use Markdown links for files, following the file link rules in the session instructions.
   - If there are no matches, say so in one line.
