import { formatDate } from './formatDate.js'; 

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
declare global {
    interface Window {
        toggleCalismaEkleForm: () => void;
         calismaGuncelle: (id: number) => void;
        calismaSil: (id: number) => void;
        toggleDetay: (id: string) => void;
        initCalisma: () => void;
         
    }
}
window.toggleCalismaEkleForm = function () {
    const form = document.getElementById("calismaekleFormAlani");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};

let tumIsler: Is[] = [];
let tumCalismalar: Calisma[] = [];

export function initCalisma() {
    const calismaListeleBtn = document.getElementById("calismaListeleBtn") as HTMLButtonElement;
    if (!calismaListeleBtn) {
        console.error("Listele butonu bulunamadı.");
        return;
    }


    calismaListeleBtn.addEventListener("click", async () => {
    try {
        const calismaRes = await fetch("/Calisma");
        const gelenCalismalar = await calismaRes.json();

        const calismalar: Calisma[] = gelenCalismalar.map((c: any) => ({
            CalismaId: c.calismaId,
            CalismaAd: c.calismaAd,
            ProjeId: c.projeId,
            Dokuman: c.dokuman,
            PlanlananBaslangic: new Date(c.planlananBaslangic),
            PlanlananBitis: new Date(c.planlananBitis),
            GerceklesenBaslangic: new Date(c.gerceklesenBaslangic),
            GerceklesenBitis: new Date(c.gerceklesenBitis)
        }));

        const isRes = await fetch("/Is");
        const gelenIsler = await isRes.json();

        tumIsler = gelenIsler.map((i: any) => ({
            IsId: i.isId,
            Ad: i.ad,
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
    } catch (err) {
        console.error("Veriler alınamadı", err);
    }
    });
    //çalışma ekle buton
    const calismaekleBtn = document.getElementById("calismaekleBtn") as HTMLButtonElement;
    calismaekleBtn?.addEventListener("click", async () => {
        const formData = new FormData();
        if (!calismaekleBtn) {
            console.error("ekle butonuna ulaşılmadı")

        }
        formData.append("CalismaId", (document.getElementById("calismaekleCalismaId") as HTMLInputElement).value);
        formData.append("CalismaAd", (document.getElementById("calismaekleCalismaAd") as HTMLInputElement).value);
        formData.append("ProjeId", (document.getElementById("calismaekleProjeId") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", (document.getElementById("calismaeklePlanBaslangic") as HTMLInputElement).value);
        formData.append("PlanlananBitis", (document.getElementById("calismaeklePlanBitis") as HTMLInputElement).value);
        formData.append("GerceklesenBaslangic", (document.getElementById("calismaekleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("calismaekleGercekBitis") as HTMLInputElement).value);

        const fileInput = document.getElementById("calismaekleDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        const response = await fetch("/Calisma", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            alert("Calisma eklendi!");
            location.reload();
        } else {
            const errorText = await response.text();
            console.error("Sunucu hatası:", errorText);
            alert("Ekleme hatası: " + errorText);

        }

    });
    //Güncelle kaydet kısmı
    const calismakaydetBtn = document.getElementById("calismakaydetBtn") as HTMLButtonElement;
    calismakaydetBtn?.addEventListener("click", async () => {
        const idStr = (document.getElementById("calismaguncelleId") as HTMLInputElement).value;
        if (!calismakaydetBtn) {

            console.error("kaydet butonuna erişilmedi")
        }
        const id = parseInt(idStr);
        if (isNaN(id)) {
            alert("Geçerli bir Çalışma Id girilmedi");
            return;
        }
        const formData = new FormData();
        formData.append("CalismaId", (document.getElementById("calismaguncelleId") as HTMLInputElement).value);
        formData.append("CalismaAd", (document.getElementById("calismaguncelleAd") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", (document.getElementById("calismaguncellePlanBaslangic") as HTMLInputElement).value);
        formData.append("PlanlananBitis", (document.getElementById("calismaguncellePlanBitis") as HTMLInputElement).value);
        formData.append("GerceklesenBaslangic", (document.getElementById("calismaguncelleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("calismaguncelleGercekBitis") as HTMLInputElement).value);
        formData.append("ProjeId", (document.getElementById("calismaguncelleProjeId") as HTMLInputElement).value);

        const fileInput = document.getElementById("calismaguncelleDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        try {
            const response = await fetch(`/Calisma/${id}`, {
                method: "PUT",
                body: formData
            });

            if (response.ok) {
                alert("Çalışma güncellendi.");
                location.reload();
            } else {
                const errorText = await response.text();
                alert("Güncelleme başarısız: " + errorText);
                console.error(errorText);
            }
        } catch (err) {
            alert("Güncelleme hatası.");
            console.error(err);
        }
    });


}

function calismaListeyiGoster(calismalar: Calisma[], isler: Is[]) {
    const container = document.getElementById("calismaAlani")!;
    container.innerHTML = "";

    const table = document.createElement("table");
    table.border = "1";

    const header = `
      <tr>
        <th></th>
        <th>Çalışma ID</th>
        <th>Ad</th>
        <th>Proje ID</th>
        <th>Plan. Başlangıç</th>
        <th>Plan. Bitiş</th>
        <th>Gerç. Başlangıç</th>
        <th>Gerç. Bitiş</th>
        <th>Doküman</th>
        <th>İşlemler</th>
      </tr>`;
    table.innerHTML = header;

    calismalar.forEach((calisma) => {
        const detayId = `is-detay-${calisma.CalismaId}`;
        const row = document.createElement("tr");

        row.innerHTML = `
            <td><button onclick="toggleDetay('${detayId}')">+</button></td>
            <td>${calisma.CalismaId}</td>
            <td>${calisma.CalismaAd}</td>
            <td>${calisma.ProjeId}</td>
            <td>${formatDate(calisma.PlanlananBaslangic)}</td>
            <td>${formatDate(calisma.PlanlananBitis)}</td>
            <td>${formatDate(calisma.GerceklesenBaslangic)}</td>
            <td>${formatDate(calisma.GerceklesenBitis)}</td>
            <td><a href="/dokumanlar/${calisma.Dokuman}" target="_blank">${calisma.Dokuman}</a></td>
            <td>
                 <button onclick="calismaGuncelle(${calisma.CalismaId})">Güncelle</button>
                 <button onclick="calismaSil(${calisma.CalismaId})">Sil</button> 
            </td>
        `;
        table.appendChild(row);

        // İş detayları için gizli satır
        const detayRow = document.createElement("tr");
        detayRow.id = detayId;
        detayRow.style.display = "none";

        const ilgiliIsler = isler.filter(i => i.CalismaId === calisma.CalismaId);

        let detayHTML = `<td colspan="10"><strong>İş Detayları:</strong><br>`;
        if (ilgiliIsler.length === 0) {
            detayHTML += `<em>Bu çalışmaya ait iş bulunmamaktadır.</em>`;
        } else {
            ilgiliIsler.forEach(is => {
                detayHTML += `
                    <div style="margin-left:10px; margin-top:5px;">
                         🔨 <strong>${is.Ad}</strong><br>
                        • Plan: ${formatDate(new Date(is.PlanlananBaslangic))} → ${formatDate(new Date(is.PlanlananBitis))}<br>
                        • Gerçek: ${formatDate(new Date(is.GerceklesenBaslangic))} → ${formatDate(new Date(is.GerceklesenBitis))}<br>
                        • Süre: ${is.Sure} saat<br>
                        • Doküman: <a href="/dokumanlar/${is.AnalizDokumani}" target="_blank">${is.AnalizDokumani}</a>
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





(window as any).calismaGuncelle = async function (id: number) {
    try {
        const response = await fetch(`/Calisma/${id}`);
        if (!response.ok) {
            const hataMesaji = await response.text();
            throw new Error(hataMesaji);
        }

        const gelenCalisma = await response.json();
        console.log("Gelen çalışma (ham):", gelenCalisma);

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

        const form = document.getElementById("calismaguncelleFormAlani") as HTMLElement;
        form.style.display = "block";

        (document.getElementById("calismaguncelleId") as HTMLInputElement).value = calisma.CalismaId.toString();
        (document.getElementById("calismaguncelleAd") as HTMLInputElement).value = calisma.CalismaAd;
        (document.getElementById("calismaguncellePlanBaslangic") as HTMLInputElement).value = calisma.PlanlananBaslangic.toISOString().split("T")[0];
        (document.getElementById("calismaguncellePlanBitis") as HTMLInputElement).value = calisma.PlanlananBitis.toISOString().split("T")[0];
        (document.getElementById("calismaguncelleGercekBaslangic") as HTMLInputElement).value = calisma.GerceklesenBaslangic.toISOString().split("T")[0];
        (document.getElementById("calismaguncelleGercekBitis") as HTMLInputElement).value = calisma.GerceklesenBitis.toISOString().split("T")[0];
        (document.getElementById("calismaguncelleProjeId") as HTMLInputElement).value = calisma.ProjeId.toString();
//(document.getElementById("mevcutCalismaDokumanBilgi") as HTMLElement).innerText = `Mevcut doküman: ${calisma.Dokuman}`;

    } catch (err) {
        alert("Çalışma getirilemedi.");
        console.error("Çalışma getirilemedi. Hata:", err);
    }
};
/*
document.addEventListener("DOMContentLoaded", () => {
    const calismakaydetBtn = document.getElementById("calismakaydetBtn");

    calismakaydetBtn?.addEventListener("click", async () => {
        const idStr = (document.getElementById("calismaguncelleId") as HTMLInputElement).value;
        const id = parseInt(idStr);

        if (isNaN(id)) {
            alert("Geçerli bir Çalışma ID girilmedi!");
            return;
        }
        const formData = new FormData();
        formData.append("CalismaId", (document.getElementById("calismaguncelleId") as HTMLInputElement).value);
        formData.append("CalismaAd", (document.getElementById("calismaguncelleAd") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", (document.getElementById("calismaguncellePlanBaslangic") as HTMLInputElement).value);
        formData.append("PlanlananBitis", (document.getElementById("calismaguncellePlanBitis") as HTMLInputElement).value);
        formData.append("GerceklesenBaslangic", (document.getElementById("calismaguncelleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("calismaguncelleGercekBitis") as HTMLInputElement).value);
        formData.append("ProjeId", (document.getElementById("calismaguncelleProjeId") as HTMLInputElement).value);

        const fileInput = document.getElementById("calismaguncelleDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        try {
            const response = await fetch(`/Calisma/${id}`, {
                method: "PUT",
                body: formData
            });

            if (response.ok) {
                alert("Çalışma güncellendi.");
                location.reload();
            } else {
                const errorText = await response.text();
                alert("Güncelleme başarısız: " + errorText);
                console.error(errorText);
            }
        } catch (err) {
            alert("Güncelleme hatası.");
            console.error(err);
        }
    });
});*/

// Silme fonksiyonu
async function calismaSil(calismaId: number) {
    if (!confirm('Bu çalışmayı silmek istediğinize emin misiniz?')) {
        return;
    }

    try {
        const response = await fetch(`/Calisma/${calismaId}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            alert('Çalışma başarıyla silindi.');
            location.reload();
        } else {
            alert('Silme işlemi başarısız oldu.');
        }
    } catch (error) {
        alert('Sunucu hatası.');
        console.error(error);
    }
}


(window as any).calismaSil = calismaSil;



/*
//çalışma ekle kısmı
document.getElementById("calismaekleBtn")?.addEventListener("click", async () => {
    const formData = new FormData();
    formData.append("CalismaId", (document.getElementById("calismaekleCalismaId") as HTMLInputElement).value);
    formData.append("CalismaAd", (document.getElementById("calismaekleCalismaAd") as HTMLInputElement).value);
    formData.append("ProjeId", (document.getElementById("calismaekleProjeId") as HTMLInputElement).value);
    formData.append("PlanlananBaslangic", (document.getElementById("calismaeklePlanBaslangic") as HTMLInputElement).value);
    formData.append("PlanlananBitis", (document.getElementById("calismaeklePlanBitis") as HTMLInputElement).value);
    formData.append("GerceklesenBaslangic", (document.getElementById("calismaekleGercekBaslangic") as HTMLInputElement).value);
    formData.append("GerceklesenBitis", (document.getElementById("calismaekleGercekBitis") as HTMLInputElement).value);

    const fileInput = document.getElementById("calismaekleDokuman") as HTMLInputElement;
    if (fileInput.files && fileInput.files.length > 0) {
        formData.append("Dokuman", fileInput.files[0]);
    }

    const response = await fetch("/Calisma", {
        method: "POST",
        body: formData
    });

    if (response.ok) {
        alert("Calisma eklendi!");
        location.reload();
    } else {
        const errorText = await response.text();
        console.error("Sunucu hatası:", errorText);
        alert("Ekleme hatası: " + errorText);

    }*
});*/
(window as any).toggleDetay = function (id: string) {
    const detayRow = document.getElementById(id);
    if (detayRow) {
        detayRow.style.display = detayRow.style.display === "none" ? "table-row" : "none";
    }
};



(window as any).initCalisma = initCalisma
