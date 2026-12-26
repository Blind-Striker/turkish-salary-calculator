# Documentation

Date: 2026-12-26

Every fact has one home. Other places link to it.

| Document | Holds |
|---|---|
| `README.md` | How to use the package. Complete without any other page |
| `CHANGELOG.md` | What changed for a user, by version |
| `AGENTS.md` | Rules that hold for every task, and where to read the rest |
| `GLOSSARY.md` | The terms, Turkish and English. No code |
| `docs/VISION.md` | What the library is and when it is done. Only the maintainer changes it |
| `docs/ROADMAP.md` | What is next, what waits, what is known to be wrong |
| `docs/architecture/` | How it works now |
| `docs/engineering/` | How we work now |
| `docs/adr/` | Why it is so |

- Documents are tracked in Git. A document that only one machine has does not exist.
- They describe the present. Finished work leaves the roadmap; history is in Git.
- A change updates the documents it makes untrue, in the same pull request.
- `Date:` is the last change of substance.
- Every C# example in the README is compiled by a test.
- A statement about the law names its source: law and article, communiqué, or issue of the Official Gazette (_Resmî
  Gazete_).
- Do not copy what a file or a command shows. Write down what it cannot show: the reason, the trap, the convention.
- Documents and code are in English. Turkish terms stand beside the English ones in the glossary.
- Plans, reports and hand-overs do not belong here.
