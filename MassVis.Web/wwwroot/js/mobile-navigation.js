/* Mobile navigation: no user-agent detection or platform-specific routes.
   Browser history is only followed within the marked MassVis navigation trail. */
(function () {
    "use strict";

    const back = document.getElementById("app-back");
    const forward = document.getElementById("app-forward");
    const menuButton = document.getElementById("app-menu-toggle");
    const menuLabel = document.getElementById("app-menu-label");
    const menu = document.getElementById("app-menu");
    const header = document.getElementById("app-header");

    if (!back || !forward || !menuButton || !menuLabel || !menu || !header) return;

    const root = document.documentElement;
    const mobile = window.matchMedia("(max-width: 690px)");
    const storageKey = "massvis.navigation-trail";
    const stateKey = "massVisNavigation";

    // Only an opaque trail ID and counters are kept in sessionStorage.
    // No action parameters, page contents, credentials or record IDs are stored.
    function getTrail() {
        try {
            const value = JSON.parse(sessionStorage.getItem(storageKey) || "null");
            if (value && typeof value.id === "string" &&
                Number.isInteger(value.index) && Number.isInteger(value.last) &&
                value.index >= 0 && value.last >= value.index) return value;
        } catch { /* Navigation still falls back to the ordinary browser controls. */ }
        return null;
    }

    function saveTrail(trail) {
        try {
            sessionStorage.setItem(storageKey, JSON.stringify(trail));
            return true;
        } catch {
            return false;
        }
    }

    function sameOriginReferrer() {
        try {
            return Boolean(document.referrer) && new URL(document.referrer).origin === location.origin;
        } catch {
            return false;
        }
    }

    function navigationType() {
        return performance.getEntriesByType?.("navigation")?.[0]?.type || "";
    }

    function refreshArrows() {
        const previous = getTrail();
        const marker = history.state?.[stateKey];
        let trail;

        if (previous && marker && marker.id === previous.id &&
            Number.isInteger(marker.index) && marker.index >= 0 && marker.index <= previous.last) {
            // Back, forward, reload or restoring a page from the back-forward cache.
            trail = { id: previous.id, index: marker.index, last: previous.last };
        } else if (previous && sameOriginReferrer() && history.length > 1 &&
            navigationType() === "navigate" && !marker) {
            // A new document entered from the active app trail, truncating forward history.
            trail = { id: previous.id, index: previous.index + 1, last: previous.index + 1 };
        } else {
            // External arrival, new tab or an unrecognised history entry: start a safe trail.
            trail = { id: Date.now().toString(36) + "-" + Math.random().toString(36).slice(2), index: 0, last: 0 };
        }

        try {
            const existing = history.state && typeof history.state === "object" ? history.state : {};
            history.replaceState({ ...existing, [stateKey]: { id: trail.id, index: trail.index } }, "");
            if (!saveTrail(trail)) {
                back.disabled = true;
                forward.disabled = true;
                return;
            }
        } catch {
            back.disabled = true;
            forward.disabled = true;
            return;
        }

        back.disabled = trail.index === 0;
        forward.disabled = trail.index >= trail.last;
    }

    function measureHeader() {
        root.style.setProperty("--mobile-header-height", header.getBoundingClientRect().height + "px");
    }

    function setMenu(open, restoreFocus = false) {
        const expanded = Boolean(open && mobile.matches);
        root.dataset.mobileMenu = expanded ? "open" : "closed";
        menuButton.setAttribute("aria-expanded", String(expanded));
        menuButton.setAttribute("aria-label", expanded ? menuButton.dataset.closeLabel : menuButton.dataset.openLabel);
        menuLabel.textContent = expanded ? menuButton.dataset.closeText : menuButton.dataset.menuText;
        measureHeader();

        if (expanded) {
            // The navigation remains role-filtered by the server.
            menu.querySelector("a")?.focus({ preventScroll: true });
        } else if (restoreFocus && mobile.matches) {
            menuButton.focus({ preventScroll: true });
        }
    }

    root.classList.add("nav-enhanced");
    setMenu(false);
    refreshArrows();

    back.addEventListener("click", () => {
        if (!back.disabled) history.back();
    });

    forward.addEventListener("click", () => {
        if (!forward.disabled) history.forward();
    });

    menuButton.addEventListener("click", () => {
        setMenu(menuButton.getAttribute("aria-expanded") !== "true", true);
    });

    menu.addEventListener("click", event => {
        if (event.target.closest("a")) setMenu(false);
    });

    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && menuButton.getAttribute("aria-expanded") === "true") {
            event.preventDefault();
            setMenu(false, true);
        }
    });

    window.addEventListener("resize", () => {
        if (!mobile.matches) setMenu(false);
        else measureHeader();
    });

    window.addEventListener("pageshow", () => {
        setMenu(false);
        refreshArrows();
    });

    window.addEventListener("popstate", refreshArrows);
})();
