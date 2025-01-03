$(document).ready(function () {
    // Function to fetch cart data using AJAX
    function fetchCartData() {
        $.ajax({
            url: '/api/cart/GetCart', // Replace with your actual API endpoint
            method: 'GET',
            dataType: 'json',
            success: function (cartData) {
                displayCartItems(cartData);
            },
            error: function (xhr, status, error) {
                showError('Failed to load cart data.');
            }
        });
    }

    // Function to display cart items
    function displayCartItems(cart) {
        const cartItems = cart.cartItems;
        let cartHtml = '';

        cartItems.forEach(item => {
            cartHtml += `
                <tr>
                    <td>${item.productVariant.product.name}</td>
                    <td>${item.productVariant.sku}</td>
                    <td>
                        <button class="btn btn-sm btn-secondary decrease" data-id="${item.productVariant.id}">-</button>
                        <span class="quantity">${item.quantity}</span>
                        <button class="btn btn-sm btn-secondary increase" data-id="${item.productVariant.id}">+</button>
                    </td>
                    <td>${((item.productVariant.product.price * item.productVariant.productPercent) / 100 + item.productVariant.product.price * item.quantity).toLocaleString()} تومان </td>
                </tr>
            `;
        });

        $('#cart-items').html(cartHtml);
    }

    // Function to update cart item quantity
    function updateCartItem(variantId, quantity) {
        $.ajax({
            url: `/api/cart/UpdateCart`, // Replace with your actual API endpoint
            method: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify({ VarientId: variantId, Quantity: quantity }),
            success: function () {
                fetchCartData(); // Refresh cart data
                getCart();
            },
            error: function (xhr, status, error) {
                showError('Failed to update cart item.');
            }
        });
    }
    function removeCartItem(variantId, quantity) {
        $.ajax({
            url: `/api/cart/RemoveCart`, // Replace with your actual API endpoint
            method: 'DELETE',
            contentType: 'application/json',
            data: JSON.stringify({ VarientId: variantId, Quantity: quantity }),
            success: function () {
                fetchCartData(); // Refresh cart data
                getCart();
            },
            error: function (xhr, status, error) {
                showError('Failed to update cart item.');
            }
        });
    }
    // Event delegation for increase and decrease buttons
    $('#cart').on('click', '.increase', function () {
        const variantId = $(this).data('id');
        updateCartItem(variantId, 1); // Increase quantity by 1
    });

    $('#cart').on('click', '.decrease', function () {
        const variantId = $(this).data('id');
        removeCartItem(variantId, 1);

    });

    // Initial fetch of cart data
    fetchCartData();
});