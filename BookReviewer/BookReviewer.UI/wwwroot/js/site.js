/* BookReviewer: interações da UI (sem chamadas à API; toda comunicação passa pelos Controllers) */
(function () {
    "use strict";

    // ---------- Menu mobile ----------
    const toggle = document.querySelector(".nav-toggle");
    const nav = document.getElementById("menu-principal");
    if (toggle && nav) {
        toggle.addEventListener("click", () => {
            const open = nav.classList.toggle("is-open");
            toggle.setAttribute("aria-expanded", String(open));
            toggle.innerHTML = open ? '<i class="bi bi-x-lg"></i>' : '<i class="bi bi-list"></i>';
        });
    }

    // ---------- Dropdown do usuário ----------
    document.querySelectorAll("[data-dropdown]").forEach((dd) => {
        const trigger = dd.querySelector("button");
        trigger.addEventListener("click", (e) => {
            e.stopPropagation();
            const open = dd.classList.toggle("is-open");
            trigger.setAttribute("aria-expanded", String(open));
        });
        document.addEventListener("click", (e) => {
            if (!dd.contains(e.target)) { dd.classList.remove("is-open"); trigger.setAttribute("aria-expanded", "false"); }
        });
        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") { dd.classList.remove("is-open"); trigger.setAttribute("aria-expanded", "false"); }
        });
    });

    // ---------- Alertas ----------
    document.querySelectorAll("[data-dismiss-alert]").forEach((btn) =>
        btn.addEventListener("click", () => btn.closest(".alert")?.remove()));
    document.querySelectorAll(".toast-area .alert--success").forEach((el) =>
        setTimeout(() => el.remove(), 6000));

    // ---------- Confirmação de ações destrutivas ----------
    document.querySelectorAll("form[data-confirm]").forEach((form) => {
        form.addEventListener("submit", (e) => {
            if (form.dataset.confirmed === "true") return;
            e.preventDefault();
            const message = form.dataset.confirm;
            const proceed = () => { form.dataset.confirmed = "true"; form.requestSubmit ? form.requestSubmit() : form.submit(); };

            if (window.Swal) {
                Swal.fire({
                    title: "Tem certeza?", text: message, icon: "warning",
                    showCancelButton: true, reverseButtons: true,
                    confirmButtonText: "Sim, confirmar", cancelButtonText: "Cancelar",
                    confirmButtonColor: "#C0442D", cancelButtonColor: "#8A5A3E"
                }).then((r) => { if (r.isConfirmed) proceed(); });
            } else if (window.confirm(message)) {
                proceed();
            }
        });
    });

    // ---------- Mostrar/ocultar senha ----------
    document.querySelectorAll("[data-toggle-password]").forEach((btn) => {
        btn.addEventListener("click", () => {
            const input = btn.parentElement.querySelector("input");
            const show = input.type === "password";
            input.type = show ? "text" : "password";
            btn.setAttribute("aria-label", show ? "Ocultar senha" : "Mostrar senha");
            btn.innerHTML = show ? '<i class="bi bi-eye-slash"></i>' : '<i class="bi bi-eye"></i>';
        });
    });

    // ---------- Contador de caracteres ----------
    document.querySelectorAll("textarea[data-counter]").forEach((ta) => {
        const counter = ta.closest(".field")?.querySelector(".counter");
        if (!counter) return;
        const max = parseInt(ta.getAttribute("maxlength"), 10) || 0;
        const update = () => {
            const len = ta.value.length;
            counter.textContent = max ? `${len}/${max}` : `${len}`;
            counter.classList.toggle("is-warning", max && len > max * 0.9);
        };
        ta.addEventListener("input", update);
        update();
    });

    // ---------- Evita duplo envio ----------
    document.querySelectorAll("form.form").forEach((form) => {
        form.addEventListener("submit", () => {
            if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) return;
            const btn = form.querySelector('button[type="submit"]');
            if (btn) { setTimeout(() => { btn.disabled = true; }, 0); }
        });
    });

    // ---------- Carrossel com rotação contínua ----------
    document.querySelectorAll("[data-carousel]").forEach((root) => {
        const track = root.querySelector(".carousel__track");
        const slides = Array.from(track.children);
        const dotsBox = root.querySelector("[data-dots]");
        const interval = parseInt(root.dataset.interval, 10) || 5000;
        const reduced = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        let index = 0, timer = null;

        const perView = () => parseInt(getComputedStyle(root).getPropertyValue("--per-view"), 10) || 1;
        const lastIndex = () => Math.max(0, slides.length - perView());

        const render = () => {
            if (index > lastIndex()) index = 0;
            track.style.transform = `translateX(-${(100 / perView()) * index}%)`;
            slides.forEach((s, i) => s.setAttribute("aria-hidden", String(i < index || i >= index + perView())));
            if (dotsBox) dotsBox.querySelectorAll("button").forEach((d, i) => d.classList.toggle("is-active", i === index));
        };
        // Ao chegar ao fim volta ao início (e vice-versa): rotação contínua
        const go = (i) => { const max = lastIndex(); index = i > max ? 0 : i < 0 ? max : i; render(); };
        const stop = () => { if (timer) clearInterval(timer); timer = null; };
        const start = () => { if (!reduced && slides.length > perView()) { stop(); timer = setInterval(() => go(index + 1), interval); } };

        if (dotsBox) {
            slides.forEach((_, i) => {
                const b = document.createElement("button");
                b.type = "button";
                b.setAttribute("aria-label", `Ir para o item ${i + 1}`);
                b.addEventListener("click", () => { go(i); start(); });
                dotsBox.appendChild(b);
            });
        }
        root.querySelector("[data-prev]")?.addEventListener("click", () => { go(index - 1); start(); });
        root.querySelector("[data-next]")?.addEventListener("click", () => { go(index + 1); start(); });

        // Swipe no celular
        let x0 = null;
        root.addEventListener("touchstart", (e) => { x0 = e.touches[0].clientX; stop(); }, { passive: true });
        root.addEventListener("touchend", (e) => {
            if (x0 !== null) { const dx = e.changedTouches[0].clientX - x0; if (Math.abs(dx) > 40) go(index + (dx < 0 ? 1 : -1)); }
            x0 = null; start();
        });

        root.addEventListener("mouseenter", stop);
        root.addEventListener("mouseleave", start);
        root.addEventListener("focusin", stop);
        root.addEventListener("focusout", start);
        window.addEventListener("resize", render);

        render();
        start();
    });
})();
