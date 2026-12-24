# Portfolio production agent notes

Use the [2026-12-24 network handoff](NETWORK_HANDOFF.md) for the live design root and the portfolio share check before editing.

Updated 2026-11-15 after the first portfolio export. Read this file together with `PORTFOLIO_PRODUCTION_HANDOFF.md` for the original brief and `PORTFOLIO_NEXT_HANDOFF.md` before making a later version.

## Current deliverable

- Reader entry: `ForDesignPortfolio/README.md`.
- PDF: `ForDesignPortfolio/TheLanternKeeper_Portfolio_2026-11-15_v1.pdf`.
- Editable native layout and IDML, links, fonts/licences, media, source snapshots and validation: `ForDesignPortfolio/Source/TheLanternKeeper_Portfolio_2026-11-15_v1/`.
- Page previews: `ForDesignPortfolio/Previews/TheLanternKeeper_Portfolio_2026-11-15_v1/`.
- Production record: `ForAgent/PORTFOLIO_PRODUCTION_STATUS.md`.

## Editing workflow

The v1 was made in DesignCraft using its headless layout API. It contains five A3 landscape pages, Cinzel and EB Garamond from the supplied OFL font files, and Courier New for code. The original export used DesignCraft. There is no INDD file.

On 2026-12-25 MRTX verified a DesignCraft save and reopen on RTX. Prefer the native source. For interchange, use `TheLanternKeeper_Portfolio_RTX-linked.idml` and review the [InDesign font and navigation findings](PORTFOLIO_NEXT_HANDOFF.md) before export.

For edits, first duplicate the version directory and export a new version. Keep image references inside its `Links/` folder. `asset_manifest.json` records original shared paths, dimensions, and hashes. Use the bundled `Document Fonts/` and keep the accompanying licence files. Courier New is a locally installed Windows font and is not redistributed as a font file.

After edits, export a fresh PDF and individual PNG previews. Check page count and dimensions, hyperlinks, missing assets/fonts, overset text, and every rendered page. Update `export_validation.json`, the reader README if page content changes, and `PORTFOLIO_PRODUCTION_STATUS.md`. Never claim an executable or web build passed based only on Unity source or an Editor recording.

## Fact and attribution rules

- Keep the implemented Demo distinct from the full seven-day story concept. The harbour shown in B5 is a storyboard image, not a playable map.
- Preserve labels that distinguish character source art, storyboard illustration, environment art, menu mockups, and gameplay captures.
- Do not infer individual student credit, course, or name. Add those only from confirmed information.
- Do not invent research, playtest results, ratings, release links, or build verification.
- Current Home art is the approved background. Use current evidence and avoid superseded 13 November screenshots for the present/memory comparison.
- Do not modify source PSD/PSB or game art while preparing page assets. Make page-specific crops as separate package files.
- The source excerpt snapshots are read-only references; check the current Unity scripts before revising code descriptions.

## Tool fit

Use DesignCraft as the primary editor and deliver the PDF. Use Photoshop for raster cleanup and VectorCraft for vector assets when needed. Start InDesign adaptation only for an explicit Adobe editing or INDD delivery request. No separate repair task is open.

The first archived v1 package (`b05ef7d`) already had 25 page links and one recording link in the native file and PDF, with none in IDML. The RTX fix restored 20 external image paths. It did not restore navigation. The packaged EB Garamond file and the requested Regular name were unchanged. The cause of the InDesign 2024 font warning remains unconfirmed.

For any new interchange export, check image paths, fonts, page layout and interactive targets independently in the receiving application. Compare against the original PDF, save a copy, close and reopen it, then record the application version and any untested items in [production status](PORTFOLIO_PRODUCTION_STATUS.md).
