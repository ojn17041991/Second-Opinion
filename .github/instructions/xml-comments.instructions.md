---
applyTo: '**/*.cs'
---

# XML comments

- Add XML documentation to each new class, method, and property.
- Keep `<summary>` concise and focused on purpose or contract. Describe behavior at a high level, not implementation details, so it remains accurate if the implementation changes.
- Document applicable parameters with `<param>`, generic parameters with `<typeparam>`, non-void results with `<returns>`, and meaningful caller-relevant exceptions with `<exception>`. Use `<value>` when a property's value needs clarification.
- Use only the XML tags specified in these instructions; do not include other tags.
- For overrides and interface or base implementations, use `<inheritdoc />` rather than duplicating inherited documentation. Add implementation-specific details only when they clarify a meaningful difference.
- When modifying existing code, add or update XML comments on declarations you touch if comments are missing or do not meet these requirements.
- Keep comments accurate and succinct; don’t repeat the signature or obvious details.