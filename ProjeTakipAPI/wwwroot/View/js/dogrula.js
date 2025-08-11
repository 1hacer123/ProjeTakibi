"use strict";
//document.addEventListener("DOMContentLoaded", () => {
//    const onaylaBtn = document.getElementById("onaylaBtn") as HTMLButtonElement;
//    const kodInput = document.getElementById("kodInput") as HTMLInputElement;
//    const hata = document.getElementById("hata") as HTMLParagraphElement;
//    onaylaBtn.addEventListener("click", async () => {
//        const kod = kodInput.value.trim();
//        // giri� sayfas�nda saklanan bilgiler:
//        const girilenTc = localStorage.getItem("tcNo");
//        const girilenSifre = localStorage.getItem("sifre");
//        if (!girilenTc || !girilenSifre) {
//            hata.textContent = "Oturum bilgisi bulunamad�, tekrar giri� yap�n.";
//            return;
//        }
//        if (!/^\d{6}$/.test(kod)) {
//            hata.textContent = "Kod 6 haneli bir say� olmal�d�r.";
//            return;
//        }
//        try {
//            const response = await fetch("/Kullanici/Dogrula", {
//                method: "POST",
//                headers: {
//                    "Content-Type": "application/json",
//                },
//                credentials: "include", // cookie
//                body: JSON.stringify({ TcNo: girilenTc, Sifre: girilenSifre, Kod: kod })
//            });
//            if (response.ok) {
//                window.location.href = "/view/html/index.html";
//            } else if (response.status === 401) {
//                hata.textContent = "Kod yanl�� veya s�resi dolmu�.";
//            } else {
//                hata.textContent = "Bilinmeyen hata olu�tu.";
//            }
//        } catch (error) {
//            console.error("Hata:", error);
//            hata.textContent = "Sunucuya ba�lan�lamad�. L�tfen tekrar deneyin.";
//        }
//    });
//});
