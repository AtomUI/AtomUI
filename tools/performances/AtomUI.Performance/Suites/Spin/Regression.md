# Spin regression matrix

Run `AtomUI.Performance --verify-spin-states` for the control checks and `AtomUI.Performance --suite spin --count 60` for the six creation and layout scenarios.

## Control checks

- Idle, starting, stopping and restarting reuse the static mask, indicator and tip.
- The standalone indicator aligns to the top left. The embedded indicator centers above its tip.
- The four dots use the active Spin primary brush. Scoped resources, local brushes and clearing each override update every dot.
- A template alone keeps the dots visible. An icon switches to the custom presenter and follows the preset size on dimensions without a local value.
- Window frames advance the composition angle. Zero duration, a hidden ancestor and detach stop rotation. Positive duration and restored visibility resume it.

## Gallery and lifecycle acceptance

- Compare the four sizes and three custom icons under Ant Design, PrimeNG and Shadcn. Change appearance and density on the same controls.
- Toggle embedded loading twice. Check both opacity and blur, blocked pointer input while loading, restored input afterwards, and centered tips.
- Compare consecutive native frames for rotation and dot fading. Include PrimeNG Nora and the loading indicator with UI transitions off.
- Check template replacement, empty templates, detach and reattach. Verify that each successful custom start has one matching stop, including changes made inside a callback.
- Apply generated part styles to both indicator implementations. Check icon reuse and binding updates after replacement.
- Navigate away and check that old pages can be collected.
