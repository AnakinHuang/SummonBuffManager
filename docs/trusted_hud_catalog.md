# Trusted HUD hook catalog — verified partial snapshot

Maintainer requested all Steam Developer's Choice mods plus Lights And Shadows. On 2026-12-07 the exact filtered browse URL could not be retrieved; the accessible Steam Workshop home page snapshots displayed eight distinct featured entries. The catalog includes only these verified items, the explicit Lights And Shadows item and the three prior reviewed Mod identities. It is not a complete current category inventory. Source snapshots may predate today. Developer's Choice is a quality feature, not a guarantee of HUD compatibility.

| Display name | Stable identity | Provenance |
| --- | --- | --- |
| Quality of Terraria | ImproveGame | Previously reviewed loaded assembly |
| High FPS Support | HighFPSSupport | Previously reviewed loaded assembly |
| Zenith Armor | ZenithArmor | Previously reviewed loaded assembly |
| Better Blending | 2816941454 | Steam featured snapshot |
| Better Zoom | 2562953970 | Steam featured snapshot |
| Cheat Sheet | 2563784437 | Steam featured snapshot |
| Fancy Lighting | 2822950837 | Steam featured snapshot |
| HP Awareness | 2564503881 | Steam featured snapshot |
| Liquid Slopes Patch | 3567964103 | Steam featured snapshot; description notes deprecated since Stable 2025.09 |
| Player Swap | 2806899404 | Steam featured snapshot |
| Wikithis | 2832487441 | Steam featured snapshot |
| Lights And Shadows | 2670628346 | Maintainer explicit link |

Sources:
- https://steamcommunity.com/app/1281930/workshop/
- https://steamcommunity.com/app/1281930/workshop/?l=english&language=czech
- https://steamcommunity.com/workshop/browse/?appid=1281930&section=readytouseitems&requiredtags%5B%5D=Developer%27s+Choice (unavailable during audit)
- https://steamcommunity.com/sharedfiles/filedetails/?id=2670628346
- Each numeric ID above resolves via https://steamcommunity.com/sharedfiles/filedetails/?id=ID.

Runtime source of truth: NativeCompactPolicy.TrustedCatalog. The same string supplies TooltipArgs and exact catalog lookup. When the complete category inventory is obtained, update the catalog and pure tests/source provenance together. Never automatically trust new remote tags or infer internal names from display names. Local Workshop IDs are resolved from tML's reviewed WorkshopHelper.GetPublishIdLocal metadata API (internal reflection, fail closed); direct reviewed Mod names remain supported. Only audited outer target admission is widened, not arbitrary drawing callbacks. Verify on the target runtime; no blanket compatibility guarantee.
