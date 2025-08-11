import { formatDate } from './formatDate.js';



interface Is {
    IsId: number;
    KisiId: number;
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

enum IsTuru {
    Analiz = 0,
    Test = 1,
    Yazilim = 2,
    Destek = 3
}

declare global {
    interface Window {
        toggleIsEkleForm: () => void;
        isGuncelle: (id: number) => void;
        isSil: (id: number) => void;
        toggleDetay: (id: string) => void;
        initIs: () => void;

    }
}
window.toggleIsEkleForm = function () {
    const form = document.getElementById("isEkleForm");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};

//ÝÞ LÝSTELE
export function initIs() {
    kisileriGetir();
    console.log("initIs çalýþtý");
    const islisteleBtn = document.getElementById("isListeleBtn") as HTMLButtonElement;
    if (!islisteleBtn) {
        console.error("Listele butonu bulunamadý.");
        return;
    }

   
    islisteleBtn.addEventListener("click", async () => {
        try {
            
            const response = await fetch("/Is");
            if (!response.ok) {
                alert("Ýþler alýnamadý.");
                return;
            }

            const gelenVeri = await response.json();

            const isler: Is[] = gelenVeri.map((i: any) => ({
                IsId: i.isId,
                KisiId: i.kisiId,
                Ad: i.ad,
                TurId: i.turId,
                Sure: i.sure,
                AnalizDokumani: i.analizDokumani,
                PlanlananBaslangic: new Date(i.planlananBaslangic),
                PlanlananBitis: new Date(i.planlananBitis),
                GerceklesenBaslangic: new Date(i.gerceklesenBaslangic),
                GerceklesenBitis: new Date(i.gerceklesenBitis),
                CalismaId: i.calismaId,
            }));

            isleriGoster(isler);
        } catch (err) {
            console.error("Ýþler alýnýrken hata:", err);
        }
    });
    //ekle için ekledik
    const isEkleBtn = document.getElementById("isEkleBtn") as HTMLButtonElement;
    isEkleBtn?.addEventListener("click", async () => {
        const planBaslangicInput = document.getElementById("eklePlanBaslangic") as HTMLInputElement;
        const planBitisInput = document.getElementById("eklePlanBitis") as HTMLInputElement;


        const planBaslangic = new Date(planBaslangicInput.value);
        const planBitis = new Date(planBitisInput.value);

        if (planBitis < planBaslangic) {
            alert("Planlanan bitiþ tarihi baþlangýçtan önce olamaz!");
            return;
        }
        const formData = new FormData();
        if (!isEkleBtn) {
            console.error("iþ ekle butonuna ulaþýlmadý")
        }


        formData.append("Ad", (document.getElementById("ekleAd") as HTMLInputElement).value);
        formData.append("TurId", (document.getElementById("ekleTurId") as HTMLInputElement).value);
        formData.append("PlanlananBaslangic", planBaslangicInput.value);
        formData.append("PlanlananBitis", planBitisInput.value);
        formData.append("GerceklesenBaslangic", (document.getElementById("ekleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("ekleGercekBitis") as HTMLInputElement).value);
        formData.append("Sure", (document.getElementById("ekleSure") as HTMLInputElement).value);
        formData.append("CalismaId", (document.getElementById("eklecalismaId") as HTMLInputElement).value);
        formData.append("KisiId", (document.getElementById("eklekisiId") as HTMLInputElement).value); 
        const fileInput = document.getElementById("ekleAnalizDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        const res = await fetch("/Is", {
            method: "POST",
            body: formData
        });

        if (res.ok) {
            alert("Ýþ eklendi!");
            location.reload();
        } else {
            const errorText = await res.text();
            alert("Ekleme hatasý:\n" + errorText);
            console.error(errorText);
        }
    });
    //güncelle kaydet kýsmý
    const isGuncelleBtn = document.getElementById("isGuncelleBtn") as HTMLButtonElement;
    isGuncelleBtn?.addEventListener("click", async () => {
        const idStr = (document.getElementById("isguncelleId") as HTMLInputElement).value;

        const planBaslangicStr = (document.getElementById("isguncellePlanBaslangic") as HTMLInputElement).value;
        const planBitisStr = (document.getElementById("isguncellePlanBitis") as HTMLInputElement).value;

        const planBaslangic = new Date(planBaslangicStr);
        const planBitis = new Date(planBitisStr);

        if (planBitis < planBaslangic) {
            alert("Planlanan bitiþ tarihi baþlangýçtan önce olamaz!");
            return;
        }
        if (!isGuncelleBtn) {
            console.error("Kaydet Butonu bulunamadý.")
        }
        const id = parseInt(idStr)
        if (isNaN(id)) {
            alert("geçerli ýd girilmedii")
        }

        const formData = new FormData();

        formData.append("Ad", (document.getElementById("isguncelleAd") as HTMLInputElement).value);
        formData.append("TurId", (document.getElementById("isguncelleTurId") as HTMLSelectElement).value);
        formData.append("PlanlananBaslangic", planBaslangicStr);
        formData.append("PlanlananBitis", planBitisStr);
        formData.append("GerceklesenBaslangic", (document.getElementById("isguncelleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("isguncelleGercekBitis") as HTMLInputElement).value);
        formData.append("Sure", (document.getElementById("isguncelleSure") as HTMLInputElement).value);
        formData.append("CalismaId", (document.getElementById("isguncelleCalismaId") as HTMLInputElement).value);
        formData.append("KisiId", (document.getElementById("isguncelleKisiId") as HTMLInputElement).value); 


        const fileInput = document.getElementById("isguncelleAnalizDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        try {
            const res = await fetch(`/Is/${idStr}`, {
                method: "PUT",
                body: formData
            });

            if (res.ok) {
                alert("Ýþ güncellendi!");
                location.reload();
            } else {
                const hataMesaji = await res.text();
                alert("Güncelleme hatasý!");
                console.error("Sunucu hatasý:", hataMesaji);
            }
        } catch (error) {
            console.error("Hata oluþtu:", error);
        }

    });


}


function isleriGoster(isler: Is[]) {
    const container = document.getElementById("isAlani")!;
    container.innerHTML = "";

    const table = document.createElement("table");
    table.className = "table"; // Önemli: CSS’teki tablo stillerini uygula

    const thead = document.createElement("thead");
    thead.innerHTML = `
        <tr class="table-header-row">
            <th class="table-header-cell">Id</th>
            <th class="table-header-cell">Kiþi</th>
            <th class="table-header-cell">Ýþ Türü</th>
            <th class="table-header-cell">Ad</th>
            <th class="table-header-cell">Analiz Dokümaný</th>
            <th class="table-header-cell">Plan. Baþlangýç</th>
            <th class="table-header-cell">Plan. Bitiþ</th>
            <th class="table-header-cell">Gerçek Baþlangýç</th>
            <th class="table-header-cell">Gerçek Bitiþ</th>
            <th class="table-header-cell">Süre</th>
            <th class="table-header-cell">Ýþlem</th>
        </tr>
    `;
    table.appendChild(thead);

    const tbody = document.createElement("tbody");

    isler.forEach(i => {
        const row = document.createElement("tr");
        row.className = "table-row";

        const isTuru = IsTuru[i.TurId];

        row.innerHTML = `
            <td class="table-cell">${i.IsId}</td>
            <td class="table-cell">${kisiAdiniBul(i.KisiId)}</td>
            <td class="table-cell">${isTuru}</td>
            <td class="table-cell">${i.Ad}</td>
            <td class="table-cell">${i.AnalizDokumani}</td>
            <td class="table-cell">${formatDate(i.PlanlananBaslangic)}</td>
            <td class="table-cell">${formatDate(i.PlanlananBitis)}</td>
            <td class="table-cell">${formatDate(i.GerceklesenBaslangic)}</td>
            <td class="table-cell">${formatDate(i.GerceklesenBitis)}</td>
            <td class="table-cell">${i.Sure}</td>
        
             <td class="table-cell">
                <button onclick="isGetir(${i.IsId}})" class="btn btn-success">Güncelle</button>
                <button onclick="isSil(${i.IsId})" class="btn btn-danger">Sil</button>
            </td>
        `;

        tbody.appendChild(row);
    });

    table.appendChild(tbody);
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
        console.error("Kiþiler alýnamadý", err);
    }
}

function kisiAdiniBul(kisiId: number): string {
    const kisi = kisiler.find(k => k.KisiId === kisiId);
    return kisi ? kisi.Isim : "Bilinmiyor";
}


//GÜNCELLE
(window as any).isGetir = async function (id: number) {
    try {
        const response = await fetch(`/Is/${id}`);
        if (!response.ok) {
            const hataMesaji = await response.text();
            throw new Error(hataMesaji);
        }

        const gelenIs = await response.json();
        console.log("Gelen iþ (ham):", gelenIs); 

       
        const is = {
            IsId: gelenIs.isId,
            Ad: gelenIs.ad,
            TurId: gelenIs.turId,
            AnalizDokumani: gelenIs.analizDokumani,
            PlanlananBaslangic: new Date(gelenIs.planlananBaslangic),
            PlanlananBitis: new Date(gelenIs.planlananBitis),
            GerceklesenBaslangic: new Date(gelenIs.gerceklesenBaslangic),
            GerceklesenBitis: new Date(gelenIs.gerceklesenBitis),
            Sure: gelenIs.sure,
            CalismaId: gelenIs.calismaId,
            KisiId: gelenIs.kisiId,

        };
        console.log("CalismaId:", is.CalismaId);
        console.log("KisiId:", is.KisiId);
        console.log("Calisma input:", document.getElementById("isguncelleCalismaId"));
        console.log("Kisi input:", document.getElementById("isguncelleKisiId"));

        const calismaInput = document.getElementById("isguncelleCalismaId") as HTMLInputElement | null;
        if (calismaInput && is.CalismaId !== undefined && is.CalismaId !== null) {
            calismaInput.value = is.CalismaId.toString();
        } else {
            console.warn("CalismaId veya input bulunamadý");
        }

        const kisiInput = document.getElementById("isguncelleKisiId") as HTMLInputElement | null;
        if (kisiInput && is.KisiId !== undefined && is.KisiId !== null) {
            kisiInput.value = is.KisiId.toString();
        } else {
            console.warn("KisiId veya input bulunamadý");
        }

        const form = document.getElementById("isguncelleFormAlani") as HTMLElement;
        form.style.display = "block";

        (document.getElementById("isguncelleId") as HTMLInputElement).value = is.IsId.toString();
        (document.getElementById("isguncelleTurId") as HTMLSelectElement).value = is.TurId.toString();
        (document.getElementById("isguncelleAd") as HTMLInputElement).value = is.Ad;
        (document.getElementById("mevcutDokumanBilgi") as HTMLElement).innerText = `Mevcut dosya: ${is.AnalizDokumani}`;
        (document.getElementById("isguncellePlanBaslangic") as HTMLInputElement).value = is.PlanlananBaslangic.toISOString().split("T")[0];
        (document.getElementById("isguncellePlanBitis") as HTMLInputElement).value = is.PlanlananBitis.toISOString().split("T")[0];
        (document.getElementById("isguncelleGercekBaslangic") as HTMLInputElement).value = is.GerceklesenBaslangic.toISOString().split("T")[0];
        (document.getElementById("isguncelleGercekBitis") as HTMLInputElement).value = is.GerceklesenBitis.toISOString().split("T")[0];
        (document.getElementById("isguncelleSure") as HTMLInputElement).value = is.Sure.toString();
        (document.getElementById("isguncelleCalismaId") as HTMLInputElement).value = is.CalismaId.toString();
        (document.getElementById("isguncelleKisiId") as HTMLInputElement).value = is.KisiId.toString();//hata alýyorolabiriz


    } catch (err) {
        alert("Ýþ getirilemedi.");
        console.error("Ýþ getirilemedi. Hata:", err);
    }
};
/*
document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("isGuncelleBtn")?.addEventListener("click", async () => {
        const idStr = (document.getElementById("isguncelleId") as HTMLInputElement).value;

        const planBaslangicStr = (document.getElementById("isguncellePlanBaslangic") as HTMLInputElement).value;
        const planBitisStr = (document.getElementById("isguncellePlanBitis") as HTMLInputElement).value;

        const planBaslangic = new Date(planBaslangicStr);
        const planBitis = new Date(planBitisStr);

        if (planBitis < planBaslangic) {
            alert("Planlanan bitiþ tarihi baþlangýçtan önce olamaz!");
            return;
        }

        const formData = new FormData();

        formData.append("Ad", (document.getElementById("isguncelleAd") as HTMLInputElement).value);
        formData.append("TurId", (document.getElementById("isguncelleTurId") as HTMLSelectElement).value);
        formData.append("PlanlananBaslangic", planBaslangicStr);
        formData.append("PlanlananBitis", planBitisStr);
        formData.append("GerceklesenBaslangic", (document.getElementById("isguncelleGercekBaslangic") as HTMLInputElement).value);
        formData.append("GerceklesenBitis", (document.getElementById("isguncelleGercekBitis") as HTMLInputElement).value);
        formData.append("Sure", (document.getElementById("isguncelleSure") as HTMLInputElement).value);

        const fileInput = document.getElementById("isguncelleAnalizDokuman") as HTMLInputElement;
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }

        try {
            const res = await fetch(`/Is/${idStr}`, {
                method: "PUT",
                body: formData
            });

            if (res.ok) {
                alert("Ýþ güncellendi!");
                location.reload();
            } else {
                const hataMesaji = await res.text();
                alert("Güncelleme hatasý!");
                console.error("Sunucu hatasý:", hataMesaji);
            }
        } catch (error) {
            console.error("Hata oluþtu:", error);
        }
    });
});
*/

////SÝLMEE KISMI 
async function isSil(isId: number) {
    if (!confirm('Bu iþi silmek istediðine emin misin?')) {
        return;
    }

    try {
        const response = await fetch(`/Is/${isId}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            alert('Ýþ baþarýyla silindi.');

        } else {
            alert('Silme iþlemi baþarýsýz oldu.');
        }
    } catch (error) {
        alert('Sunucuya baðlanýrken hata oluþtu.');
    }
}

(window as any).initIs = initIs;
(window as any).isSil = isSil;
