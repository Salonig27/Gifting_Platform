import { API_ORIGIN, CATEGORY_BY_ID } from "../config.js";

/** @param {string | null | undefined} imagePath */
export function resolveImageUrl(imagePath) {
  if (!imagePath) return "";
  if (imagePath.startsWith("data:") || imagePath.startsWith("http")) {
    return imagePath;
  }
  if (imagePath.startsWith("/")) {
    return `${API_ORIGIN}${imagePath}`;
  }
  return imagePath;
}

/** @typedef {import('../api/products.js').ProductDto} ProductDto */

/**
 * @param {ProductDto} dto
 */
export function toViewProduct(dto) {
  return {
    id: dto.id,
    name: dto.name,
    desc: dto.description ?? "",
    category: String(dto.categoryId),
    categoryId: dto.categoryId,
    categoryName: CATEGORY_BY_ID[String(dto.categoryId)] ?? "Unknown",
    time: dto.processingTime ?? 0,
    price: dto.price,
    status: dto.status,
    image: resolveImageUrl(dto.imagePath),
    imagePath: dto.imagePath ?? "",
    _raw: dto,
  };
}

/**
 * @param {object} form
 * @param {string} imagePath
 * @param {Array<{ name: string, values: string[] }>} optionGroups
 */
export function toCreateProductDto(form, imagePath, optionGroups) {
  return {
    name: form.name,
    description: form.desc,
    categoryId: Number(form.category),
    processingTime: Number(form.time),
    price: Number(form.price),
    imagePath,
    optionGroups: optionGroups.map((g) => ({
      name: g.name,
      values: g.values,
    })),
  };
}

/**
 * @param {import('../api/products.js').ProductDto} existing
 * @param {object} form
 * @param {string} imagePath
 */
export function toUpdateProductDto(existing, form, imagePath) {
  return {
    name: form.name,
    description: form.desc,
    categoryId: Number(form.category),
    processingTime: Number(form.time),
    price: Number(form.price),
    status: existing.status,
    imagePath: imagePath || existing.imagePath || "",
  };
}

/**
 * @param {import('../api/products.js').ProductDto} existing
 * @param {string} status
 */
export function toStatusUpdateDto(existing, status) {
  return {
    name: existing.name,
    description: existing.description ?? "",
    categoryId: existing.categoryId,
    processingTime: existing.processingTime ?? 0,
    price: existing.price,
    status,
    imagePath: existing.imagePath ?? "",
  };
}
