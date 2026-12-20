import { API_BASE } from "../config.js";
import { request } from "./http.js";

/**
 * @typedef {object} ProductDto
 * @property {number} id
 * @property {string} name
 * @property {string} [description]
 * @property {number} categoryId
 * @property {number} [processingTime]
 * @property {number} price
 * @property {string} status
 * @property {string} [imagePath]
 */

/**
 * @typedef {object} ProductOptionGroupDto
 * @property {number} id
 * @property {string} name
 * @property {Array<{ id: number, value: string }>} options
 */

export function getProducts() {
  return request(`${API_BASE}/products`);
}

/** @param {number} id */
export function getProduct(id) {
  return request(`${API_BASE}/products/${id}`);
}

/** @param {object} dto */
export function createProduct(dto) {
  return request(`${API_BASE}/products`, {
    method: "POST",
    body: JSON.stringify(dto),
  });
}

/** @param {number} id @param {object} dto */
export function updateProduct(id, dto) {
  return request(`${API_BASE}/products/${id}`, {
    method: "PUT",
    body: JSON.stringify(dto),
  });
}

/** @param {number} id */
export function deleteProduct(id) {
  return request(`${API_BASE}/products/${id}`, { method: "DELETE" });
}

/** @param {number} productId */
export function getProductOptionGroups(productId) {
  return request(`${API_BASE}/products/${productId}/options`);
}
