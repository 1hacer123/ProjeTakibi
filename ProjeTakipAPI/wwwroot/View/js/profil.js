export function initProfil() {
    console.log("initProfil �a�r�ld�");
    // �lk olarak mevcut kullan�c� bilgilerini al
    fetch('/Kullanici/Current')
        .then(response => {
        console.log("Current user response status:", response.status);
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
        return response.json();
    })
        .then((currentUser) => {
        console.log("Mevcut kullan�c�:", currentUser);
        // Kullan�c� oturumu kontrol�
        if (!currentUser.isAuthenticated || !currentUser.kullaniciId) {
            alert("Kullan�c� oturumu bulunamad�.");
            window.location.href = '/login'; // Login sayfas�na y�nlendir
            return;
        }
        // Kullan�c� detaylar�n� al
        const kullaniciId = currentUser.kullaniciId;
        return fetch(`/Kullanici/${kullaniciId}`);
    })
        .then(response => {
        if (!response)
            return; // �nceki ad�mda return edilmi�se
        console.log("User details response status:", response.status);
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
        return response.json();
    })
        .then((data) => {
        if (!data)
            return; // �nceki ad�mda return edilmi�se
        console.log("Kullan�c� verisi:", data);
        // DOM elementlerini g�ncelle
        const adSoyadElement = document.getElementById("adSoyad");
        const tcNoElement = document.getElementById("tcNo");
        const rolAdiElement = document.getElementById("rolAdi");
        if (adSoyadElement && data.adSoyad) {
            adSoyadElement.textContent = data.adSoyad;
        }
        if (tcNoElement && data.tcNo) {
            tcNoElement.textContent = data.tcNo;
        }
        if (rolAdiElement && data.rolAdi) {
            rolAdiElement.textContent = data.rolAdi;
        }
    })
        .catch(error => {
        console.error("Detayl� hata:", error);
        alert("Profil bilgileri y�klenirken hata olu�tu: " + error.message);
    });
}
window.initProfil = initProfil;
