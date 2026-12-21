# Contributing to AtomUI

English · [简体中文](CONTRIBUTING.zh-CN.md)

You can help by reproducing a bug, improving a Gallery example, correcting the docs or contributing code.
Issues and pull requests are welcome in English or Chinese.

## Where to start

| What you want to do | First step |
| --- | --- |
| Ask how to use a control | Ask in [Discussions](https://github.com/AtomUI/AtomUI/discussions). A short AXAML snippet often helps. |
| Report a suspected vulnerability | Follow the [security policy](SECURITY.md) to contact maintainers privately. Keep details out of public issues and PRs. |
| Report a bug or regression | [Search open and closed issues](https://github.com/AtomUI/AtomUI/issues?q=is%3Aissue). Add evidence to a matching issue or [file a bug report](https://github.com/AtomUI/AtomUI/issues/new?template=bug_report.yml). |
| Suggest a feature | [Describe your use case](https://github.com/AtomUI/AtomUI/issues/new?template=feature_request.yml), the current workaround and the behavior you want. |
| Improve the docs | Start with the [documentation index](docs/overview.md). For a small correction, you can edit the page and open a PR directly. |

## Run the desktop Gallery

For code changes, start from **`release/6.0`**, the development branch and usual PR target.
If you contribute from a fork, make sure it is up to date with that branch.

Use a stable .NET SDK compatible with [global.json](global.json) (10.0.300 or later), the .NET 10 runtime
and Python 3.9 or later for the verification scripts. Run commands from the repository root.

```bash
dotnet run --project controlgallery/AtomUIGallery.Desktop/AtomUIGallery.Desktop.csproj
```

In an IDE, open `AtomUI.slnx` and select `AtomUIGallery.Desktop` as the startup project.
To trace a control from the UI to its implementation, try the [DatePicker example](controlgallery/AtomUIGallery/ShowCases/DataEntry/DatePicker/Views/DatePickerShowCase.axaml),
its [control class](src/AtomUI.Desktop.Controls/DatePicker/DatePicker.cs) and its [theme](src/AtomUI.Desktop.Controls/DatePicker/Themes/DatePickerTheme.axaml).

## Bug fixes

1. **Reproduce the original report.** Record the AtomUI, Avalonia and .NET versions, platform, initial state and steps.
   Include a minimal project or a Gallery example when possible. Remove private data from logs and screenshots.
2. **Show the failure before editing.** Use an existing test or a temporary reproduction that fails for the reported reason.
   If automation is infeasible, explain why and record repeatable manual steps and the result.
3. **Fix the cause and repeat the same steps.** For a UI bug, verify both appearance and interaction.
   For example, if a list stops scrolling inside a popup, keep the height limit and enough items to overflow.
   Check the scrollbar, scrolling inside the list and what happens at the boundary.

## Features and new controls

Before implementing a feature, discuss it with maintainers in a new or existing issue.
Show how an application would use it, what existing controls already support and what should happen by default.
For an interaction, describe the outcome when the user completes or cancels it.

For a new control, consider keyboard navigation, focus, accessibility, localization and theme changes.
Follow the [control guidelines](docs/engineering/development/control-development-guidelines.md).
Update the [control documentation](docs/engineering/contributing/control-documentation-guidelines.md) and
add a [Gallery example](docs/gallery/authoring/gallery-showcase-design-pattern.md) using `ShowCasePanel` and
`ShowCaseItem`. Set `IsOccupyEntireRow="True"` for a full-width example.

## Verify your changes

Compare the behavior before and after the change. Use temporary tests for individual control behavior and Gallery examples.
Remove those tests and their supporting files before the final module check. Permanent unit tests cover shared framework
contracts. Long-lived resource release scenarios belong in the [resource lifecycle suite](docs/engineering/development/resource-lifecycle-testing.md).
See the [test and acceptance guidelines](docs/engineering/development/test-value-and-lifecycle.md) for what to retain and report.

For example, to check a DatePicker change, preview the plan and then run the selected checks.
Replace the path with the module you changed. Repeat `--path` for additional affected modules.

```bash
python3 scripts/verification/test.py plan --scope iterate --path src/AtomUI.Desktop.Controls/DatePicker
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/DatePicker
```

Check the report for coverage gaps and any [additional verification](docs/engineering/workflows/affected-verification.md).
For example, a change to registration or dynamic access may need a [trimmed or NativeAOT build](docs/engineering/development/aot-programming-guidelines.md).
For documentation edits, preview the Markdown and follow the changed links.

## Code style and compatibility

- Follow [`.editorconfig`](.editorconfig) and the [code style guide](docs/engineering/development/code-style-guidelines.md).
  Always use braces for C# control flow. Start AtomUI-owned Boolean properties with `Is`.
- Use `On` for overridable callbacks, `Notify` for notifications to another object and `Handle` for private event handlers.
  Document public APIs in English using [XML comments](docs/engineering/development/code-comment-guidelines.md).
- Use an AXAML `ControlTheme` when it can express a style or template binding with the same behavior and performance.
  Declare `Transitions` in style setters.
- Preserve public and protected APIs, AXAML usage, theme keys and observable behavior. If a change would break
  existing applications, get agreement from maintainers first. Explain the impact, migration steps and replacements
  for deprecated APIs in the PR.

## Submit a pull request

Keep each PR focused. Use a descriptive commit message such as `fix(DatePicker): restore focus when the popup closes`.
Leave unrelated formatting changes out of the diff.
After staging only the files you intend to submit, check the staged changes.

```bash
git diff --cached --check
python3 scripts/verification/test.py audit --staged
```

Open the PR against `release/6.0`. The [PR template](.github/PULL_REQUEST_TEMPLATE.md) is filled in automatically.
Remove sections that don't apply. Describe the change, what you ran, the results, any untested areas and where
you would like reviewers to focus. For UI changes, before and after images can help.
Use `Fixes #123` for each issue the PR resolves and `Refs #456` for related issues that should stay open.

If you use AI assistance, review the full diff and PR description, verify the results yourself and respond to review
questions. Point coding agents to the [repository instructions](AGENTS.md).

## Code of conduct

Please follow the [AtomUI Code of Conduct](CODE_OF_CONDUCT.md) in issues, discussions and reviews.
