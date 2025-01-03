function getCart() {
    $.ajax({
        url: "/api/Cart/GetCartCount",
        method: "GET",
        success: function (response) {
            console.log("Cart Count:", response);

            // بررسی اینکه response یک عدد معتبر است
            if (typeof response === "number" && !isNaN(response)) {
                $(".badge").text(response); // به‌روزرسانی نشان تعداد سبد خرید
            } else {
                console.error("Invalid response format. Expected a number:", response);
            }
        },
        error: function (xhr) {
            if (xhr.status === 401) {
                window.location.href = "/Account/Login"; // هدایت به صفحه ورود
            } else {
                console.error("Error fetching cart count:", xhr.responseText);
            }
        }
    });
}