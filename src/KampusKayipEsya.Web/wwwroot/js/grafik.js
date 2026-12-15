(() => {
    const ipucu = document.createElement("div");
    ipucu.className = "chart-tip";
    ipucu.setAttribute("role", "tooltip");
    ipucu.hidden = true;
    document.body.append(ipucu);

    const goster = hedef => {
        ipucu.textContent = hedef.dataset.tip;
        ipucu.hidden = false;
        const k = hedef.getBoundingClientRect();
        const genislik = ipucu.offsetWidth;
        const sol = Math.min(Math.max(8, k.left + k.width / 2 - genislik / 2), window.innerWidth - genislik - 8);
        const ust = k.top - ipucu.offsetHeight - 8;
        ipucu.style.left = `${sol + window.scrollX}px`;
        ipucu.style.top = `${(ust < 8 ? k.bottom + 8 : ust) + window.scrollY}px`;
        hedef.classList.add("is-active");
    };
    const gizle = hedef => {
        ipucu.hidden = true;
        hedef.classList.remove("is-active");
    };

    document.querySelectorAll("[data-tip]").forEach(hedef => {
        hedef.addEventListener("pointerenter", () => goster(hedef));
        hedef.addEventListener("pointerleave", () => gizle(hedef));
        hedef.addEventListener("focus", () => goster(hedef));
        hedef.addEventListener("blur", () => gizle(hedef));
    });
    document.addEventListener("keydown", e => { if (e.key === "Escape") ipucu.hidden = true; });
})();
