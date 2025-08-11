import { formatDate } from './formatDate.js';
var IsTuru;
(function (IsTuru) {
    IsTuru[IsTuru["Analiz"] = 0] = "Analiz";
    IsTuru[IsTuru["Test"] = 1] = "Test";
    IsTuru[IsTuru["Yazilim"] = 2] = "Yazilim";
    IsTuru[IsTuru["Destek"] = 3] = "Destek";
})(IsTuru || (IsTuru = {}));
window.toggleIsEkleForm = function () {
    const form = document.getElementById("isEkleForm");
    if (form) {
        form.style.display = (form.style.display === "none") ? "block" : "none";
    }
};
//�� L�STELE
export function initIs() {
    kisileriGetir();
    console.log("initIs �al��t�");
    const islisteleBtn = document.getElementById("isListeleBtn");
    if (!islisteleBtn) {
        console.error("Listele butonu bulunamad�.");
        return;
    }
    islisteleBtn.addEventListener("click", async () => {
        try {
            const response = await fetch("/Is");
            if (!response.ok) {
                alert("��ler al�namad�.");
                return;
            }
            const gelenVeri = await response.json();
            const isler = gelenVeri.map((i) => ({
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
        }
        catch (err) {
            console.error("��ler al�n�rken hata:", err);
        }
    });
    //ekle i�in ekledik
    const isEkleBtn = document.getElementById("isEkleBtn");
    isEkleBtn === null || isEkleBtn === void 0 ? void 0 : isEkleBtn.addEventListener("click", async () => {
        const planBaslangicInput = document.getElementById("eklePlanBaslangic");
        const planBitisInput = document.getElementById("eklePlanBitis");
        const planBaslangic = new Date(planBaslangicInput.value);
        const planBitis = new Date(planBitisInput.value);
        if (planBitis < planBaslangic) {
            alert("Planlanan biti� tarihi ba�lang��tan �nce olamaz!");
            return;
        }
        const formData = new FormData();
        if (!isEkleBtn) {
            console.error("i� ekle butonuna ula��lmad�");
        }
        formData.append("Ad", document.getElementById("ekleAd").value);
        formData.append("TurId", document.getElementById("ekleTurId").value);
        formData.append("PlanlananBaslangic", planBaslangicInput.value);
        formData.append("PlanlananBitis", planBitisInput.value);
        formData.append("GerceklesenBaslangic", document.getElementById("ekleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("ekleGercekBitis").value);
        formData.append("Sure", document.getElementById("ekleSure").value);
        formData.append("CalismaId", document.getElementById("eklecalismaId").value);
        formData.append("KisiId", document.getElementById("eklekisiId").value);
        const fileInput = document.getElementById("ekleAnalizDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        const res = await fetch("/Is", {
            method: "POST",
            body: formData
        });
        if (res.ok) {
            alert("�� eklendi!");
            location.reload();
        }
        else {
            const errorText = await res.text();
            alert("Ekleme hatas�:\n" + errorText);
            console.error(errorText);
        }
    });
    //g�ncelle kaydet k�sm�
    const isGuncelleBtn = document.getElementById("isGuncelleBtn");
    isGuncelleBtn === null || isGuncelleBtn === void 0 ? void 0 : isGuncelleBtn.addEventListener("click", async () => {
        const idStr = document.getElementById("isguncelleId").value;
        const planBaslangicStr = document.getElementById("isguncellePlanBaslangic").value;
        const planBitisStr = document.getElementById("isguncellePlanBitis").value;
        const planBaslangic = new Date(planBaslangicStr);
        const planBitis = new Date(planBitisStr);
        if (planBitis < planBaslangic) {
            alert("Planlanan biti� tarihi ba�lang��tan �nce olamaz!");
            return;
        }
        if (!isGuncelleBtn) {
            console.error("Kaydet Butonu bulunamad�.");
        }
        const id = parseInt(idStr);
        if (isNaN(id)) {
            alert("ge�erli �d girilmedii");
        }
        const formData = new FormData();
        formData.append("Ad", document.getElementById("isguncelleAd").value);
        formData.append("TurId", document.getElementById("isguncelleTurId").value);
        formData.append("PlanlananBaslangic", planBaslangicStr);
        formData.append("PlanlananBitis", planBitisStr);
        formData.append("GerceklesenBaslangic", document.getElementById("isguncelleGercekBaslangic").value);
        formData.append("GerceklesenBitis", document.getElementById("isguncelleGercekBitis").value);
        formData.append("Sure", document.getElementById("isguncelleSure").value);
        formData.append("CalismaId", document.getElementById("isguncelleCalismaId").value);
        formData.append("KisiId", document.getElementById("isguncelleKisiId").value);
        const fileInput = document.getElementById("isguncelleAnalizDokuman");
        if (fileInput.files && fileInput.files.length > 0) {
            formData.append("Dokuman", fileInput.files[0]);
        }
        try {
            const res = await fetch(`/Is/${idStr}`, {
                method: "PUT",
                body: formData
            });
            if (res.ok) {
                alert("�� g�ncellendi!");
                location.reload();
            }
            else {
                const hataMesaji = await res.text();
                alert("G�ncelleme hatas�!");
                console.error("Sunucu hatas�:", hataMesaji);
            }
        }
        catch (error) {
            console.error("Hata olu�tu:", error);
        }
    });
}
function isleriGoster(isler) {
    const container = document.getElementById("isAlani");
    container.innerHTML = "";
    const table = document.createElement("table");
    table.className = "table"; // �nemli: CSS�teki tablo stillerini uygula
    const thead = document.createElement("thead");
    thead.innerHTML = `
        <tr class="table-header-row">
            <th class="table-header-cell">Id</th>
            <th class="table-header-cell">Kisi</th>
            <th class="table-header-cell"Is Turu</th>
            <th class="table-header-cell">Ad</th>
            <th class="table-header-cell">Analiz Dokumani</th>
            <th class="table-header-cell">Plan. Baslangic</th>
            <th class="table-header-cell">Plan. Bitis</th>
            <th class="table-header-cell">Ger�ek Baslangic</th>
            <th class="table-header-cell">Gercek Bitis</th>
            <th class="table-header-cell">Sure</th>
            <th class="table-header-cell">Islem</th>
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
                <button onclick="isGetir(${i.IsId}})" class="btn btn-success">Guncelle</button>
                <button onclick="isSil(${i.IsId})" class="btn btn-danger">Sil</button>
            </td>
        `;
        tbody.appendChild(row);
    });
    table.appendChild(tbody);
    container.appendChild(table);
}
let kisiler = [];
async function kisileriGetir() {
    try {
        const response = await fetch("/Kisi");
        const data = await response.json();
        kisiler = data.map((k) => ({
            KisiId: k.kisiId,
            Isim: k.isim
        }));
    }
    catch (err) {
        console.error("Ki�iler al�namad�", err);
    }
}
function kisiAdiniBul(kisiId) {
    const kisi = kisiler.find(k => k.KisiId === kisiId);
    return kisi ? kisi.Isim : "Bilinmiyor";
}
//G�NCELLE
window.isGetir = async function (id) {
    try {
        const response = await fetch(`/Is/${id}`);
        if (!response.ok) {
            const hataMesaji = await response.text();
            throw new Error(hataMesaji);
        }
        const gelenIs = await response.json();
        console.log("Gelen i� (ham):", gelenIs);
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
        const calismaInput = document.getElementById("isguncelleCalismaId");
        if (calismaInput && is.CalismaId !== undefined && is.CalismaId !== null) {
            calismaInput.value = is.CalismaId.toString();
        }
        else {
            console.warn("CalismaId veya input bulunamad�");
        }
        const kisiInput = document.getElementById("isguncelleKisiId");
        if (kisiInput && is.KisiId !== undefined && is.KisiId !== null) {
            kisiInput.value = is.KisiId.toString();
        }
        else {
            console.warn("KisiId veya input bulunamad�");
        }
        const form = document.getElementById("isguncelleFormAlani");
        form.style.display = "block";
        document.getElementById("isguncelleId").value = is.IsId.toString();
        document.getElementById("isguncelleTurId").value = is.TurId.toString();
        document.getElementById("isguncelleAd").value = is.Ad;
        document.getElementById("mevcutDokumanBilgi").innerText = `Mevcut dosya: ${is.AnalizDokumani}`;
        document.getElementById("isguncellePlanBaslangic").value = is.PlanlananBaslangic.toISOString().split("T")[0];
        document.getElementById("isguncellePlanBitis").value = is.PlanlananBitis.toISOString().split("T")[0];
        document.getElementById("isguncelleGercekBaslangic").value = is.GerceklesenBaslangic.toISOString().split("T")[0];
        document.getElementById("isguncelleGercekBitis").value = is.GerceklesenBitis.toISOString().split("T")[0];
        document.getElementById("isguncelleSure").value = is.Sure.toString();
        document.getElementById("isguncelleCalismaId").value = is.CalismaId.toString();
        document.getElementById("isguncelleKisiId").value = is.KisiId.toString(); //hata al�yorolabiriz
    }
    catch (err) {
        alert("�� getirilemedi.");
        console.error("�� getirilemedi. Hata:", err);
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
            alert("Planlanan biti� tarihi ba�lang��tan �nce olamaz!");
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
                alert("�� g�ncellendi!");
                location.reload();
            } else {
                const hataMesaji = await res.text();
                alert("G�ncelleme hatas�!");
                console.error("Sunucu hatas�:", hataMesaji);
            }
        } catch (error) {
            console.error("Hata olu�tu:", error);
        }
    });
});
*/
////S�LMEE KISMI 
async function isSil(isId) {
    if (!confirm('Bu i�i silmek istedi�ine emin misin?')) {
        return;
    }
    try {
        const response = await fetch(`/Is/${isId}`, {
            method: 'DELETE'
        });
        if (response.ok) {
            alert('�� ba�ar�yla silindi.');
        }
        else {
            alert('Silme i�lemi ba�ar�s�z oldu.');
        }
    }
    catch (error) {
        alert('Sunucuya ba�lan�rken hata olu�tu.');
    }
}
window.initIs = initIs;
window.isSil = isSil;
