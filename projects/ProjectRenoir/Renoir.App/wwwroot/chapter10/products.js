import { getProducts } from "./product-api.js";

import {
    setProducts,
    getProductsFromState,
    searchProducts
} from "./product-state.js";

// ==========================================
// DOM REFERENCES
// ==========================================

const productList =
    document.getElementById("productList");

const statusMessage =
    document.getElementById("statusMessage");

const refreshButton =
    document.getElementById("refreshButton");

const searchInput =
    document.getElementById("productSearch");

const clearSearchButton =
    document.getElementById("clearSearch");

const productCount =
    document.getElementById("productCount");

// ==========================================
// RENDER PRODUCTS
// ==========================================

function renderProducts(products) {
    productList.replaceChildren();

    if (products.length === 0) {
        const listItem =
            document.createElement("li");

        listItem.textContent =
            "No matching products found.";

        productList.appendChild(listItem);

        return;
    }

    products.forEach(product => {
        const listItem =
            document.createElement("li");

        const productName =
            document.createElement("strong");

        productName.textContent =
            product.name ??
            product.title ??
            "Unnamed Product";

        const productDetails =
            document.createElement("p");

        productDetails.textContent =
            `Product ID: ${product.id}`;

        listItem.appendChild(productName);

        listItem.appendChild(productDetails);

        productList.appendChild(listItem);
    });
}

// ==========================================
// CLIENT-SIDE SEARCH
// ==========================================

function applySearch() {
    const matchingProducts = searchProducts(
        searchInput.value
    );

    renderProducts(matchingProducts);

    const totalProducts =
        getProductsFromState().length;

    productCount.textContent =
        `Showing ${matchingProducts.length} ` +
        `of ${totalProducts} products`;
}

// ==========================================
// LOAD PRODUCTS FROM API
// ==========================================

async function loadProducts() {
    refreshButton.disabled = true;

    statusMessage.textContent =
        "Loading products...";

    try {
        const products = await getProducts();

        setProducts(products);

        applySearch();

        statusMessage.textContent =
            "Products loaded successfully.";
    }
    catch (error) {
        statusMessage.textContent =
            `Failed to load products: ${error.message}`;

        console.error(
            "Product retrieval failed:",
            error
        );
    }
    finally {
        refreshButton.disabled = false;
    }
}

// ==========================================
// EVENT LISTENERS
// ==========================================

refreshButton.addEventListener(
    "click",
    loadProducts
);

searchInput.addEventListener(
    "input",
    applySearch
);

clearSearchButton.addEventListener(
    "click",
    () => {
        searchInput.value = "";

        applySearch();
    }
);

// ==========================================
// INITIAL PAGE LOAD
// ==========================================

loadProducts();