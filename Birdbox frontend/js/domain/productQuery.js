/**
 * @param {Array<{ name?: string, desc?: string, description?: string, categoryId?: number, status?: string }>} products
 * @param {object} opts
 * @param {string} [opts.search]
 * @param {string} [opts.sortField] e.g. name, -name, price, -price
 * @param {number|null} [opts.categoryId]
 * @param {string|null} [opts.statusTab] Active | Inactive | null for all
 */
export function filterProducts(products, opts) {
  let list = [...products];

  if (opts.statusTab) {
    list = list.filter(
      (p) => (p.status || "").toLowerCase() === opts.statusTab.toLowerCase()
    );
  }

  if (opts.categoryId != null && opts.categoryId !== "") {
    const wanted = Number(opts.categoryId);
    list = list.filter((p) => {
      const id = Number(p.categoryId ?? p.category);
      return !Number.isNaN(wanted) && id === wanted;
    });
  }

  if (opts.search) {
    const q = opts.search.toLowerCase();
    list = list.filter((p) => {
      const name = (p.name || "").toLowerCase();
      const desc = (p.desc || p.description || "").toLowerCase();
      return name.includes(q) || desc.includes(q);
    });
  }

  if (opts.sortField) {
    const desc = opts.sortField.startsWith("-");
    const field = desc ? opts.sortField.slice(1) : opts.sortField;
    list.sort((a, b) => {
      let av = a[field];
      let bv = b[field];
      if (field === "name") {
        av = String(av ?? "").toLowerCase();
        bv = String(bv ?? "").toLowerCase();
      } else {
        av = Number(av) || 0;
        bv = Number(bv) || 0;
      }
      if (av < bv) return desc ? 1 : -1;
      if (av > bv) return desc ? -1 : 1;
      return 0;
    });
  }

  return list;
}

/**
 * @param {Array<unknown>} list
 * @param {number} page
 * @param {number} pageSize
 */
export function paginate(list, page, pageSize) {
  const total = list.length;
  const pages = Math.max(1, Math.ceil(total / pageSize));
  const safePage = Math.min(Math.max(1, page), pages);
  const start = (safePage - 1) * pageSize;
  return {
    data: list.slice(start, start + pageSize),
    total,
    pages,
    page: safePage,
  };
}
