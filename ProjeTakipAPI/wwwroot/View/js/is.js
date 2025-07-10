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
    console.log("initIs �al��t�");
    const islisteleBtn = document.getElementById("isListeleBtn");
    if (!islisteleBtn) {
        console.error("Listele butonu bulunamad�.");
        return;
    }
    islisteleBtn.addEventListener("click", async () => {
        try {
            const response = await fetch("/Is");
            const gelenVeri = await response.json();
            const isler = gelenVeri.map((i) => ({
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
    table.border = "1";
    table.innerHTML = `
      <thead>
        <tr>
          <th>Id</th>
          <th>Is Turu</th>
          <th>Ad</th>
          <th>Analiz Dok�man</th>  
          <th>Plan. Baslangic</th>
          <th>Plan. Bitis</th>
          <th>Gercek Baslangic</th>
          <th>Gercek Bitis</th>
          <th>Sure</th>

          <th>Islem</th>
        </tr>
      </thead>
    `;
    const tbody = document.createElement("tbody");
    isler.forEach(i => {
        const row = document.createElement("tr");
        const isTuru = IsTuru[i.TurId];
        row.innerHTML = `
    <td>${i.IsId}</td>

     <td>${isTuru}</td>
    <td>${i.Ad}</td> 
    <td><a href="/dokumanlar/${i.AnalizDokumani}" target="_blank">${i.AnalizDokumani}</a></td>
    <td>${formatDate(i.PlanlananBaslangic)}</td>
    <td>${formatDate(i.PlanlananBitis)}</td>
    <td>${formatDate(i.GerceklesenBaslangic)}</td>
    <td>${formatDate(i.GerceklesenBitis)}</td>
    <td>${i.Sure}</td>

    <td>
      <button onclick="isGetir(${i.IsId})">G�ncelle</button>
      <button onclick="isSil(${i.IsId})">Sil</button> 
    </td>
    `; //projeye de ekleyece�iz
        tbody.appendChild(row);
    });
    table.appendChild(tbody);
    container.appendChild(table);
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
            CalismaId: gelenIs.calismaId
        };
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
//i� ekle k�sm�
/*
getElementById("isEkleBtn")?.addEventListener("click", async () => {
    const planBaslangicInput = document.getElementById("eklePlanBaslangic") as HTMLInputElement;
    const planBitisInput = document.getElementById("eklePlanBitis") as HTMLInputElement;


    const planBaslangic = new Date(planBaslangicInput.value);
    const planBitis = new Date(planBitisInput.value);

    if (planBitis < planBaslangic) {
        alert("Planlanan biti� tarihi ba�lang��tan �nce olamaz!");
        return;
    }

    const formData = new FormData();

    formData.append("Ad", (document.getElementById("ekleAd") as HTMLInputElement).value);
    formData.append("TurId", (document.getElementById("ekleTurId") as HTMLInputElement).value);
    formData.append("PlanlananBaslangic", planBaslangicInput.value);
    formData.append("PlanlananBitis", planBitisInput.value);
    formData.append("GerceklesenBaslangic", (document.getElementById("ekleGercekBaslangic") as HTMLInputElement).value);
    formData.append("GerceklesenBitis", (document.getElementById("ekleGercekBitis") as HTMLInputElement).value);
    formData.append("Sure", (document.getElementById("ekleSure") as HTMLInputElement).value);

    const fileInput = document.getElementById("ekleAnalizDokuman") as HTMLInputElement;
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
    } else {
        const errorText = await res.text();
        alert("Ekleme hatas�:\n" + errorText);
        console.error(errorText);
    }
});*/
