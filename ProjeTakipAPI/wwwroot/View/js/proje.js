import { formatDate } from './formatDate.js';
//MESAJ ALANI 
function mesajGoster(mesaj, tur = "hata") {
    const mesajAlani = document.getElementById("mesajAlani");
    if (!mesajAlani)
        return;
    mesajAlani.style.display = "block";
    mesajAlani.style.color = tur === "hata" ? "red" : "green";
    mesajAlani.innerText = mesaj;
    // 5 saniye sonra mesajı gizle
    setTimeout(() => {
        mesajAlani.style.display = "none";
        mesajAlani.innerText = "";
    }, 5000);
}
window.toggleEkleForm = function () {
    const form = document.getElementById("ekleFormAlani");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};
export function initProje() {
    const ekleBtn = document.getElementById("ekleBtn");
    const kaydetBtn = document.getElementById("kaydetBtn");
    kisileriGetir();
    const listeleBtn = document.getElementById("listeleBtn");
    if (!listeleBtn) {
        console.error("Listele butonu bulunamadı.");
        return;
    }
    // Güncellenmiş frontend kodu
    listeleBtn.addEventListener("click", async () => {
        try {
            const response = await fetch(`/Proje`);
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            const gelenProjeler = await response.json();
            const projeler = gelenProjeler.map((p) => ({
                ProjeId: p.projeId,
                IsOnceligi: p.isOnceligi,
                ProjeYoneticisiId: p.projeYoneticisiId,
                PlanlananBaslangic: new Date(p.planlananBaslangic),
                PlanlananBitis: new Date(p.planlananBitis),
                GerceklesenBaslangic: new Date(p.gerceklesenBaslangic),
                GerceklesenBitis: new Date(p.gerceklesenBitis),
                Dokuman: p.dokuman
            }));
            // Artık filtreleme backend'de yapılıyor
            const filtrelenmisProjeler = projeler;
            console.log("Backend'den gelen projeler:", gelenProjeler);
            window.gelenProjeler = gelenProjeler;
            // Çalışmaları getir
            const calismaRes = await fetch("/Calisma");
            const gelenCalismalar = await calismaRes.json();
            tumCalismalar = gelenCalismalar.map((c) => ({
                CalismaId: c.calismaId,
                CalismaAd: c.calismaAd,
                ProjeId: c.projeId,
                Dokuman: c.dokuman,
                PlanlananBaslangic: new Date(c.planlananBaslangic),
                PlanlananBitis: new Date(c.planlananBitis),
                GerceklesenBaslangic: new Date(c.gerceklesenBaslangic),
                GerceklesenBitis: new Date(c.gerceklesenBitis)
            }));
            listeyiGoster(filtrelenmisProjeler, tumCalismalar);
        }
        catch (err) {
            console.error("Proje verisi alınamadı", err);
            // Hata durumunda kullanıcıya bilgi verebilirsiniz
            alert("Proje verisi alınamadı. Lütfen tekrar deneyin.");
        }
    });
    // PROJE EKLE
    ekleBtn === null || ekleBtn === void 0 ? void 0 : ekleBtn.addEventListener("click", async () => {
        const formData = new FormData();
        if (!ekleBtn) {
            console.error("ekle butonuna ulaşılamadı");
        }
        formData.append("IsOnceligi", document.getElementById("ekleOncelik").value);
        formData.append("ProjeYoneticisiId", document.getElementById("ekleProjeYoneticisiId").value);
        formData.append("PlanlananBaslangic", document.getElementById("eklePlanBaslangic").value);
        formData.append("PlanlananBitis", document.getElementById("eklePlanBitis").value);
        formData.append("GerceklesenBaslangic", document.getElementById("ekleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("ekleGercekBitis").value);
        const fileInput = document.getElementById("ekleDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        try {
            const response = await fetch("/Proje", {
                method: "POST",
                body: formData,
                credentials: 'include'
            });
            if (response.ok) {
                alert("Proje eklendi!");
                location.reload();
            }
            else if (response.status === 403) {
                alert("Bu işlem için yetkiniz yok!");
            }
            else {
                const errorData = await response.json();
                alert("Ekleme hatası: " + (errorData.mesaj || "Bilinmeyen hata"));
            }
        }
        catch (error) {
            console.error("Proje ekleme hatası:", error);
            alert("Sunucu hatası!");
        }
    });
    // PROJE GÜNCELLE
    kaydetBtn === null || kaydetBtn === void 0 ? void 0 : kaydetBtn.addEventListener("click", async () => {
        const idStr = document.getElementById("guncelleId").value;
        if (!kaydetBtn) {
            console.error("Kaydet butonuna ulaşılmadı");
        }
        const id = parseInt(idStr);
        if (isNaN(id)) {
            alert("Geçerli bir Proje ID girilmedi!");
            return;
        }
        const formData = new FormData();
        formData.append("ProjeYoneticisiId", document.getElementById("guncelleProjeYoneticisiId").value);
        formData.append("IsOnceligi", document.getElementById("guncelleOncelik").value);
        formData.append("PlanlananBaslangic", document.getElementById("guncellePlanBaslangic").value);
        formData.append("PlanlananBitis", document.getElementById("guncellePlanBitis").value);
        formData.append("GerceklesenBaslangic", document.getElementById("guncelleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("guncelleGercekBitis").value);
        const fileInput = document.getElementById("guncelleDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        try {
            const response = await fetch(`/Proje/${id}`, {
                method: "PUT",
                body: formData,
                credentials: 'include'
            });
            if (response.ok) {
                alert("Proje güncellendi.");
                location.reload();
            }
            else if (response.status === 403) {
                alert("Bu işlem için yetkiniz yok!");
            }
            else {
                const errorText = await response.text();
                alert("Güncelleme başarısız: " + errorText);
            }
        }
        catch (err) {
            alert("Güncelleme sırasında hata oluştu.");
            console.error(err);
        }
    });
}
//çalışma verilerini almak için ekledik
let tumCalismalar = [];
function listeyiGoster(projeler, calismalar) {
    const container = document.getElementById("projeAlani");
    container.innerHTML = "";
    const table = document.createElement("table");
    table.className = "table table-bordered"; // Bootstrap ya da özel stil için
    const header = `
      <tr class="table-header-row">
        <th class="table-header-cell"></th>
        <th class="table-header-cell">ID</th>
        <th class="table-header-cell">Öncelik</th>
        <th class="table-header-cell">Yönetici</th>
        <th class="table-header-cell">Plan. Başlangıç</th>
        <th class="table-header-cell">Plan. Bitiş</th>
        <th class="table-header-cell">Gerç. Başlangıç</th>
        <th class="table-header-cell">Gerç. Bitiş</th>
        <th class="table-header-cell">Doküman</th>
        <th class="table-header-cell">İşlem</th>
      </tr>`;
    table.innerHTML = header;
    projeler.forEach(p => {
        const detayId = `detay-${p.ProjeId}`;
        const row = document.createElement("tr");
        row.className = "table-row";
        row.innerHTML = `
            <td class="table-cell toggle-btn-cell">
                <button onclick="toggleDetay('${detayId}')" class="btn btn-toggle">+</button>
            </td>
            <td class="table-cell">${p.ProjeId}</td>
            <td class="table-cell">${p.IsOnceligi}</td>
            <td class="table-cell">${kisiAdiniBul(p.ProjeYoneticisiId)}</td>
            <td class="table-cell">${formatDate(p.PlanlananBaslangic)}</td>
            <td class="table-cell">${formatDate(p.PlanlananBitis)}</td>
            <td class="table-cell">${formatDate(p.GerceklesenBaslangic)}</td>
            <td class="table-cell">${formatDate(p.GerceklesenBitis)}</td>
            <td class="table-cell">
                <a href="/dokumanlar/${p.Dokuman}" target="_blank" class="doc-link">${p.Dokuman}</a>
            </td>
            <td class="table-cell">
                <button onclick="projeGuncelle(${p.ProjeId})" class="btn btn-success">Güncelle</button>
                <button onclick="projeSil(${p.ProjeId})" class="btn btn-danger">Sil</button>
            </td>
        `;
        table.appendChild(row);
        // Detay satırı
        const detayRow = document.createElement("tr");
        detayRow.id = detayId;
        detayRow.style.display = "none";
        detayRow.className = "detail-row";
        // Projeye bağlı çalışmalar
        const projeyeAitCalismalar = calismalar.filter(c => c.ProjeId === p.ProjeId);
        let detayHTML = `<td colspan="10" class="detail-cell">
            <strong>Projeye Ait Çalışmalar:</strong>
            <div class="calisma-list">`;
        projeyeAitCalismalar.forEach((calisma, index) => {
            const calismaDetayId = `calisma-detay-${p.ProjeId}-${index}`;
            detayHTML += `
                <div class="calisma-item">
                    <div class="calisma-toggle" onclick="toggleDetay('${calismaDetayId}')">📁 ${calisma.CalismaAd}</div>
                    <div id="${calismaDetayId}" class="calisma-detay" style="display:none;">
                        <div>• Plan: ${formatDate(new Date(calisma.PlanlananBaslangic))} → ${formatDate(new Date(calisma.PlanlananBitis))}</div>
                        <div>• Gerçek: ${formatDate(new Date(calisma.GerceklesenBaslangic))} → ${formatDate(new Date(calisma.GerceklesenBitis))}</div>
                        <div>• Doküman: <a href="/dokumanlar/${calisma.Dokuman}" target="_blank" class="doc-link">${calisma.Dokuman}</a></div>
                    </div>
                </div>
            `;
        });
        detayHTML += `</div></td>`;
        detayRow.innerHTML = detayHTML;
        table.appendChild(detayRow);
    });
    container.appendChild(table);
}
let kisiler = [];
async function kisileriGetir() {
    try {
        const response = await fetch("/Kisi", {
            credentials: 'include'
        });
        const data = await response.json();
        kisiler = data.map((k) => ({
            KisiId: k.kisiId,
            Isim: k.isim
        }));
    }
    catch (err) {
        console.error("Kişiler alınamadı", err);
    }
}
function kisiAdiniBul(kisiId) {
    const kisi = kisiler.find(k => k.KisiId === kisiId);
    return kisi ? kisi.Isim : "Bilinmiyor";
}
//PROJE GÜNCELLE 
window.projeGuncelle = function (id) {
    fetch(`/Proje/${id}`, {
        credentials: 'include'
    })
        .then(res => res.json())
        .then((p) => {
        const proje = {
            ProjeId: p.projeId,
            IsOnceligi: p.isOnceligi,
            ProjeYoneticisiId: p.projeYonticisiId,
            PlanlananBaslangic: new Date(p.planlananBaslangic),
            PlanlananBitis: new Date(p.planlananBitis),
            GerceklesenBaslangic: new Date(p.gerceklesenBaslangic),
            GerceklesenBitis: new Date(p.gerceklesenBitis),
            Dokuman: p.dokuman
        };
        const form = document.getElementById("guncelleFormAlani");
        form.style.display = "block";
        document.getElementById("guncelleId").value = proje.ProjeId.toString();
        document.getElementById("guncelleOncelik").value = proje.IsOnceligi;
        document.getElementById("guncellePlanBaslangic").value = proje.PlanlananBaslangic.toISOString().split("T")[0];
        document.getElementById("guncellePlanBitis").value = proje.PlanlananBitis.toISOString().split("T")[0];
        document.getElementById("guncelleGercekBaslangic").value = proje.GerceklesenBaslangic.toISOString().split("T")[0];
        document.getElementById("guncelleGercekBitis").value = proje.GerceklesenBitis.toISOString().split("T")[0];
        document.getElementById("guncelleProjeYoneticisiId").value =
            proje.ProjeYoneticisiId !== undefined && proje.ProjeYoneticisiId !== null
                ? proje.ProjeYoneticisiId.toString()
                : "";
    })
        .catch(err => {
        mesajGoster("Proje getirilemedi.");
        console.error(err);
    });
};
//PROJE SİL
async function projeSil(projeId) {
    if (!confirm('Bu projeyi silmek istediğinize emin misiniz?')) {
        return;
    }
    try {
        const response = await fetch(`/Proje/${projeId}`, {
            method: 'DELETE',
            credentials: 'include'
        });
        if (response.ok) {
            mesajGoster('Proje başarıyla silindi.', "basari");
            setTimeout(() => location.reload(), 1500);
        }
        else if (response.status === 403) {
            mesajGoster('Bu işlem için yetkiniz yok!');
        }
        else {
            mesajGoster('Silme işlemi başarısız oldu.');
        }
    }
    catch (error) {
        alert('Sunucu hatası.');
        console.error(error);
    }
}
window.projeSil = projeSil;
window.toggleDetay = function (id) {
    const detayRow = document.getElementById(id);
    if (detayRow) {
        detayRow.style.display = detayRow.style.display === "none" ? "table-row" : "none";
    }
};
window.initProje = initProje;
document.addEventListener("DOMContentLoaded", () => {
    const kaydetBtn = document.getElementById("kaydetBtn");
    if (kaydetBtn) {
        console.log("Kaydet butonu bulundu.");
        kaydetBtn.addEventListener("click", async () => {
            alert("Kaydet tıklandı!"); // test
        });
    }
    else {
        console.warn("Kaydet butonu bulunamadı.");
    }
});
