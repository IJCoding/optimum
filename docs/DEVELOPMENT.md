# Development workflow

Unity 6.3 LTS; UI Toolkit. Main is the tested integration branch.

1. Select one open issue from roadmap #1 in milestone order.
2. Agree scope and acceptance criteria; discuss major design decisions before implementation.
3. Branch from main (e.g. issue-5-case-data). Use descriptive commits referencing the issue.
4. Keep changes focused; commit Unity assets and their .meta files together. Never commit Library, Temp or local user settings.
5. Test locally in Unity: compilation, Console, relevant interactions and regression checks. Record results and known limitations in the issue.
6. Review changes, merge to main, verify repository contents, then close completed issues. Do not claim tests that were not run.

No deadlines or duration estimates. New ideas go into the backlog. Keep gameplay logic separate from UI; use UXML, USS and C# with authored data (ScriptableObjects where useful). Avoid external AI services and unnecessary dependencies. Prefer small playable increments over speculative infrastructure.

Current foundation: Prototype.unity and UI Toolkit system-check interaction. Next gameplay task: #5, prisoner case data and display.
