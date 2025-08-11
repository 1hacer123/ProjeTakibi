

interface Kullanici {
    kullaniciId: number;
    tcNo: string;
    adSoyad: string;
    rolId: number;
    rolAdi: string;  
}



interface CurrentUserResponse {
    kullaniciId: string;
    rolId: string;
    kullaniciAdi: string;
    email: string;
    isAuthenticated: boolean;
}

export function initProfil(): void {
    console.log("initProfil çaðrýldý");

    // Ýlk olarak mevcut kullanýcý bilgilerini al
    fetch('/Kullanici/Current')
        .then(response => {
            console.log("Current user response status:", response.status);
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }
            return response.json();
        })
        .then((currentUser: CurrentUserResponse) => {
            console.log("Mevcut kullanýcý:", currentUser);

            // Kullanýcý oturumu kontrolü
            if (!currentUser.isAuthenticated || !currentUser.kullaniciId) {
                alert("Kullanýcý oturumu bulunamadý.");
                window.location.href = '/login'; // Login sayfasýna yönlendir
                return;
            }

            // Kullanýcý detaylarýný al
            const kullaniciId = currentUser.kullaniciId;
            return fetch(`/Kullanici/${kullaniciId}`);
        })
        .then(response => {
            if (!response) return; // Önceki adýmda return edilmiþse

            console.log("User details response status:", response.status);
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }
            return response.json();
        })
        .then((data: Kullanici) => {
            if (!data) return; // Önceki adýmda return edilmiþse

            console.log("Kullanýcý verisi:", data);

            // DOM elementlerini güncelle
            const adSoyadElement = document.getElementById("adSoyad") as HTMLElement;
            const tcNoElement = document.getElementById("tcNo") as HTMLElement;
            const rolAdiElement = document.getElementById("rolAdi") as HTMLElement;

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
            console.error("Detaylý hata:", error);
            alert("Profil bilgileri yüklenirken hata oluþtu: " + error.message);
        });
}
(window as any).initProfil = initProfil;