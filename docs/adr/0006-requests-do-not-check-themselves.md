# A request has no Validate method

Date: 2026-01-28

Only some rules can be checked without the parameters of the year: a salary below zero, more than 30 days. Whether a
setting applies needs the year and the employee type. A `request.Validate()` would answer "fine" for a request that
`Calculate` then refuses. So requests are plain data, and the calculator, which has the whole context, is the only place
that judges them.
