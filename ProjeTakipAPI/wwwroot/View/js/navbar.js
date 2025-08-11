"use strict";
document.addEventListener('click', function (e) {
    const target = e.target;
    if (target && target.id === 'cikisBtn') {
        e.preventDefault();
        //View\html\giris.html
        window.location.href = "/View/html/giris.html";
    }
});
