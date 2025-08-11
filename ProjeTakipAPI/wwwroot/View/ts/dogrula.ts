//document.addEventListener("DOMContentLoaded", () => {
//    const onaylaBtn = document.getElementById("onaylaBtn") as HTMLButtonElement;
//    const kodInput = document.getElementById("kodInput") as HTMLInputElement;
//    const hata = document.getElementById("hata") as HTMLParagraphElement;

//    onaylaBtn.addEventListener("click", async () => {
//        const kod = kodInput.value.trim();

//        // giriþ sayfasýnda saklanan bilgiler:
//        const girilenTc = localStorage.getItem("tcNo");
//        const girilenSifre = localStorage.getItem("sifre");

//        if (!girilenTc || !girilenSifre) {
//            hata.textContent = "Oturum bilgisi bulunamadý, tekrar giriþ yapýn.";
//            return;
//        }

//        if (!/^\d{6}$/.test(kod)) {
//            hata.textContent = "Kod 6 haneli bir sayý olmalýdýr.";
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
//                hata.textContent = "Kod yanlýþ veya süresi dolmuþ.";
//            } else {
//                hata.textContent = "Bilinmeyen hata oluþtu.";
//            }
//        } catch (error) {
//            console.error("Hata:", error);
//            hata.textContent = "Sunucuya baðlanýlamadý. Lütfen tekrar deneyin.";
//        }
//    });
//});

