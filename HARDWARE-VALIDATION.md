# Hardware panel validation — 1.2.0-beta.1, 2026-10-21

- Built main widget and separate sensor helper with the installed .NET Framework compiler.
- Existing learning, history, standby, v2, language and self-test commands returned 0. The v2 suite reports 72 behavioral checks.
- Hardware suite: 24 checks passed, including package vs subdomain selection, NaN/infinity/negative rejection, invalid zero CPU suppression, culture-independent protocol, missing-value preservation, closed-panel construction with no helper, helper start/stop, and no LibreHardwareMonitor assembly in the main process.
- Real non-elevated helper returned two frames on this laptop. NVIDIA RTX 5060 Laptop GPU package readings were approximately 17–20 W at that moment. Integrated Radeon 860M returned no supported power reading. AMD Ryzen AI 7 350 package reported zero; final code rejects it as unavailable. These are hardware-supplied readings, not independently calibrated measurements.
- Helper accepted STOP and exited gracefully within two seconds. The UI lifecycle test confirms helper exit after closing, with a forced-stop fallback for stalled calls. Screen-off/hide integration is wired to existing notifications; physical lid-close/resume on this feature still needs manual field testing.
- Turkish and English main-window and sensor-panel PNG previews generated. Preview values are explicitly sample data, not measurements.
- No elevation or driver installation was performed. Cross-vendor CPU support with PawnIO, elevated mode, GPU sleeping behavior and long-session resource usage remain field-test items. Sensor reads can wake a GPU; no claim of zero overhead while the panel is open.
- Tests use isolated data paths and do not read/write the user's learning profile.

## beta.2 follow-up
Real elevated diagnostic confirmed PawnIO 2.2.0.0 and CPU package readings around 29.5 and 17 W. AMD integrated GPU exposes GPU Core power (1–2 W during this diagnostic), now accepted as a labelled partial reading below package sensors in priority. Standard-user reads gave invalid zero CPU power. Tests: 24 hardware checks, language, self-test, v2 passed. Turkish AC-idle preview inspected. No driver installed. The diagnostic did not access the learning profile.

## beta.3 refresh check
Hardware helper frame intervals measured 1073, 1093 and 1073 ms. Graceful STOP succeeded. All 24 hardware checks and language checks passed. Only the optional hardware cadence changed; battery smoothing remains five seconds.

## beta.4 other components
26 hardware checks passed, including RAM/storage protocol round trips. Language test passed. Expanded Turkish preview inspected. Current pinned library storage/memory readers have no direct Power sensors; CPU Memory can expose a memory-domain reading on supported CPUs. No display power reader exists. Standard-user helper probe completed without failing existing CPU/GPU reads. Unsupported devices are shown explicitly; no whole-device watt claims are inferred.
