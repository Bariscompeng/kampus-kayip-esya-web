(() => {
    const zil = document.getElementById("bildirimZili");
    if (!zil || !window.signalR) return;

    const sayac = document.getElementById("bildirimSayisi");
    const sayacMetni = document.getElementById("bildirimSayisiMetni");
    const liste = document.getElementById("bildirimListesi");
    const bos = document.getElementById("bildirimYok");
    const tumu = document.getElementById("tumunuOkunduYap");
    const simgeler = {
        ItemApproved: "bi-check-circle", ItemRejected: "bi-x-circle", ClaimReceived: "bi-inbox",
        ClaimApproved: "bi-patch-check", ClaimRejected: "bi-x-octagon", MessageReceived: "bi-chat-dots",
        ItemDelivered: "bi-box-seam", ItemAtOffice: "bi-building", MatchFound: "bi-intersect", ReportReviewed: "bi-flag",
        ItemArchived: "bi-archive"
    };
    let okunmamis = Number(sayac.textContent === "9+" ? 10 : sayac.textContent) || 0;

    const sayaciYaz = () => {
        sayac.hidden = okunmamis === 0;
        sayac.textContent = okunmamis > 9 ? "9+" : String(okunmamis);
        sayacMetni.textContent = `${okunmamis} okunmamış bildirim`;
        tumu.hidden = okunmamis === 0;
    };

    function ekle(b) {
        const acikSohbet = location.pathname.match(/^\/claims\/(\d+)\/chat$/);
        if (b.type === "MessageReceived" && acikSohbet && b.linkUrl === location.pathname) {
            baglanti.invoke("MarkRead", Number(acikSohbet[1])).catch(() => { });
            return;
        }

        const eski = liste.querySelector(`[data-id="${b.id}"]`)?.closest("li");
        if (eski) eski.remove(); else okunmamis++;

        const li = document.createElement("li");
        const a = document.createElement("a");
        a.className = "notif-item is-unread";
        a.href = `/bildirimler/${b.id}`;
        a.dataset.id = b.id;
        const i = document.createElement("i");
        i.className = "bi " + (simgeler[b.type] ?? "bi-bell");
        i.setAttribute("aria-hidden", "true");
        const metin = document.createElement("span");
        metin.className = "notif-text";
        metin.textContent = b.content;
        const zaman = document.createElement("time");
        zaman.className = "notif-time";
        zaman.dateTime = b.createdAt;
        zaman.textContent = "şimdi";
        a.append(i, metin, zaman);
        li.append(a);
        liste.prepend(li);
        while (liste.children.length > 6) liste.lastElementChild.remove();

        bos.hidden = true;
        sayaciYaz();
        zil.classList.remove("is-ringing");
        void zil.offsetWidth;
        zil.classList.add("is-ringing");
    }

    liste.querySelectorAll("a.notif-item").forEach(a => { a.dataset.id = a.getAttribute("href").split("/").pop(); });

    const baglanti = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/chat")
        .withAutomaticReconnect()
        .build();
    baglanti.on("Notify", ekle);
    baglanti.start().catch(() => { });
})();
