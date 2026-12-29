const PRODUCT_ENDPOINT = "/api/demo/products";

export async function getProducts() {
    const response = await fetch(
        PRODUCT_ENDPOINT,
        {
            method: "GET",
            headers: {
                Accept: "application/json"
            }
        }
    );

    if (!response.ok) {
        throw new Error(
            `Request failed with status ${response.status}.`
        );
    }

    const products = await response.json();

    if (!Array.isArray(products)) {
        throw new Error(
            "Unexpected product response format."
        );
    }

    return products;
}