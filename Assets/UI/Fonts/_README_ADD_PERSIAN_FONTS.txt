Place owner-supplied Persian (Farsi) font files here.

- Accepted formats: .ttf and .otf
- The font is NOT bundled with this foundation (per project rules).
- After adding a font:
  1. Open the Unity Editor and let it import the new asset.
  2. Create a TextMeshPro font asset: Window > TextMeshPro > Font Asset
     Creator, then save it under this folder (e.g. PersianFont.asset).
  3. Assign it to UIManager.persianFont and to all TMP Text objects so
     Persian text renders correctly.
- Keep the default font size/padding tuned for Persian glyphs (they are
  wider than Latin glyphs); adjust per panel as needed.
