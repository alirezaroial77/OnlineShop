$(document).ready(function () {
    // تابع بارگذاری محصولات
    function loadProducts() {
        $.ajax({
            url: '/api/main/GetProducts',
            type: 'GET',
            dataType: 'json',
            success: function (products) {
                var productContainer = $('#productContainer');
                productContainer.empty();

                products.forEach(function (product) {
                    var productVariant = product.productVariantList[0];
                    var imageUrl = (productVariant.listImages && productVariant.listImages.length > 0 && productVariant.listImages[0].imageUrl)
                        ? productVariant.listImages[0].imageUrl
                        : 'https://dummyimage.com/450x300/dee2e6/6c757d.jpg';

                    var productCard = `
                        <div class="col mb-5">
                            <div class="card h-100">
                                <img class="card-img-top" src="${imageUrl}" alt="Product Image" />
                                <div class="card-body p-4">
                                    <div class="text-center">
                                        <h5 class="fw-bolder">${product.name}</h5>
                                        ${product.price} تومان
                                    </div>
                                </div>
                                <div class="card-footer p-4 pt-0 border-top-0 bg-transparent">
                                    <div class="text-center">
                                        <button class="btn btn-outline-dark mt-auto" onclick="addToCart('${productVariant.id}', '${product.id}')">Add to cart</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                        `;
                    productContainer.append(productCard);
                });
            },
            error: function () {
                alert('Failed to load products.');
            }
        });
    }

    // تابع برای افزودن به سبد خرید
    window.addToCart = function (variantId, productId) {
        $.ajax({
            url: '/api/cart/GetCart',
            type: 'GET',
            success: function (cart) {
                if (!cart.cartItems || cart.cartItems.length === 0) {
                    // سبد خرید خالی است، محصول را اضافه می‌کنیم
                    $.ajax({
                        url: '/api/cart/AddCart',
                        type: 'POST',
                        data: JSON.stringify({ VarientId: variantId, Quantity: 1 }),
                        contentType: 'application/json',
                        success: function (response) {
                            alert('Product added to cart.');
                            getCart();
                        },
                        error: function (xhr) {
                            if (xhr.status === 401) {
                                // هدایت به صفحه ورود
                                window.location.href = '/Identity/Account/Login';
                            } else {
                                alert('Failed to add product to cart.');
                            }
                        }
                    });
                } else {
                    // سبد خرید حاوی محصولات است، بررسی می‌کنیم که آیا محصول در سبد هست یا نه
                    var productInCart = cart.cartItems.some(item => item.variantId === variantId);
                    if (productInCart) {
                        // محصول قبلاً در سبد خرید هست، متد update را فراخوانی می‌کنیم
                        $.ajax({
                            url: '/api/cart/UpdateCart',
                            type: 'PUT',
                            data: JSON.stringify({ VarientId: variantId, Quantity: 1 }),
                            contentType: 'application/json',
                            success: function (response) {
                                alert('Product quantity updated.');
                                getCart();
                            },
                            error: function (xhr) {
                                if (xhr.status === 401) {
                                    // هدایت به صفحه ورود
                                    window.location.href = '/Identity/Account/Login';
                                } else {
                                    alert('Failed to update product quantity.');
                                }
                            }
                        });
                    } else {
                        // محصول جدید است، پس آن را اضافه می‌کنیم
                        $.ajax({
                            url: '/api/cart/AddCart',
                            type: 'POST',
                            data: JSON.stringify({ VarientId: variantId, Quantity: 1 }),
                            contentType: 'application/json',
                            success: function (response) {
                                alert('Product added to cart.');
                                getCart();
                            },
                            error: function (xhr) {
                                if (xhr.status === 401) {
                                    // هدایت به صفحه ورود
                                    window.location.href = '/Identity/Account/Login';
                                } else {
                                    alert('Failed to add product to cart.');
                                }
                            }
                        });
                    }
                }
            },
            error: function (xhr) {
                if (xhr.status === 401) {
                    // هدایت به صفحه ورود
                    window.location.href = '/Identity/Account/Login';
                } else {
                    alert('Failed to get cart.');
                }
            }
        });
    };

    loadProducts();
});