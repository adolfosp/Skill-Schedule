# Brand

Visual identity of Skill Schedule. Use these assets and colors in the README, the front end and any other material.

## Logo

| Asset | File | Use |
|---|---|---|
| Mark (square, graphite background) | [`assets/branding/logo-mark.png`](../../assets/branding/logo-mark.png) | App icon, favicon source, avatar, GitHub social preview. |
| Banner (mark and name, graphite background) | [`assets/branding/logo-banner.png`](../../assets/branding/logo-banner.png) | README header, documentation and presentations. |

The mark is an "S" made of two connected nodes: amber on top, orange on the bottom. It suggests a path between points, like a routine and a distributed system.

## Colors

| Color | Hexadecimal | Use |
|---|---|---|
| Orange | `#FF650F` | Primary accent: main actions, highlights, progress. |
| Amber | `#FFB51B` | Secondary accent: gradients with orange, badges, warnings. |
| Graphite | `#202124` | Dark backgrounds and primary text on light backgrounds. |
| White | `#FFFFFF` | Text on graphite and light backgrounds. |

Guidelines:

- Keep the dark theme as the reference. The logo files have a graphite background.
- Use orange and amber as accents, not as large background areas.
- White text on graphite has strong contrast. Check the contrast before placing text on orange or amber (use graphite text there).
- When the Angular front end starts, define these colors once as design tokens (CSS variables) and reuse them. See [ADR 0006](../adr/0006-angular-frontend.md) and [ui-reference.md](ui-reference.md).
