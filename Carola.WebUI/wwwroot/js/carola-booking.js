(() => {
    const form = document.getElementById("bookingOcrForm");
    if (!form) return;

    const apply = document.getElementById("previewCoupon");
    const code = form.elements.CouponCode;
    const email = form.elements.Email;
    const status = document.getElementById("couponStatus");
    const breakdown = document.getElementById("couponBreakdown");
    const total = document.getElementById("rentalTotal");
    const daily = document.getElementById("dailyRate");
    const initialTotal = total.textContent;
    const initialDaily = daily.textContent;
    const money = value => "₺" + value.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    let version = 0;

    function clearPreview() {
        version++;
        breakdown.hidden = true;
        total.textContent = initialTotal;
        daily.textContent = initialDaily;
        document.getElementById("totalLabel").textContent = "Total";
        status.textContent = "";
        apply.disabled = false;
    }

    apply.hidden = false;
    code.addEventListener("input", clearPreview);
    email.addEventListener("input", clearPreview);
    window.addEventListener("pageshow", event => { if (event.persisted) clearPreview(); });
    apply.addEventListener("click", async () => {
        clearPreview();
        if (!email.reportValidity()) return;
        if (!code.value.trim()) {
            status.textContent = "Enter a coupon code.";
            code.focus();
            return;
        }
        const current = version;
        apply.disabled = true;
        status.textContent = "Checking coupon…";
        // Never include the licence image in a price preview.
        const body = new URLSearchParams();
        for (const name of ["CarId", "PickupDate", "ReturnDate", "Email", "CouponCode", "__RequestVerificationToken"])
            body.set(name, form.elements[name].value);
        try {
            const response = await fetch(apply.dataset.url, { method: "POST", body });
            if (current !== version) return;
            if (!response.ok) {
                status.textContent = response.status === 429 ? "Please wait a minute before retrying."
                    : "Coupon unavailable. Check the code, email and rental dates.";
                return;
            }
            const quote = await response.json();
            if (current !== version) return;
            document.getElementById("originalTotal").textContent = money(quote.originalTotal);
            document.getElementById("discountAmount").textContent = "−" + money(quote.discountAmount);
            document.getElementById("totalLabel").textContent = "Discounted total";
            daily.textContent = money(quote.dailyPrice);
            total.textContent = money(quote.totalPrice);
            breakdown.hidden = false;
            status.textContent = "Coupon applied. You save " + money(quote.discountAmount)
                + ". Total: " + money(quote.totalPrice) + ". Driver details will be checked at review.";
        } catch {
            if (current === version) status.textContent = "Unable to check the coupon. Please try again.";
        } finally {
            if (current === version) apply.disabled = false;
        }
    });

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
