"use strict";
async function girisYap() {
    const tcNoInput = document.getElementById("tcNo");
    const sifreInput = document.getElementById("sifre");
    const mesajEl = document.getElementById("mesaj");
    const tcNo = tcNoInput.value.trim();
    const sifre = sifreInput.value.trim();
    if (tcNo.length !== 11) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "L�tfen ge�erli 11 haneli TC Kimlik No giriniz.";
        return;
    }
    if (sifre.length === 0) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "�ifre bo� olamaz.";
        return;
    }
    try {
        const response = await fetch("/Kullanici/Giris", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ tcNo, sifre }),
        });
        const result = await response.json();
        if (response.ok && result.basariliMi) {
            mesajEl.style.color = "green";
            mesajEl.textContent = `Ho� geldin, ${result.adSoyad}`;
            //if else eklenmeli id=0 yt id=1,2,3 ayt id=5 admin
            setTimeout(() => {
                window.location.href = "/view/html/index.html";
            }, 1000);
        }
        else {
            mesajEl.style.color = "red";
            mesajEl.textContent = result.mesaj || "Giri� ba�ar�s�z.";
        }
    }
    catch (error) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "Sunucuya ba�lan�rken hata olu�tu.";
        console.error(error);
    }
}
