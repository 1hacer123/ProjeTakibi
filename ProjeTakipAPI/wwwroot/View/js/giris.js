"use strict";
async function girisYap() {
    const tcNoInput = document.getElementById("tcNo");
    const sifreInput = document.getElementById("sifre");
    const mesajEl = document.getElementById("mesaj");
    const tcNo = tcNoInput.value.trim();
    const sifre = sifreInput.value.trim();
    // Do�rulamalar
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
            credentials: "include",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ tcNo, sifre }),
        });
        const result = await response.json();
        console.log("Giri� sonucu:", result);
        if (response.ok && result.basariliMi) {
            mesajEl.style.color = "green";
            mesajEl.textContent = result.mesaj || "Giri� ba�ar�l�";
            // Kullan�c�y� direkt ana sayfaya y�nlendir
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
        console.error("Fetch hatas�:", error);
    }
}
