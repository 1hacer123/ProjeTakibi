async function girisYap() {
    const tcNoInput = document.getElementById("tcNo") as HTMLInputElement;
    const sifreInput = document.getElementById("sifre") as HTMLInputElement;
    const mesajEl = document.getElementById("mesaj")!;

    const tcNo = tcNoInput.value.trim();
    const sifre = sifreInput.value.trim();

    // Doðrulamalar
    if (tcNo.length !== 11) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "Lütfen geçerli 11 haneli TC Kimlik No giriniz.";
        return;
    }
    if (sifre.length === 0) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "Þifre boþ olamaz.";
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
        console.log("Giriþ sonucu:", result);

        if (response.ok && result.basariliMi) {
            mesajEl.style.color = "green";
            mesajEl.textContent = result.mesaj || "Giriþ baþarýlý";

            // Kullanýcýyý direkt ana sayfaya yönlendir
            setTimeout(() => {
                window.location.href = "/view/html/index.html";
            }, 1000);
        } else {
            mesajEl.style.color = "red";
            mesajEl.textContent = result.mesaj || "Giriþ baþarýsýz.";
        }
    } catch (error) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "Sunucuya baðlanýrken hata oluþtu.";
        console.error("Fetch hatasý:", error);
    }
}
