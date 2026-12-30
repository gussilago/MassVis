# Visual design

Function over decoration. MassVis is an industrial work tool, not a nature-themed dashboard.

- Yellow `#FFC400`: begin or navigate to routine work.
- Black `#111111` and white `#FFFFFF`: structure, title banners, high-contrast type.
- Green `#39E600`: affirmative completion, confirmed save and successful actions only.
- Amber `#D98700`: attention or measurement requirement.
- Red `#C21A22` with white text: deviation reporting and errors.
- Neutral grey: disabled or unavailable actions. No blue accent palette.

Driver and sampler views use uppercase labels and task information, large controls, square or cut-corner shapes, dense black heading banners and text-first monochrome symbols. User-entered text is not transformed. Do not rely on colour alone to communicate meaning.

Administrative views retain the same palette and geometry with quieter density and normal-case text. Do not add ornamental illustrations or cute icons. Use straightforward field-tested pictograms.

Green completion controls are currently deliberately disabled on unimplemented operational forms. This document describes the visual convention, not a claim that the workflows are operational.

## Mobile navigation

Use one responsive interface for mobile browsers and devices, rather than user-agent detection or separate Android/iOS applications. After selecting a role (and later after authentication), mobile pages share a black top banner and a persistent control strip: BACK, FORWARD and MENU. Menu entries remain limited to the actor's permitted features; the navigation controls never grant permissions or complete an operational action. Disabled history directions are shown in grey. The browser's previous/next actions are scoped to a marked in-app history trail; no page content or personal information is retained for navigation. Desktop keeps the sidebar and the same underlying routes. If JavaScript is disabled, mobile navigation links remain available and the browser's own history controls still work.
