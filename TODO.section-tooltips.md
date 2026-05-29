# Section Description Tooltips

## Purpose

Several screens currently use inline descriptive text blocks above the working area. They are useful for onboarding, but they also consume vertical space and push operational controls lower on the screen.

## Deferred UI refinement

Adopt a shared section-help pattern:

- Keep the section title visible.
- Move descriptive guidance into a hover/focus tooltip or compact help affordance.
- Preserve accessibility for keyboard users and screen readers.

## Screens to review later

- Import workspaces
- Transaction workspaces
- Processing workspaces
- Reconciliation / confirm / revoke workspaces
- Setup screens with large intro copy

## Notes

- `Setup -> Master Screen Mapping` is the first screen where this pattern was applied.
- Do not bulk-apply yet; revisit after we settle a shared tooltip/help component and role-based behavior.
