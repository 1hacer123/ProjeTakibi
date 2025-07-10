async function girisYap() {
    const tcNoInput = document.getElementById("tcNo") as HTMLInputElement;
    const sifreInput = document.getElementById("sifre") as HTMLInputElement;
    const mesajEl = document.getElementById("mesaj")!;

    const tcNo = tcNoInput.value.trim();
    const sifre = sifreInput.value.trim();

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
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ tcNo, sifre }),
        });

        const result = await response.json();

        if (response.ok && result.basariliMi) {
            mesajEl.style.color = "green";
            mesajEl.textContent = `Hoþ geldin, ${result.adSoyad}`;
            //if else eklenmeli id=0 yt id=1,2,3 ayt id=5 admin
            setTimeout(() => {//beklet
                window.location.href = "/view/html/index.html";
            }, 1000);
        } else {
            mesajEl.style.color = "red";
            mesajEl.textContent = result.mesaj || "Giriþ baþarýsýz.";
        }
    } catch (error) {
        mesajEl.style.color = "red";
        mesajEl.textContent = "Sunucuya baðlanýrken hata oluþtu.";
        console.error(error);
    }
}
