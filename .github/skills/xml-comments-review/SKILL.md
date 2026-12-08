---
name: xml-comments-review
description: Review and update XML comments for a specified C# scope.
disable-model-invocation: true
---

# XML comment review

1. Use the scope supplied with the invocation. It may be a service, directory, file, class, or member. If it is missing or ambiguous, ask for clarification; do not default to reviewing the entire repository.
2. Read and follow the [XML comment instructions](../../instructions/xml-comments.instructions.md).
3. Review the C# declarations in scope, including existing comments, and update comments that are missing or do not meet the instructions. Exclude generated files and build output such as `bin` and `obj` unless explicitly requested.
4. Limit changes to XML comments. Do not change implementation behavior or expand the requested scope.
5. Review the diff and report the scope checked, files updated, and any exclusions or unresolved issues. Do not claim to have checked files or requirements you could not verify.