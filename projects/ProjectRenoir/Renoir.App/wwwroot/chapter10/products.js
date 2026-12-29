import { getProducts } from "./product-api.js";

const productList =
    document.getElementById("productList");

const statusMessage =
    document.getElementById("statusMessage");

const refreshButton =
    document.getElementById("refreshButton");

function renderProducts(products) {
    productList.replaceChildren();

    for (const product of products) {
        const card = document.createElement("article");

        card.className = "product-card";

        const title = document.createElement("h2");

        title.textContent =
            product.name ??
            product.title ??
            "Unnamed Product";

        const productId = document.createElement("p");

        productId.textContent =
            `Product ID: ${product.id ?? product.productId ?? "Unknown"}`;

        card.appendChild(title);
        card.appendChild(productId);

        productList.appendChild(card);
    }
}

async function loadProducts() {
    refreshButton.disabled = true;

    statusMessage.textContent =
        "Loading products...";

    try {
        const products = await getProducts();

        renderProducts(products);

        if (products.length === 0) {
            statusMessage.textContent =
                "No products available.";
        } else {
            statusMessage.textContent =
                `${products.length} products loaded.`;
        }
    }
    catch (error) {
        productList.replaceChildren();

        statusMessage.textContent =
            `Unable to load products: ${error.message}`;
    }
    finally {
        refreshButton.disabled = false;
    }
}

refreshButton.addEventListener(
    "click",
    loadProducts
);

loadProducts();