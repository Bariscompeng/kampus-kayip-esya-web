// Sohbet ekranı: geçmiş sunucuda çizilir → hub'a bağlan → JoinClaim → ReceiveMessage ile yeni mesajları ekle.
// Hub sözleşmesi docs/API.md → SignalR hub (/hubs/chat). Çerezle bağlanır; token gerekmez.
(() => {
    const kok = document.getElementById("sohbet");
    if (!kok || !window.signalR) return;

    const talepId = Number(kok.dataset.claimId);
    const benimId = kok.dataset.userId;
    const kayit = document.getElementById("mesajlar");
    const form = document.getElementById("mesajFormu");
    const metin = document.getElementById("mesajMetni");
    const dugme = document.getElementById("gonderDugmesi");
    const durum = document.getElementById("sohbetDurumu");
    const ENCOK = 1000;

    const saatBicimi = new Intl.DateTimeFormat("tr-TR", { hour: "2-digit", minute: "2-digit" });
    const tarihBicimi = new Intl.DateTimeFormat("tr-TR", { day: "numeric", month: "short", hour: "2-digit", minute: "2-digit" });
    const saat = iso => {
        const t = new Date(iso);
        return (t.toDateString() === new Date().toDateString() ? saatBicimi : tarihBicimi).format(t);
    };

    const enAlta = () => { kayit.scrollTop = kayit.scrollHeight; };
    const durumYaz = (yazi, hata = false) => { durum.textContent = yazi; durum.classList.toggle("is-error", hata); };
    const etkin = acik => { metin.disabled = !acik; dugme.disabled = !acik || metin.value.trim().length === 0; };

    // Metin her zaman textContent ile yazılır; mesajdaki HTML çalışmaz.
    function ekle(m) {
        if (m.claimId !== talepId || kayit.querySelector(`[data-id="${m.id}"]`)) return;
        document.getElementById("bosSohbet")?.remove();
        const benim = m.senderId === benimId;
        const li = document.createElement("li");
        li.className = "msg " + (benim ? "is-mine" : "is-theirs");
        li.dataset.id = m.id;
        const ad = document.createElement("span"); ad.className = "msg-sender"; ad.textContent = benim ? "Sen" : m.senderName;
        const p = document.createElement("p"); p.className = "msg-text"; p.textContent = m.text;
        const z = document.createElement("time"); z.className = "msg-time"; z.dateTime = m.sentAt; z.textContent = saat(m.sentAt);
        li.append(ad, p, z);
        kayit.append(li);
        enAlta();
    }

    const baglanti = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/chat")
        .withAutomaticReconnect()
        .build();

    baglanti.on("ReceiveMessage", ekle);
    baglanti.onreconnecting(() => { etkin(false); durumYaz("Bağlantı koptu, yeniden bağlanılıyor…"); });
    baglanti.onreconnected(async () => {
        try { await baglanti.invoke("JoinClaim", talepId); etkin(true); durumYaz(""); }
        catch { durumYaz("Sohbete yeniden katılınamadı. Sayfayı yenileyin.", true); }
    });
    baglanti.onclose(() => { etkin(false); durumYaz("Bağlantı kapandı. Sayfayı yenileyin.", true); });

    async function baslat() {
        try {
            await baglanti.start();
            await baglanti.invoke("JoinClaim", talepId);
            etkin(true);
            durumYaz("");
        } catch {
            etkin(false);
            durumYaz("Anlık mesajlaşma şu an kullanılamıyor. Mesaj geçmişi görünüyor; yazmak için daha sonra tekrar deneyin.", true);
        }
    }

    metin.addEventListener("input", () => {
        dugme.disabled = metin.disabled || metin.value.trim().length === 0;
        metin.style.height = "auto";
        metin.style.height = Math.min(metin.scrollHeight, 160) + "px";
    });
    // Enter gönderir, Shift+Enter yeni satır.
    metin.addEventListener("keydown", e => {
        if (e.key === "Enter" && !e.shiftKey && !e.isComposing) { e.preventDefault(); form.requestSubmit(); }
    });

    form.addEventListener("submit", async e => {
        e.preventDefault();
        const yazi = metin.value.trim();
        if (yazi.length === 0) return;
        if (yazi.length > ENCOK) { durumYaz(`Mesaj en fazla ${ENCOK} karakter olabilir.`, true); return; }
        dugme.disabled = true;
        try {
            await baglanti.invoke("SendMessage", talepId, yazi);
            metin.value = "";
            metin.style.height = "auto";
            durumYaz("");
        } catch (hata) {
            // HubException iletisi sunucudan Türkçe gelir; başındaki teknik ön eki göstermeyiz.
            const ileti = String(hata?.message ?? "").replace(/^.*HubException:\s*/, "");
            durumYaz(ileti || "Mesaj gönderilemedi.", true);
        } finally {
            dugme.disabled = metin.disabled || metin.value.trim().length === 0;
            metin.focus();
        }
    });

    enAlta();
    baslat();
})();
