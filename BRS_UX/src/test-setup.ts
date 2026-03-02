import '@testing-library/jest-dom/vitest';

// Polyfill ResizeObserver for jsdom — required by Radix UI primitives
globalThis.ResizeObserver = class ResizeObserver {
    observe() { }
    unobserve() { }
    disconnect() { }
} as typeof ResizeObserver;
