# PPT Master Compatibility

## Upstream Contract

- Release: `v8.2.0`
- Repository: `hugohe3/ppt-master`
- Runtime: Python 3.10–3.14 (upstream caps support at 3.14)
- Installation may require `pip install -r requirements.txt`
- The workflow requires an agent that can read/write files, execute commands, and sustain multi-turn conversation

The team must validate the selected PPT Master release on the supported Windows, WSL, Ubuntu, or macOS environment before treating it as a standard workflow.

## Installation Checks

1. Confirm Python 3.10–3.14 and pip are available (`python --version`).
2. Confirm the selected Skill directory contains `SKILL.md`, `scripts/project_manager.py`, and `requirements.txt`.
3. Confirm the Skill frontmatter reports `metadata.version: 8.2.0`.
4. Install and verify `requirements.txt`; at minimum `python-pptx`, `PyYAML`, `Pillow`, and `lxml` must import.
5. Run `python scripts/project_manager.py init smoke --format ppt169` from a scratch folder and confirm the project is created under that folder (not inside the Skill directory).
6. Run `python scripts/project_manager.py scaffold-spec|scaffold-lock` on the new project, then `python scripts/svg_to_pptx.py --help` and `python scripts/source_to_md.py --help` to confirm the main entry points load.
7. Run a small non-sensitive PPTX smoke test or inspect the upstream deterministic example workflow. A scaffolded project fails `validate` until its `[fill]` placeholders are replaced; that is expected.
8. If using the bundled FII 2026 decks, copy the required language workspace (`fii_2026_zh_tw`, `fii_2026_zh_cn`, or `fii_2026_en`) from `packs/ppt-master/decks/` into the installed Skill's `templates/decks/` or `templates/local/decks/`, then confirm the copied IDs appear in the merged `decks_index.json`. `decks/_Archive/` holds the retired bright/dark workspaces and is not registered.
9. Do not store provider API keys or `.env` secrets in the Extension Packs repository.

## Behaviour Changes Since 6.6.0

- **Project location (6.7.2):** Skill-only installations create projects in the working folder instead of `.agents/projects/` or the plugin cache.
- **Personal templates (6.10.0):** Create Template writes to the Git-ignored `templates/local/<kind>/` layer; `update_repo.py` migrates older personal entries before `git pull --ff-only`.
- **Image backends:** OpenAI defaults to `gpt-image-2.6-sunburst`; Volcengine supports Seedream 5.0 and defaults to the Ark gateway. Both require provider credentials and are environment-specific.
- **Image to PPTX (6.9.0+):** OCR text evidence, text-removed bases, and checked image layers use `image_ocr.py` / `image_layers.py`; a vision host or `image_gen.py --reference-image` backend is required.
- **Edit Native round trip:** Office Math, icon fills, speaker-notes lines such as `#1 ...`, and non-UTF-8 source decoding received targeted fixes; re-verify existing custom workflows that depend on them.
- **Workflow rebuild (v8.0):** Quick Mode is the default one-pass authoring route (planning and slide authoring unified; standalone Quick Mode planning bundles removed). Guided Mode is constraint-first (`Unrestricted` by default). New/renamed entry points include `svg_slide.py`, `project_manager.py quick-verify`, `inspect-reference`, and `svg_to_pptx.py --draft` / `--publish-draft`. `design_spec.md` is the single Guided Mode source compiled by `compile-lock`.
- **Composition studies and local layers (v8.1):** `templates/compositions/` study catalogs ship with the Skill; personal additions go under Git-ignored `templates/local/compositions/`. Keep all of `templates/local/` across upgrades (team FII decks live in `templates/local/decks/`).
- **Two-route streamlining and stricter checks (v8.2):** `edit-native-pptx` is a lightweight Quick-first profile; Quick Mode warns/vetoes when an installed layout/deck workspace exports flat instead of structured; template quality checks now warn when a font stack lists redundant same-script fallback faces. The FII `zh_tw`/`zh_cn` prototype stacks were changed to `"Microsoft JhengHei", Arial, sans-serif` and `"Microsoft YaHei", Arial, sans-serif` (one CJK + one Latin face) so all three FII decks pass 4/4 again.
- **Custom export patch:** upstream v8.2.0 still has no total-slides field. The team page-total export patch must be re-applied to `scripts/svg_to_pptx/pptx_package/builder.py` after replacing the Skill (`patches/page-total-export.md`), or run `sync_page_totals.py` on exported decks.

## Verified on Host (Windows 10 LTSC 2021, 2026-12-26)

- Installed the skill-only `v8.2.0` package from `ppt-master-skill-v8.2.0.zip` (SHA-256 `7b46498a…f3d`, matches GitHub release digest); `SKILL.md` reports `metadata.version: "8.2.0"`. Existing `templates/local/decks/` (team FII decks) was preserved; upstream decks now include `grant_defense`.
- `python -m pip install -r requirements.txt` succeeded on the host's **Python 3.15.3** (`python-pptx 1.0.2`, `PyYAML 6.0.5`, `Pillow 13.0.0`, `lxml 6.2.1`, `numpy 2.5.5`, `PyMuPDF 1.28.2`, etc.). This is **outside upstream's documented Python 3.10–3.14 range**; it is a host validation note, not a change to the upstream runtime contract.
- `project_manager.py init smoke --format ppt169` created `projects/smoke_ppt169_20261226` under the scratch working folder (not inside the Skill); `scaffold-spec` and `scaffold-lock` succeeded; `svg_to_pptx.py --help` and `source_to_md.py --help` exit 0.
- FII template check (`svg_quality_checker.py <deck>/templates --template-mode --canonical-authoring --format ppt169`) after the font-stack fix: `zh_tw` 4/4 fully passed, `zh_cn` 4/4 fully passed, `en` 4/4 fully passed; 0 errors.
- Page-total patch re-applied to `builder.py`; export test on a 4-slide demo project (total marker changed to `/N`) logged `Page totals: synced 1 part(s) to /4`, saved 4 slides, and the layout `layout-page-total` text was `/4`.
- `sync_page_totals.py` copied into `scripts/`: dry-run reported `would update 0 ... and aligned 1 slide-number placeholder(s) ... to /4`; normal run aligned 1 placeholder; second dry-run reported 0 updates / 0 alignments (idempotent).

## Boundaries

- PPT Master can use model APIs and optional image/search providers; provider credentials are environment-specific.
- Output quality depends on the selected model and source material.
- The full Git clone, release ZIP, and Skill-only installation paths have different available examples and update behavior.
- The Pack only documents installation; it does not automatically download Python packages or modify provider configuration.
