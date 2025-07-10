import { formatDate } from './formatDate.js';
interface Proje {
    ProjeId: number;
    IsOnceligi: string;
    KisiId: number;
    PlanlananBaslangic: Date;
    PlanlananBitis: Date;
    GerceklesenBaslangic: Date;
    GerceklesenBitis: Date;
    Dokuman: string;
}

interface Is {
    IsId: number;
    Ad: string;
    TurId: number;
    Sure: number;
    AnalizDokumani: string;
    PlanlananBaslangic: Date;
    PlanlananBitis: Date;
    GerceklesenBaslangic: Date;
    GerceklesenBitis: Date;
    CalismaId: number;

}
interface Calisma {
    CalismaId: number;
    CalismaAd: string;
    ProjeId: number;
    Dokuman: string;
    PlanlananBaslangic: Date;
    PlanlananBitis: Date;
    GerceklesenBaslangic: Date;
    GerceklesenBitis: Date;

}

//PROJE LİSTELE
declare global {
    interface Window {
        toggleEkleForm: () => void;
    }
}
window.toggleEkleForm = function () {
    const form = document.getElementById("ekleFormAlani");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};

export function initProje() {
     kisileriGetir();
    const listeleBtn = document.getElementById("listeleBtn") as HTMLButtonElement;
    if (!listeleBtn) {
        console.error("Listele butonu bulunamadı.");
        return;
    }
    

    listeleBtn.addEventListener("click", async () => {
        try {
            const response = await fetch("/Proje");
            const gelenProjeler = await response.json();

            const projeler: Proje[] = gelenProjeler.map((p: any) => ({
                ProjeId: p.projeId,
                IsOnceligi: p.isOnceligi,
                KisiId: p.kisiId,
                PlanlananBaslangic: new Date(p.planlananBaslangic),
                PlanlananBitis: new Date(p.planlananBitis),
                GerceklesenBaslangic: new Date(p.gerceklesenBaslangic),
                GerceklesenBitis: new Date(p.gerceklesenBitis),
                Dokuman: p.dokuman
            }));

            const calismaRes = await fetch("/Calisma");
            const gelenCalismalar = await calismaRes.json();

            tumCalismalar = gelenCalismalar.map((c: any) => ({
                CalismaId: c.calismaId,
                CalismaAd: c.calismaAd,
                ProjeId: c.projeId,
                Dokuman: c.dokuman,
                PlanlananBaslangic: new Date(c.planlananBaslangic),
                PlanlananBitis: new Date(c.planlananBitis),
                GerceklesenBaslangic: new Date(c.gerceklesenBaslangic),
                GerceklesenBitis: new Date(c.gerceklesenBitis)
            }));

            listeyiGoster(projeler, tumCalismalar);
        } catch (err) {
            console.error("Proje verisi alınamadı", err);
        }
    });

    const ekleBtn = document.getElementById("ekleBtn") as HTMLButtonElement;
    ekleBtn?.addEventListener("click", async () => {
        const formData = new FormData();
        if (!ekleBtn) {
            console.error("ekle butonuna ulaşılamadı")
        }

        formData.append("IsOnceligi", (document.getElementById("ekleOncelik") as HTMLInputElement).value);
        formData.append("KisiId", (document.getElementById("ekleKisiId") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", (document.getElementById("eklePlanBaslangic") as HTMLInputElement).value);
        formData.append("PlanlananBitis", (document.getElementById("eklePlanBitis") as HTMLInputElement).value);
        formData.append("GerceklesenBaslangic", (document.getElementById("ekleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("ekleGercekBitis") as HTMLInputElement).value);

        const fileInput = document.getElementById("ekleDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        const response = await fetch("/Proje", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            alert("Proje eklendi!");
            location.reload();
        } else {
            const errorData = await response.json();
            alert("Ekleme hatası!");
            console.error(await response.text());
        }
    });

    // Güncelle kaydet kısmı
    const kaydetBtn = document.getElementById("kaydetBtn") as HTMLButtonElement;
    kaydetBtn?.addEventListener("click", async () => {
        const idStr = (document.getElementById("guncelleId") as HTMLInputElement).value;
        if (!kaydetBtn) {
            console.error("Kaydet butonuna ulaşılmadı")
        }
        const id = parseInt(idStr);

        if (isNaN(id)) {
            alert("Geçerli bir Proje ID girilmedi!");
            return;
        }

        const formData = new FormData();
        formData.append("KisiId", (document.getElementById("guncelleKisiId") as HTMLInputElement).value);
        formData.append("IsOnceligi", (document.getElementById("guncelleOncelik") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", (document.getElementById("guncellePlanBaslangic") as HTMLInputElement).value);
        formData.append("PlanlananBitis", (document.getElementById("guncellePlanBitis") as HTMLInputElement).value);
        formData.append("GerceklesenBaslangic", (document.getElementById("guncelleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("guncelleGercekBitis") as HTMLInputElement).value);

        const fileInput = document.getElementById("guncelleDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        try {
            const response = await fetch(`/Proje/${id}`, {
                method: "PUT",
                body: formData
            });

            if (response.ok) {
                alert("Proje güncellendi.");
                location.reload();
            } else {
                const errorText = await response.text();
                alert("Güncelleme başarısız: " + errorText);
                console.error(errorText);
            }
        } catch (err) {
            alert("Güncelleme sırasında hata oluştu.");
            console.error(err);
        }
    });


}
//çalışma verilerini almak için ekledik
let tumCalismalar: Calisma[] = [];

function listeyiGoster(projeler: Proje[], calismalar: Calisma[]) {
    const container = document.getElementById("projeAlani")!;
    container.innerHTML = "";

    const table = document.createElement("table");
    table.border = "1";

    const header = `
      <tr>
        <th></th>
        <th>ID</th>
        <th>Öncelik</th>
        <th>Kişi</th>
        <th>Plan. Başlangıç</th>
        <th>Plan. Bitiş</th>
        <th>Gerç. Başlangıç</th>
        <th>Gerç. Bitiş</th>
        <th>Doküman</th>
        <th>İşlem</th>
      </tr>`;
    table.innerHTML = header;

    projeler.forEach(p => {
        const detayId = `detay-${p.ProjeId}`;
        const row = document.createElement("tr");
        row.innerHTML = `
            <td><button onclick="toggleDetay('${detayId}')">+</button></td>
            <td>${p.ProjeId}</td>
            <td>${p.IsOnceligi}</td>
            <td>${kisiAdiniBul(p.KisiId)}</td>
            <td>${formatDate(p.PlanlananBaslangic)}</td>
            <td>${formatDate(p.PlanlananBitis)}</td>
            <td>${formatDate(p.GerceklesenBaslangic)}</td>
            <td>${formatDate(p.GerceklesenBitis)}</td>
            <td><a href="/dokumanlar/${p.Dokuman}" target="_blank">${p.Dokuman}</a></td>
            <td>
                <button onclick="projeGuncelle(${p.ProjeId})">Güncelle</button>
                <button onclick="projeSil(${p.ProjeId})">Sil</button>
            </td>
        `;
        table.appendChild(row);

        // Detay satırı
        const detayRow = document.createElement("tr");
        detayRow.id = detayId;
        detayRow.style.display = "none";

        // Projeye bağlı çalışmalar
        const projeyeAitCalismalar = calismalar.filter(c => c.ProjeId === p.ProjeId);

        let detayHTML = `<td colspan="10"><strong> Projeye Ait Çalışmalar:</strong><br>`;
        ;
        projeyeAitCalismalar.forEach((calisma, index) => {
            const calismaDetayId = `calisma-detay-${p.ProjeId}-${index}`;
            detayHTML += `
                <div style="margin:5px 0;">
                    <div onclick="toggleDetay('${calismaDetayId}')" style="cursor:pointer;">📁 ${calisma.CalismaAd}</div>
                    <div id="${calismaDetayId}" style="display:none; margin-left:20px;">
                        • Plan: ${formatDate(new Date(calisma.PlanlananBaslangic))} → ${formatDate(new Date(calisma.PlanlananBitis))}<br>
                        • Gerçek: ${formatDate(new Date(calisma.GerceklesenBaslangic))} → ${formatDate(new Date(calisma.GerceklesenBitis))}<br>
                        • Doküman: <a href="/dokumanlar/${calisma.Dokuman}" target="_blank">${calisma.Dokuman}</a>
                    </div>
                </div>
            `;
        });

        detayHTML += `</td>`;
        detayRow.innerHTML = detayHTML
        table.appendChild(detayRow);
    });

    container.appendChild(table);
}

interface Kisi {
    KisiId: number;
    Isim: string;
}

let kisiler: Kisi[] = [];

async function kisileriGetir() {
    try {
        const response = await fetch("/Kisi");
        const data = await response.json();
        kisiler = data.map((k: any) => ({
            KisiId: k.kisiId,
            Isim: k.isim
        }));
    } catch (err) {
        console.error("Kişiler alınamadı", err);
    }
}

function kisiAdiniBul(kisiId: number): string {
    const kisi = kisiler.find(k => k.KisiId === kisiId);
    return kisi ? kisi.Isim : "Bilinmiyor";
}


//PROJE GÜNCELLE 
(window as any).projeGuncelle = function (id: number) {
    fetch(`/Proje/${id}`)
        .then(res => res.json())
        .then((p: any) => {
            const proje: Proje = {
                ProjeId: p.projeId,
                IsOnceligi: p.isOnceligi,
                KisiId: p.kisiId,
                PlanlananBaslangic: new Date(p.planlananBaslangic),
                PlanlananBitis: new Date(p.planlananBitis),
                GerceklesenBaslangic: new Date(p.gerceklesenBaslangic),
                GerceklesenBitis: new Date(p.gerceklesenBitis),
                Dokuman: p.dokuman
            };

            const form = document.getElementById("guncelleFormAlani") as HTMLElement;
            form.style.display = "block";

            (document.getElementById("guncelleId") as HTMLInputElement).value = proje.ProjeId.toString();
            (document.getElementById("guncelleOncelik") as HTMLInputElement).value = proje.IsOnceligi;
            (document.getElementById("guncellePlanBaslangic") as HTMLInputElement).value = proje.PlanlananBaslangic.toISOString().split("T")[0];
            (document.getElementById("guncellePlanBitis") as HTMLInputElement).value = proje.PlanlananBitis.toISOString().split("T")[0];
            (document.getElementById("guncelleGercekBaslangic") as HTMLInputElement).value = proje.GerceklesenBaslangic.toISOString().split("T")[0];
            (document.getElementById("guncelleGercekBitis") as HTMLInputElement).value = proje.GerceklesenBitis.toISOString().split("T")[0];
            (document.getElementById("guncelleKisiId") as HTMLInputElement).value = proje.KisiId.toString();
        })
        .catch(err => {
            alert("Proje getirilemedi.");
            console.error(err);
        });
};



//silme proje

async function projeSil(projeId: number) {
    if (!confirm('Bu projeyi silmek istediğinize emin misiniz?')) {
        return;
    }

    try {
        const response = await fetch(`/Proje/${projeId}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            alert('İş başarıyla silindi.');
            location.reload();

        } else {
            alert('Silme işlemi başarısız oldu.');
        }
    } catch (error) {
        alert('Sunucu hatası.');
    }
}
(window as any).projeSil = projeSil;
//proje ekle kısmı dokümanlı

(window as any).toggleDetay = function (id: string) {
    const detayRow = document.getElementById(id);
    if (detayRow) {
        detayRow.style.display = detayRow.style.display === "none" ? "table-row" : "none";
    }
};
(window as any).initProje = initProje;
document.addEventListener("DOMContentLoaded", () => {
    const kaydetBtn = document.getElementById("kaydetBtn") as HTMLButtonElement;
    if (kaydetBtn) {
        console.log("Kaydet butonu bulundu.");
        kaydetBtn.addEventListener("click", async () => {
            alert("Kaydet tıklandı!"); // test
        });
    } else {
        console.warn("Kaydet butonu bulunamadı.");
    }
});



