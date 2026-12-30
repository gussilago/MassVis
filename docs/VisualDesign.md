# Visual design

Function over decoration. MassVis is an industrial work tool, not a nature-themed dashboard.

- Yellow `#FFC400`: begin or navigate to routine work.
- Black `#111111` and white `#FFFFFF`: structure, title banners, high-contrast type.
- Green `#34AD50`: readable, less fluorescent; affirmative completion, confirmed save and successful actions only.
- Amber `#D98700`: attention or measurement requirement.
- Red `#C21A22` with white text: deviation reporting and errors.
- Neutral grey: disabled or unavailable actions. No blue accent palette.

Driver and sampler views use uppercase labels and task information, large controls, square or cut-corner shapes, dense black heading banners and text-first monochrome symbols. User-entered text is not transformed. Do not rely on colour alone to communicate meaning.

Administrative views retain the same palette and geometry with quieter density and normal-case text. Do not add ornamental illustrations or cute icons. Use straightforward field-tested pictograms.

Green completion controls are currently deliberately disabled on unimplemented operational forms. This document describes the visual convention, not a claim that the workflows are operational.

## Mobile navigation

Use one responsive interface for mobile browsers and devices, rather than user-agent detection or separate Android/iOS applications. After selecting a role (and later after authentication), mobile pages share a black top banner and a persistent control strip: BACK, FORWARD and MENU. Menu entries remain limited to the actor's permitted features; the navigation controls never grant permissions or complete an operational action. Disabled history directions are shown in grey. The browser's previous/next actions are scoped to a marked in-app history trail; no page content or personal information is retained for navigation. Desktop keeps the sidebar and the same underlying routes. If JavaScript is disabled, mobile navigation links remain available and the browser's own history controls still work.


## Personal accessibility and desktop structure

All authenticated roles, including administrators and facility managers, have the same responsive navigation and mobile access to their permitted workspaces. Mobile field actions remain large, labelled and square/cut-cornered. Desktop uses an edge-aligned sidebar, full-width navigation rows, left-attached heading bands, and a quieter active-state treatment. Inspired by clear, grouped university and industrial navigation patterns, not copied from any external site's visual identity.

The personal settings page is independent of administrator feature configuration. The preview stores preferences by demo actor in memory until restart. A future identity/database integration must persist them per actual user. An audited settings change does not record the preference values themselves; an event may snapshot the eligible minority-language working context for bilingual rendering. Standard colours use explicit labels and symbols; optional high contrast removes red/green status dependence, using black/white and distinct borders. No forced colour override is applied against operating-system forced-colour mode. Test actual contrast, monochrome readability and mobile touch usability with drivers, samplers and administrators before release.

## Localization and language policy

Keep interface text in ASP.NET Core localization resources, separate from domain entities, material classifications, measurement values and audit identifiers. Swedish is the default and resource fallback. Finnish has draft translations for shared navigation, overview, personal settings, first driver/sampler pages and the audit action/target/outcome labels. English and Polish are driver-only drafts for shared navigation as seen by drivers, driver overview, personal settings and first driver page. Administrative and sampler texts are not translated into these extra languages. Other operation pages are explicitly marked as Swedish pending translation. No unreviewed translation may be relied upon for production instructions, particularly measurement and deviation workflows. Language switching does not change authorizations; Swedish number and unit conventions remain the baseline until client review.

The nationwide minority-language catalogue includes Finnish, Meänkieli, Yiddish, Romani Chib and Sámi (initial North, Lule and South variants; additional varieties to agree with the municipality and language specialists). Swedish and the national minority languages are available as a policy for every role, including all administrative workspaces. Additional working languages are strictly limited to the Driver role: English, Polish, Romanian, Somali, Arabic, German, French, Spanish and Russian. The latter seven are planned, not selectable in the preview. Driver-only translations must cover only the driver workspace and shared controls available to drivers. The server validates the role on preference retrieval and save, so changing role or submitting a crafted request cannot activate a driver-only language for an administrator, sampler, facility manager or report viewer. Enable a language only after its translations and fonts/layout are reviewed; Arabic and Yiddish need right-to-left layout tests before enablement. Never infer language from nationality or role.

Karlskoga is part of the Finnish administrative area. Swedish law (2009:724), in particular sections 8–12, provides specific minority-language rights in contacts with authorities; whether a particular internal operational application is subject to a full translation obligation must be confirmed with the municipality. Including all five national minority languages is a project accessibility goal; Finnish has priority. The final supported variants, legal scope and translation ownership must be agreed with the client.

### Administrative bilingual records, reports and audit

Swedish is always the primary administrative language for records, exports, registers, PDFs and the audit trail. When a user performs administrative work in an enabled minority language, the corresponding output contains Swedish first and that minority language second. Swedish-only work produces one Swedish rendition. A driver-only language never becomes an administrative output language, even when a driver uses it.

Store one canonical structured record or audit event, not duplicate transactions, and snapshot the eligible secondary language at the time of the action or report request. Render both languages against the same identifiers, quantities, units, timestamps and facts. For audit, the viewer's current interface preference must not overwrite an event's original language context. Preserve original free-text entries and machine identifiers; if translated wording is required, retain the original and a reviewed translation. Do not silently substitute or invent wording. For reproducible final PDFs and official exports, retain the approved translated wording or the translation version used. Audit labels currently render Swedish with a draft Finnish secondary line where applicable; full bilingual forms, registers, PDF generation and approved translation coverage are future implementation work.

Official references:
- Karlskoga municipality: https://www.karlskoga.se/kommun--politik/nationella-minoriteter.html
- Act (2009:724): https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/lag-2009724-om-nationella-minoriteter-och_sfs-2009-724/
- Minoritet.se: https://www.minoritet.se/fragor-och-svar-om-minoritetslagen
