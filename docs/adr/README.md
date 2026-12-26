# Architecture decision records

Date: 2026-12-26

Each file records one decision: `NNNN-slug.md`, numbered in order. The folder is the index.

Write one only when all three hold:

1. **Hard to reverse:** changing it later costs something real.
2. **Surprising:** a reader would ask why it is so.
3. **A trade-off:** there was another good way, and one was chosen for a reason.

Anything else belongs in `docs/architecture/` or `docs/engineering/`.

    # {Short title of the decision}

    Date: YYYY-MM-DD

    {One to three sentences: context, decision, why.}

Add _Considered options_, _Consequences_ or a superseded status only when they help the reader. When a decision changes,
update the current rule and either revise its record or supersede it with a new one.
