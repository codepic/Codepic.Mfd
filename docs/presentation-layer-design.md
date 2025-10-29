# 📘 Presentation Layer Design Document  
**Project**: Codepic Star Citizen MFD  
**Module**: Presentation / Styling System  
**Author**: Copilot (drafted for Jani)  
**Last Updated**: June 30, 2025

---

## 1. Overview

The **presentation layer** is responsible for the visual and layout styling of the Multi-Function Display (MFD) user interface. It defines how components look, align, and respond to varying screen sizes and configurations.

This document outlines the rationale, tooling, layout approach, and UI language behind the system. The primary styling engine is **Tailwind CSS** with a full custom configuration, namespaced via the `mfd-` prefix.

---

## 2. Design Goals

- **Framework-agnostic styling** (React, Angular, Web Components, static HTML)
- **No Shadow DOM** — all styles reside in global DOM context
- **Easy onboarding for non-CSS developers**
- **Curated vocabulary** of named layout + utility classes
- **Unified visual identity** across devices and UI entrypoints
- **Custom design tokens** with support for manufacturer themes (e.g. RSI, Anvil)

---

## 3. Why Tailwind CSS

Tailwind is chosen because it enables:

- Fine-grained layout control (perfect for cockpit-style grids)
- Responsive-first utilities for MFD panel scaling
- A scalable config-driven design system
- A rich plugin ecosystem for custom component-like styling
- Class prefixing for complete namespace isolation

It allows us to define a friendly design vocabulary on top of proven layout utilities, making it approachable for non-stylists and powerful for UI engineers.

### Philosophy: Tailwind as a Foundation, Not a Constraint

While Tailwind CSS is embraced as the primary styling engine for its flexibility and scalability, the design system is intentionally built to allow developers complete freedom. By prefixing all styles with `mfd-`, we ensure:

- **Namespace Isolation**: Tailwind utilities do not interfere with other frameworks or global styles.
- **Customizability**: Developers can override, extend, or completely replace the Tailwind-based theme with their own styling.
- **Framework Independence**: The system supports integration with any frontend framework or styling approach.

If desired, developers can:
- Remove Tailwind entirely and apply their own CSS or design tokens.
- Use the `mfd-` prefixed classes as a reference for creating their own theme.

This approach ensures that the styling system is adaptable and does not impose constraints on developers or organizations.

---

## 4. Tailwind Customization Strategy

### Global Prefix

All Tailwind utilities are namespaced:

```js
// tailwind.config.js
module.exports = {
  prefix: 'mfd-',
  ...
}
```

This ensures no conflict with host websites or other UI frameworks.

---

### Custom Theme Tokens

We define reusable values as CSS variables and Tailwind theme entries:

```js
theme: {
  colors: {
    bg: 'var(--mfd-bg, #101418)',
    accent: 'var(--mfd-accent, #38f)',
    warning: 'var(--mfd-warning, #ff9e0d)',
  },
  fontFamily: {
    ui: ['Orbitron', 'sans-serif'],
  },
  spacing: {
    grid: '0.5rem',
    panel: '1.25rem',
  },
  borderRadius: {
    mfd: '0.125rem',
  },
}
```

Tokens can be overridden per-org or per-layout using a theming layer.

---

### Utility Aliases & Component Classes

We define friendly utility aliases via plugin:

```js
plugin(({ addComponents }) => {
  addComponents({
    '.mfd-panel': {
      backgroundColor: 'var(--mfd-bg)',
      borderRadius: 'var(--mfd-radius, 4px)',
      padding: 'var(--mfd-padding, 1rem)',
    },
    '.mfd-glow': {
      boxShadow: '0 0 6px 2px var(--mfd-accent)',
    }
  })
})
```

This lets creators compose interfaces visually with no Tailwind class literacy.

---

## 5. CSS Variables & Theming

All key design tokens are exposed via CSS custom properties:

```css
:root {
  --mfd-bg: #101418;
  --mfd-accent: #39f;
  --mfd-warning: #ff9e0d;
  --mfd-radius: 4px;
}
```

This allows:

- Manufacturer-inspired theming
- Dynamic style injection by org/ship
- Cross-framework consistency (e.g. works inside Shadow DOM)

---

## 6. UI Vocabulary & Class Language

The styling system defines a semantic UI vocabulary:

| Class Name       | Purpose                          |
|------------------|----------------------------------|
| `mfd-panel`      | Base container for UI modules    |
| `mfd-heading`    | Typography preset for titles     |
| `mfd-grid`       | Flex/grid-based MFD layout region |
| `mfd-status-ok`  | Status badge w/ success color    |
| `mfd-status-warn`| Alert state / caution indicator  |
| `mfd-glow`       | Emphasized panel or button       |

Developers and designers work with named utilities like “Lego bricks.”

---

## 7. Integration Modes

### 📦 NPM Package
- `@codepic/mfd-theme`
- Exposes compiled CSS, config, and base components

### 🌐 CDN Style Bundle
- Drop-in support via `<link>` for static or low-code sites

### ✅ Usable In
- React