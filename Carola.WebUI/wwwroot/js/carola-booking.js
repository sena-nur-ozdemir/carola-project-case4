(() => {
    const form = document.getElementById("bookingOcrForm");
    if (!form) return;
    form.addEventListener("submit", () => {
        const button = document.getElementById("bookingOcrButton");
        const progress = document.getElementById("bookingOcrProgress");
        if (button) button.disabled = true;
        if (progress) progress.hidden = false;
    });
    window.addEventListener("pageshow", () => {
        const button = document.getElementById("bookingOcrButton");
        const progress = document.getElementById("bookingOcrProgress");
        if (button) button.disabled = false;
        if (progress) progress.hidden = true;
    });
})();
