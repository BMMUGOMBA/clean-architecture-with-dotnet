let allProducts = [];

export function setProducts(products) {
    if (!Array.isArray(products)) {
        throw new TypeError(
            "Products must be an array."
        );
    }

    allProducts = [...products];
}

export function getProductsFromState() {
    return [...allProducts];
}

export function searchProducts(searchTerm) {
    const normalizedSearch = searchTerm
        .trim()
        .toLowerCase();

    if (normalizedSearch === "") {
        return getProductsFromState();
    }

    return allProducts.filter(product => {
        const name = String(
            product.name ?? product.title ?? ""
        ).toLowerCase();

        return name.includes(normalizedSearch);
    });
}