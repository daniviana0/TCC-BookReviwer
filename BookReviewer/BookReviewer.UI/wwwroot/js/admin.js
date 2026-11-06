/* BookReviewer: interações exclusivas da área administrativa */
(function () {
    "use strict";

    // ---------- Menu lateral (mobile) ----------
    const body = document.body;
    const toggle = document.querySelector("[data-admin-toggle]");
    const setOpen = (open) => {
        body.classList.toggle("sidebar-open", open);
        if (toggle) toggle.setAttribute("aria-expanded", String(open));
    };
    toggle?.addEventListener("click", () => setOpen(!body.classList.contains("sidebar-open")));
    document.querySelector("[data-admin-close]")?.addEventListener("click", () => setOpen(false));
    document.addEventListener("keydown", (e) => { if (e.key === "Escape") setOpen(false); });

    // ---------- Pré-visualização de imagem antes do upload ----------
    document.querySelectorAll("input[type=file][data-image-preview]").forEach((input) => {
        const preview = document.querySelector(`[data-preview-for="${input.name}"]`);
        if (!preview) return;
        const original = preview.src;
        input.addEventListener("change", () => {
            const file = input.files && input.files[0];
            if (!file) { preview.src = original; return; }
            if (!file.type.startsWith("image/")) return;
            const reader = new FileReader();
            reader.onload = (e) => { preview.src = e.target.result; };
            reader.readAsDataURL(file);
        });
    });

    // ---------- Filtros que enviam ao mudar ----------
    document.querySelectorAll("select[data-autosubmit]").forEach((select) =>
        select.addEventListener("change", () => select.form?.submit()));
})();
