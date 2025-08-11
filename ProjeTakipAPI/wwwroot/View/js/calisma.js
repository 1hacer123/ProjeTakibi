import { formatDate } from './formatDate.js';
window.toggleCalismaEkleForm = function () {
    const form = document.getElementById("calismaekleFormAlani");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};
let tumIsler = [];
let tumCalismalar = [];
let currentUserId = 0; // Backend'den gelecek
export function initCalisma() {
    const calismaListeleBtn = document.getElementById("calismaListeleBtn");
    if (!calismaListeleBtn) {
        console.error("Listele butonu bulunamadı.");
        return;
    }
    calismaListeleBtn.addEventListener("click", async () => {
        try {
            // Çalışmaları getir
            const calismaRes = await fetch("/Calisma", {
                method: "GET",
                credentials: "include" // Cookie'leri gönder
            });
            if (!calismaRes.ok) {
                throw new Error("Çalışmalar getirilemedi");
            }
            const calismaData = await calismaRes.json();
            const gelenCalismalar = calismaData.liste || calismaData; // Backend'den gelen yapıya göre
            currentUserId = calismaData.currentUserId || 0; // Backend'den kullanıcı ID'si
            const calismalar = gelenCalismalar.map((c) => ({
                CalismaId: c.calismaId,
                CalismaAd: c.calismaAd,
                ProjeId: c.projeId,
                Dokuman: c.dokuman,
                PlanlananBaslangic: new Date(c.planlananBaslangic),
                PlanlananBitis: new Date(c.planlananBitis),
                GerceklesenBaslangic: new Date(c.gerceklesenBaslangic),
                GerceklesenBitis: new Date(c.gerceklesenBitis)
            }));
            // İşleri getir
            const isRes = await fetch("/Is", {
                method: "GET",
                credentials: "include"
            });
            if (!isRes.ok) {
                throw new Error("İşler getirilemedi");
            }
            const gelenIsler = await isRes.json();
            tumIsler = gelenIsler.map((i) => ({
                IsId: i.isId,
                Ad: i.ad,
                KisiId: i.kisiId,
                TurId: i.turId,
                Sure: i.sure,
                AnalizDokumani: i.analizDokumani,
                PlanlananBaslangic: new Date(i.planlananBaslangic),
                PlanlananBitis: new Date(i.planlananBitis),
                GerceklesenBaslangic: new Date(i.gerceklesenBaslangic),
                GerceklesenBitis: new Date(i.gerceklesenBitis),
                CalismaId: i.calismaId
            }));
            calismaListeyiGoster(calismalar, tumIsler);
        }
        catch (err) {
            console.error("Veriler alınamadı", err);
            alert("Veriler alınamadı. Lütfen giriş yapın.");
        }
    });
    // Çalışma ekle buton
    const calismaekleBtn = document.getElementById("calismaekleBtn");
    calismaekleBtn === null || calismaekleBtn === void 0 ? void 0 : calismaekleBtn.addEventListener("click", async () => {
        const formData = new FormData();
        formData.append("CalismaId", document.getElementById("calismaekleCalismaId").value);
        formData.append("CalismaAd", document.getElementById("calismaekleCalismaAd").value);
        formData.append("ProjeId", document.getElementById("calismaekleProjeId").value);
        formData.append("PlanlananBaslangic", document.getElementById("calismaeklePlanBaslangic").value);
        formData.append("PlanlananBitis", document.getElementById("calismaeklePlanBitis").value);
        formData.append("GerceklesenBaslangic", document.getElementById("calismaekleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("calismaekleGercekBitis").value);
        const fileInput = document.getElementById("calismaekleDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        try {
            const response = await fetch("/Calisma", {
                method: "POST",
                body: formData,
                credentials: "include"
            });
            if (response.ok) {
                alert("Çalışma eklendi!");
                location.reload();
            }
            else {
                const errorText = await response.text();
                console.error("Sunucu hatası:", errorText);
                alert("Ekleme hatası: " + errorText);
            }
        }
        catch (err) {
            console.error("Ekleme hatası:", err);
            alert("Ekleme hatası oluştu.");
        }
    });
    // Güncelle kaydet kısmı
    const calismakaydetBtn = document.getElementById("calismakaydetBtn");
    calismakaydetBtn === null || calismakaydetBtn === void 0 ? void 0 : calismakaydetBtn.addEventListener("click", async () => {
        const idStr = document.getElementById("calismaguncelleId").value;
        const id = parseInt(idStr);
        if (isNaN(id)) {
            alert("Geçerli bir Çalışma Id girilmedi");
            return;
        }
        const formData = new FormData();
        formData.append("CalismaId", document.getElementById("calismaguncelleId").value);
        formData.append("CalismaAd", document.getElementById("calismaguncelleAd").value);
        formData.append("PlanlananBaslangic", document.getElementById("calismaguncellePlanBaslangic").value);
        formData.append("PlanlananBitis", document.getElementById("calismaguncellePlanBitis").value);
        formData.append("GerceklesenBaslangic", document.getElementById("calismaguncelleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("calismaguncelleGercekBitis").value);
        formData.append("ProjeId", document.getElementById("calismaguncelleProjeId").value);
        const fileInput = document.getElementById("calismaguncelleDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        try {
            const response = await fetch(`/Calisma/${id}`, {
                method: "PUT",
                body: formData,
                credentials: "include"
            });
            if (response.ok) {
                alert("Çalışma güncellendi.");
                location.reload();
            }
            else {
                const errorText = await response.text();
                alert("Güncelleme başarısız: " + errorText);
                console.error(errorText);
            }
        }
        catch (err) {
            alert("Güncelleme hatası.");
            console.error(err);
        }
    });
}
function calismaListeyiGoster(calismalar, isler) {
    const container = document.getElementById("calismaAlani");
    container.innerHTML = "";
    const table = document.createElement("table");
    table.border = "1";
    table.style.width = "100%";
    table.style.borderCollapse = "collapse";
    const header = `
      <tr style="background-color: #f0f0f0;">
        <th style="padding: 8px; border: 1px solid #ddd;"></th>
        <th style="padding: 8px; border: 1px solid #ddd;">Çalışma ID</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Ad</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Proje ID</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Plan. Başlangıç</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Plan. Bitiş</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Gerç. Başlangıç</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Gerç. Bitiş</th>
        <th style="padding: 8px; border: 1px solid #ddd;">Doküman</th>
        <th style="padding: 8px; border: 1px solid #ddd;">İşlemler</th>
      </tr>`;
    table.innerHTML = header;
    calismalar.forEach((calisma) => {
        const detayId = `is-detay-${calisma.CalismaId}`;
        const row = document.createElement("tr");
        // İlgili işlerde kullanıcının işi var mı kontrolü
        const ilgiliIsler = isler.filter(i => i.CalismaId === calisma.CalismaId);
        const kullaniciIsiVar = ilgiliIsler.some(i => i.KisiId === currentUserId);
        // Kullanıcının işi varsa satırı farklı renkle boyayalım
        if (kullaniciIsiVar) {
            row.style.backgroundColor = "#e8f4fd";
        }
        row.innerHTML = `
  <td class="toggle-btn-cell">
    <button onclick="toggleDetay('${detayId}')" class="toggle-btn">+</button>
  </td>
  <td class="table-cell">${calisma.CalismaId}</td>
  <td class="table-cell">${calisma.CalismaAd}</td>
  <td class="table-cell">${calisma.ProjeId}</td>
  <td class="table-cell">${formatDate(calisma.PlanlananBaslangic)}</td>
  <td class="table-cell">${formatDate(calisma.PlanlananBitis)}</td>
  <td class="table-cell">${formatDate(calisma.GerceklesenBaslangic)}</td>
  <td class="table-cell">${formatDate(calisma.GerceklesenBitis)}</td>
  <td class="table-cell">
    <a href="/calisma_dokumanlari/${calisma.Dokuman}" target="_blank" class="doc-link">${calisma.Dokuman}</a>
  </td>
  <td class="table-cell">
    <button onclick="calismaGuncelle(${calisma.CalismaId})" class="btn btn-success">Güncelle</button>
    <button onclick="calismaSil(${calisma.CalismaId})" class="btn btn-danger">Sil</button>
  </td>
`;
        table.appendChild(row);
        // İş detayları için gizli satır
        const detayRow = document.createElement("tr");
        detayRow.id = detayId;
        detayRow.style.display = "none";
        let detayHTML = `<td colspan="10" class="detay-kapsayici">
    <strong style="color: #495057; font-size: 16px;">📋 İş Detayları:</strong><br><br>`;
        if (ilgiliIsler.length === 0) {
            detayHTML += `<em style="color: #6c757d;">Bu çalışmaya ait iş bulunmamaktadır.</em>`;
        }
        else {
            ilgiliIsler.forEach(is => {
                const isKullanicininIsi = is.KisiId === currentUserId;
                const isClass = isKullanicininIsi ? "is-detay kullanici" : "is-detay";
                const etiket = isKullanicininIsi ? `<span class="etiket">SİZİN İŞİNİZ</span>` : "";
                detayHTML += `
            <div class="${isClass}">
                🔨 <strong>${is.Ad}</strong> ${etiket}<br>
                <div style="margin-top: 8px; font-size: 14px; color: #6c757d;">
                    • <strong>Plan:</strong> ${formatDate(new Date(is.PlanlananBaslangic))} → ${formatDate(new Date(is.PlanlananBitis))}<br>
                    • <strong>Gerçek:</strong> ${formatDate(new Date(is.GerceklesenBaslangic))} → ${formatDate(new Date(is.GerceklesenBitis))}<br>
                    • <strong>Süre:</strong> ${is.Sure} saat<br>
                    • <strong>Doküman:</strong> <a href="/dokumanlar/${is.AnalizDokumani}" target="_blank" class="doc-link">${is.AnalizDokumani}</a>
                </div>
            </div>
        `;
            });
        }
        detayHTML += `</td>`;
        detayRow.innerHTML = detayHTML;
        table.appendChild(detayRow);
    });
    container.appendChild(table);
}
// Güncelleme fonksiyonu
window.calismaGuncelle = async function (id) {
    try {
        const response = await fetch(`/Calisma/${id}`, {
            credentials: "include"
        });
        if (!response.ok) {
            const hataMesaji = await response.text();
            throw new Error(hataMesaji);
        }
        const responseData = await response.json();
        const gelenCalisma = responseData.calisma || responseData; // Backend'den gelen yapıya göre
        const calisma = {
            CalismaId: gelenCalisma.calismaId,
            CalismaAd: gelenCalisma.calismaAd,
            ProjeId: gelenCalisma.projeId,
            Dokuman: gelenCalisma.dokuman,
            PlanlananBaslangic: new Date(gelenCalisma.planlananBaslangic),
            PlanlananBitis: new Date(gelenCalisma.planlananBitis),
            GerceklesenBaslangic: new Date(gelenCalisma.gerceklesenBaslangic),
            GerceklesenBitis: new Date(gelenCalisma.gerceklesenBitis)
        };
        const form = document.getElementById("calismaguncelleFormAlani");
        form.style.display = "block";
        document.getElementById("calismaguncelleId").value = calisma.CalismaId.toString();
        document.getElementById("calismaguncelleAd").value = calisma.CalismaAd;
        document.getElementById("calismaguncellePlanBaslangic").value = calisma.PlanlananBaslangic.toISOString().split("T")[0];
        document.getElementById("calismaguncellePlanBitis").value = calisma.PlanlananBitis.toISOString().split("T")[0];
        document.getElementById("calismaguncelleGercekBaslangic").value = calisma.GerceklesenBaslangic.toISOString().split("T")[0];
        document.getElementById("calismaguncelleGercekBitis").value = calisma.GerceklesenBitis.toISOString().split("T")[0];
        document.getElementById("calismaguncelleProjeId").value = calisma.ProjeId.toString();
    }
    catch (err) {
        alert("Çalışma getirilemedi.");
        console.error("Çalışma getirilemedi. Hata:", err);
    }
};
// Silme fonksiyonu
async function calismaSil(calismaId) {
    if (!confirm('Bu çalışmayı silmek istediğinize emin misiniz?')) {
        return;
    }
    try {
        const response = await fetch(`/Calisma/${calismaId}`, {
            method: 'DELETE',
            credentials: 'include'
        });
        if (response.ok) {
            alert('Çalışma başarıyla silindi.');
            location.reload();
        }
        else {
            alert('Silme işlemi başarısız oldu.');
        }
    }
    catch (error) {
        alert('Sunucu hatası.');
        console.error(error);
    }
}
// Detay göster/gizle fonksiyonu
window.toggleDetay = function (id) {
    const detayRow = document.getElementById(id);
    if (detayRow) {
        const isVisible = detayRow.style.display === "table-row";
        detayRow.style.display = isVisible ? "none" : "table-row";
        // Buton text'ini güncelle
        const button = document.querySelector(`button[onclick="toggleDetay('${id}')"]`);
        if (button) {
            button.textContent = isVisible ? "+" : "-";
        }
    }
};
// Global fonksiyonları tanımla
window.calismaSil = calismaSil;
window.initCalisma = initCalisma;
