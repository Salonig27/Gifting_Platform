import { API_BASE } from "../config.js";
import { request } from "./http.js";

/** @param {{ email: string, name: string, company: string }} dto */
export function createRecipient(dto) {
  return request(`${API_BASE}/recipients`, {
    method: "POST",
    body: JSON.stringify({
      email: dto.email,
      name: dto.name,
      company: dto.company,
    }),
  });
}

/** @param {object} dto */
export function createAddress(dto) {
  return request(`${API_BASE}/addresses`, {
    method: "POST",
    body: JSON.stringify(dto),
  });
}

/** @param {{ productId: number, productOptionSelectedId: number, recipientId: number }} dto */
export function createOrderDetail(dto) {
  return request(`${API_BASE}/order-details`, {
    method: "POST",
    body: JSON.stringify(dto),
  });
}
