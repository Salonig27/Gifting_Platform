import { CATEGORY_BY_ID } from "../config.js";
import * as productsApi from "../api/products.js";
import {
  toViewProduct,
  toCreateProductDto,
  toUpdateProductDto,
  toStatusUpdateDto,
} from "../domain/productMapper.js";
import { filterProducts, paginate } from "../domain/productQuery.js";
import { initSupportEmail } from "./support-email.js";
let allProducts = [];
let currentPage = 1;
let itemsPerPage = 8;
let sortField = "";
let searchQuery = "";
let categoryFilter = null;
let statusTab = null;
/** @type {ReturnType<typeof toViewProduct> | null} */
let selectedProduct = null;
/** Base64 data URL sent as imagePath in POST/PUT */
let imageDataUrl = "";

function populateCategoryDropdowns() {
  const categoryDropdown = document.getElementById("product-category");
  if (categoryDropdown) {
    for (const [code, name] of Object.entries(CATEGORY_BY_ID)) {
      const option = document.createElement("option");
      option.value = code;
      option.textContent = name;
      categoryDropdown.appendChild(option);
    }
  }

  const filterDropdown = document.getElementById("category-filter");
  if (filterDropdown && filterDropdown.options.length <= 1) {
    for (const [code, name] of Object.entries(CATEGORY_BY_ID)) {
      const option = document.createElement("option");
      option.value = code;
      option.textContent = name;
      filterDropdown.appendChild(option);
    }
  }
}

function readOptionGroupsFromForm() {
  const container = document.getElementById("option-groups-container");
  if (!container) return [];

  /** @type {Array<{ name: string, values: string[] }>} */
  const groups = [];
  container.querySelectorAll(".option-group-block").forEach((block) => {
    const name = block.querySelector(".option-group-name")?.value.trim() ?? "";
    const valuesRaw =
      block.querySelector(".option-group-values")?.value.trim() ?? "";
    const values = valuesRaw
      .split(/[\n,]+/)
      .map((v) => v.trim())
      .filter(Boolean);
    if (name || values.length) {
      groups.push({ name, values });
    }
  });
  return groups;
}

function validateOptionGroups(groups) {
  const errEl = document.getElementById("error-options");
  if (errEl) errEl.textContent = "";
  for (const g of groups) {
    if (!g.name) {
      if (errEl) errEl.textContent = "Each option group needs a name.";
      return false;
    }
    if (!g.values.length) {
      if (errEl) errEl.textContent = "Each option group needs at least one value.";
      return false;
    }
  }
  return true;
}

function validateForm() {
  let isValid = true;
  const name = document.getElementById("product-name").value.trim();
  const desc = document.getElementById("product-desc").value.trim();
  const category = document.getElementById("product-category").value;
  const time = document.getElementById("product-time").value.trim();
  const price = document.getElementById("product-price").value.trim();

  const errors = ["error1", "error2", "error3", "error4", "error5", "error6"];
  errors.forEach((id) => {
    const el = document.getElementById(id);
    if (el) el.innerText = "";
  });

  if (name === "") {
    document.getElementById("error1").innerText = "Product name is required.";
    isValid = false;
  } else if (name.length < 3) {
    document.getElementById("error1").innerText = "Minimum 3 characters required.";
    isValid = false;
  }
  if (desc === "") {
    document.getElementById("error2").innerText = "Description is required.";
    isValid = false;
  }
  if (category === "") {
    document.getElementById("error3").innerText = "Please select a category.";
    isValid = false;
  }
  if (time === "") {
    document.getElementById("error4").innerText = "Processing time is required.";
    isValid = false;
  } else if (!/^[0-9]+$/.test(time)) {
    document.getElementById("error4").innerText = "Only numbers allowed.";
    isValid = false;
  }
  if (price === "") {
    document.getElementById("error5").innerText = "Price is required.";
    isValid = false;
  } else if (!/^[0-9]+(\.[0-9]{1,2})?$/.test(price)) {
    document.getElementById("error5").innerText = "Enter valid price.";
    isValid = false;
  }
  const storedImagePath =
    selectedProduct?.imagePath || selectedProduct?._raw?.imagePath || "";
  const hasStoredImage =
    Boolean(String(storedImagePath).trim()) ||
    Boolean(selectedProduct?.image && String(selectedProduct.image).trim());
  const hasUploadedImage = Boolean(String(imageDataUrl).trim());

  if (!hasUploadedImage && !hasStoredImage) {
    document.getElementById("error6").innerText = "Product image is required.";
    isValid = false;
  }

  if (!selectedProduct) {
    const groups = readOptionGroupsFromForm();
    if (!validateOptionGroups(groups)) isValid = false;
  }

  return isValid;
}

function renderProducts(products) {
  const list = document.getElementById("product-list");
  if (!list) return;
  list.innerHTML = "";

  if (!products.length) {
    list.innerHTML =
      '<li class="product-row empty-row"><p>No products found.</p></li>';
    return;
  }

  products.forEach((product) => {
    const li = document.createElement("li");
    li.className = "product-row";
    li.innerHTML = `
            <div class="row-left">
                <div class="col-check"><input type="checkbox" class="row-checkbox" data-id="${product.id}"></div>
                <div class="col-product">
                    <img 
                        src="${product.image || "https://via.placeholder.com/50"}" 
                        onerror="this.src='https://via.placeholder.com/50'"
                    >
                    <div class="product-info">
                        <p class="product-name">${product.name}</p>
                        <p class="price">$ ${product.price}</p>
                    </div>
                </div>
            </div>
            <div class="row-right">
                <div class="col-id">
                    <span>Product ID</span>
                    <p>${product.id}</p>
                </div>
                <div class="col-status">
                    <span class="status">${product.status}</span>
                </div>
                <div class="col-menu">
                    <div class="menu-wrapper">
                        <button type="button" class="menu-btn">...</button>
                            <div class="menu-dropdown">
                                <p class="menu-item" data-action="Active">Active</p>
                                <p class="menu-item" data-action="Inactive">Inactive</p>
                                <p class="menu-item" data-action="Delete">Delete</p>
                            </div>
                    </div>
                </div>
            </div>
        `;

    li.addEventListener("click", (e) => {
      if (
        e.target.closest(".menu-wrapper") ||
        e.target.classList.contains("row-checkbox")
      ) {
        return;
      }
      openEditModal(product);
    });

    list.appendChild(li);
  });
}

async function renderReadOnlyOptions(productId) {
  const section = document.getElementById("product-options-readonly");
  if (!section) return;
  section.innerHTML = "<p>Loading options…</p>";
  try {
    const groups = await productsApi.getProductOptionGroups(productId);
    if (!groups.length) {
      section.innerHTML = "<p>No product options defined.</p>";
      return;
    }
    section.innerHTML =
      '<p class="options-readonly-note">Options cannot be edited after creation.</p>';
    groups.forEach((g) => {
      const div = document.createElement("div");
      div.className = "options-readonly-group";
      const vals = (g.options || []).map((o) => o.value).join(", ");
      div.innerHTML = `<strong>${g.name}</strong>: ${vals || "—"}`;
      section.appendChild(div);
    });
  } catch {
    section.innerHTML = "<p>Could not load options.</p>";
  }
}

function openEditModal(product) {
  selectedProduct = product;
  document.getElementById("product-name").value = product.name;
  document.getElementById("product-desc").value = product.desc;
  document.getElementById("product-category").value = product.category;
  document.getElementById("product-time").value = product.time;
  document.getElementById("product-price").value = product.price;

  imageDataUrl =
    product.imagePath ||
    product._raw?.imagePath ||
    product.image ||
    "";
  ["error1", "error2", "error3", "error4", "error5", "error6", "error-options"].forEach(
    (id) => {
      const el = document.getElementById(id);
      if (el) el.textContent = "";
    }
  );
  document.querySelector(".modal-title").innerText = "Edit Product";
  const submitBtn = document.getElementById("product-submit-btn");
  if (submitBtn) submitBtn.textContent = "Save Product";
  const preview = document.getElementById("preview");
  preview.src = product.image || "";
  preview.style.display = product.image ? "block" : "none";

  const createSection = document.getElementById("option-groups-create-section");
  const readonlySection = document.getElementById("product-options-readonly-wrap");
  if (createSection) createSection.style.display = "none";
  if (readonlySection) readonlySection.style.display = "block";
  renderReadOnlyOptions(product.id);

  document.getElementById("modal-toggle").checked = true;
}

function clearForm() {
  document.querySelector(".modal-title").innerText = "Add Product";
  const submitBtn = document.getElementById("product-submit-btn");
  if (submitBtn) submitBtn.textContent = "Add Product";
  document.getElementById("product-name").value = "";
  document.getElementById("product-desc").value = "";
  document.getElementById("product-category").value = "";
  document.getElementById("product-time").value = "";
  document.getElementById("product-price").value = "";
  imageDataUrl = "";
  selectedProduct = null;

  const preview = document.getElementById("preview");
  preview.src = "";
  preview.style.display = "none";

  const createSection = document.getElementById("option-groups-create-section");
  const readonlySection = document.getElementById("product-options-readonly-wrap");
  if (createSection) createSection.style.display = "block";
  if (readonlySection) readonlySection.style.display = "none";
  const readonly = document.getElementById("product-options-readonly");
  if (readonly) readonly.innerHTML = "";

  const container = document.getElementById("option-groups-container");
  if (container) container.innerHTML = "";
}

function applyListView() {
  const viewProducts = allProducts;

  const filtered = filterProducts(viewProducts, {
    search: searchQuery,
    sortField,
    categoryId: categoryFilter,
    statusTab,
  });

  const { data, total, pages, page } = paginate(
    filtered,
    currentPage,
    itemsPerPage
  );
  currentPage = page;
  renderProducts(data);
  setupPagination(pages, total);
  const forTabCounts =
    categoryFilter != null
      ? filterProducts(viewProducts, { categoryId: categoryFilter })
      : viewProducts;
  updateTabCounts(forTabCounts);
}

async function loadProducts() {
  const list = document.getElementById("product-list");
  if (list) list.innerHTML = '<li class="product-row"><p>Loading…</p></li>';
  try {
    const data = await productsApi.getProducts();
    allProducts = (Array.isArray(data) ? data : []).map(toViewProduct);
    applyListView();
  } catch (err) {
    if (list) {
      list.innerHTML = `<li class="product-row"><p>Failed to load products. Is the API running?</p></li>`;
    }
    console.error(err);
  }
}

function setupPagination(totalPages, totalProducts) {
  const container = document.querySelector(".pagination");
  if (!container) return;
  container.innerHTML = "";

  const prev = document.createElement("a");
  prev.innerText = "<";
  prev.className = "pg-btn";
  prev.href = "#";
  if (currentPage === 1) prev.style.opacity = "0.5";
  prev.onclick = (e) => {
    e.preventDefault();
    if (currentPage > 1) {
      currentPage--;
      applyListView();
    }
  };
  container.appendChild(prev);

  for (let i = 1; i <= totalPages; i++) {
    const btn = document.createElement("a");
    btn.innerText = String(i);
    btn.href = "#";
    btn.className = i === currentPage ? "pg-btn-active" : "pg-btn";
    btn.onclick = (e) => {
      e.preventDefault();
      currentPage = i;
      applyListView();
    };
    container.appendChild(btn);
  }

  const next = document.createElement("a");
  next.innerText = ">";
  next.className = "pg-btn";
  next.href = "#";
  if (currentPage === totalPages) next.style.opacity = "0.5";
  next.onclick = (e) => {
    e.preventDefault();
    if (currentPage < totalPages) {
      currentPage++;
      applyListView();
    }
  };
  container.appendChild(next);

  const pgInfo = document.querySelector(".pg-info");
  if (pgInfo && pgInfo.childNodes[0]) {
    pgInfo.childNodes[0].textContent = `Total ${totalProducts} Products `;
  }
}

function updateTabCounts(products) {
  const tabs = document.querySelectorAll(".tabs button");
  if (tabs.length < 3) return;
  const all = products.length;
  const active = products.filter((p) => p.status === "Active").length;
  const inactive = products.filter((p) => p.status === "Inactive").length;
  tabs[0].innerHTML = `All <span>${all}</span>`;
  tabs[1].innerHTML = `Active <span>${active}</span>`;
  tabs[2].innerHTML = `Inactive <span>${inactive}</span>`;
}

async function updateStatus(id, status) {
  const view = allProducts.find((p) => String(p.id) === String(id));
  const raw = view?._raw ?? (await productsApi.getProduct(Number(id)));
  await productsApi.updateProduct(Number(id), toStatusUpdateDto(raw, status));
  await loadProducts();
}

async function deleteProductById(id) {
  await productsApi.deleteProduct(Number(id));
  await loadProducts();
}

function getSelectedProductIds() {
  return [...document.querySelectorAll(".row-checkbox:checked")].map(
    (cb) => cb.dataset.id
  );
}

async function handleBulkAction(action) {
  const selectedIds = getSelectedProductIds();
  if (!selectedIds.length) {
    alert("Please select at least one product");
    return;
  }
  for (const id of selectedIds) {
    if (action === "Delete") {
      await productsApi.deleteProduct(Number(id));
    } else {
      const view = allProducts.find((p) => String(p.id) === String(id));
      const raw = view?._raw ?? (await productsApi.getProduct(Number(id)));
      await productsApi.updateProduct(
        Number(id),
        toStatusUpdateDto(raw, action)
      );
    }
  }
  await loadProducts();
}

function addOptionGroupBlock() {
  const container = document.getElementById("option-groups-container");
  if (!container) return;
  const block = document.createElement("div");
  block.className = "option-group-block";
  block.innerHTML = `
    <div class="form-group">
      <label class="form-label">Group name</label>
      <input type="text" class="form-input option-group-name" placeholder="e.g. Select Colors">
    </div>
    <div class="form-group">
      <label class="form-label">Values (comma or line separated)</label>
      <textarea class="form-textarea option-group-values" placeholder="Green, Yellow, Red"></textarea>
    </div>
    <button type="button" class="option-group-remove">Remove group</button>
  `;
  block.querySelector(".option-group-remove")?.addEventListener("click", () => {
    block.remove();
  });
  container.appendChild(block);
}

function bindEvents() {
  const imageInput = document.getElementById("product-image");
  if (imageInput) {
    imageInput.addEventListener("change", function () {
      const file = this.files[0];
      const preview = document.getElementById("preview");
      const errEl = document.getElementById("error6");
      if (errEl) errEl.textContent = "";
      if (!file) {
        if (selectedProduct) {
          imageDataUrl =
            selectedProduct.imagePath ||
            selectedProduct._raw?.imagePath ||
            selectedProduct.image ||
            "";
          preview.src = selectedProduct.image || imageDataUrl || "";
          preview.style.display = preview.src ? "block" : "none";
        } else {
          imageDataUrl = "";
          preview.src = "";
          preview.style.display = "none";
        }
        return;
      }
      const reader = new FileReader();
      reader.onload = (e) => {
        imageDataUrl = e.target.result;
        preview.src = imageDataUrl;
        preview.style.display = "block";
      };
      reader.onerror = () => {
        imageDataUrl = "";
        if (errEl) errEl.textContent = "Could not read image file.";
      };
      reader.readAsDataURL(file);
    });
  }

  const addBtn = document.getElementById("product-submit-btn");
  if (addBtn) {
    addBtn.addEventListener("click", async (event) => {
      event.preventDefault();
      if (!validateForm()) return;

      const form = {
        name: document.getElementById("product-name").value.trim(),
        desc: document.getElementById("product-desc").value.trim(),
        category: document.getElementById("product-category").value,
        time: document.getElementById("product-time").value.trim(),
        price: document.getElementById("product-price").value.trim(),
      };

      addBtn.disabled = true;
      try {
        const imagePath =
          imageDataUrl ||
          selectedProduct?.imagePath ||
          selectedProduct?._raw?.imagePath ||
          "";

        if (selectedProduct) {
          const raw =
            selectedProduct._raw ??
            (await productsApi.getProduct(selectedProduct.id));
          const dto = toUpdateProductDto(raw, form, imagePath || raw.imagePath || "");
          await productsApi.updateProduct(selectedProduct.id, dto);
          document.getElementById("modal-toggle").checked = false;
          clearForm();
          await loadProducts();
        } else {
          const optionGroups = readOptionGroupsFromForm();
          const dto = toCreateProductDto(form, imagePath, optionGroups);
          await productsApi.createProduct(dto);
          document.getElementById("modal-toggle").checked = false;
          clearForm();
          document.getElementById("added-modal-toggle").checked = true;
          currentPage = 1;
          await loadProducts();
        }
      } catch (err) {
        let msg = err.message || "Save failed";
        if (err.status === 500 && typeof err.body === "string" && err.body.includes("SqlException")) {
          const line = err.body.split("\n").find((l) => l.trim()) || msg;
          msg = line.trim();
        }
        alert(msg);
      } finally {
        addBtn.disabled = false;
      }
    });
  }

  document.querySelector(".add-btn")?.addEventListener("click", () => {
    selectedProduct = null;
    clearForm();
  });

  const modalToggle = document.getElementById("modal-toggle");
  modalToggle?.addEventListener("change", () => {
    if (!modalToggle.checked) {
      clearForm();
    }
  });

  document
    .getElementById("add-option-group-btn")
    ?.addEventListener("click", addOptionGroupBlock);

  const searchInput = document.querySelector(".toolbar-left .search");
  searchInput?.addEventListener("input", function () {
    searchQuery = this.value.trim();
    sortField = "";
    currentPage = 1;
    applyListView();
  });

  const productSortDropdown = document.querySelector(
    ".toolbar-right .sort-dropdown"
  );
  if (productSortDropdown) {
    const btn = productSortDropdown.querySelector(".sort-btn");
    const options = productSortDropdown.querySelectorAll(".sort-options p");
    const dropdown = productSortDropdown.querySelector(".sort-options");
    options.forEach((option) => {
      option.addEventListener("click", () => {
        sortField = option.getAttribute("data-sort") || "";
        dropdown.classList.remove("show");
        searchQuery = "";
        currentPage = 1;
        applyListView();
      });
    });
    btn?.addEventListener("click", (e) => {
      e.stopPropagation();
      dropdown?.classList.toggle("show");
    });
  }

  document.addEventListener("click", () => {
    document.querySelectorAll(".sort-options").forEach((d) => {
      d.classList.remove("show");
    });
  });

  const categorySelect = document.getElementById("category-filter");
  categorySelect?.addEventListener("change", function () {
    const val = this.value;
    categoryFilter = val === "" ? null : Number(val);
    if (categoryFilter != null && Number.isNaN(categoryFilter)) {
      categoryFilter = null;
    }
    currentPage = 1;
    applyListView();
  });

  const tabs = document.querySelectorAll(".tabs button");
  tabs.forEach((tab, index) => {
    tab.addEventListener("click", () => {
      tabs.forEach((t) => t.classList.remove("tab-active"));
      tab.classList.add("tab-active");
      if (index === 1) statusTab = "Active";
      else if (index === 2) statusTab = "Inactive";
      else statusTab = null;
      currentPage = 1;
      applyListView();
    });
  });

  document.querySelector(".pg-select")?.addEventListener("change", function () {
    itemsPerPage = parseInt(this.value, 10);
    currentPage = 1;
    applyListView();
  });

  document.addEventListener("click", (e) => {
    if (e.target.classList.contains("menu-btn")) {
      e.stopPropagation();
      document.querySelectorAll(".menu-dropdown").forEach((d) => {
        d.classList.remove("show");
      });
      const dropdown = e.target
        .closest(".menu-wrapper")
        ?.querySelector(".menu-dropdown");
      dropdown?.classList.toggle("show");
      return;
    }
    if (e.target.dataset.action) {
      const action = e.target.dataset.action;
      const row = e.target.closest(".product-row");
      const productId = row?.querySelector(".col-id p")?.innerText;
      if (productId) {
        if (action === "Delete") deleteProductById(productId);
        else updateStatus(productId, action);
      }
      return;
    }
    document.querySelectorAll(".menu-dropdown").forEach((d) => {
      d.classList.remove("show");
    });
  });

  document.addEventListener("click", (e) => {
    if (e.target.classList.contains("bulk-menu-item")) {
      handleBulkAction(e.target.dataset.bulk);
    }
  });

  const bulkWrap = document.querySelector(".bulk-wrap");
  if (bulkWrap) {
    const btn = bulkWrap.querySelector(".bulk");
    const dropdown = bulkWrap.querySelector(".bulk-dropdown");
    btn?.addEventListener("click", (e) => {
      e.stopPropagation();
      dropdown?.classList.toggle("show");
    });
  }

  document.addEventListener("click", () => {
    document.querySelectorAll(".bulk-dropdown").forEach((d) => {
      d.classList.remove("show");
    });
  });
}

populateCategoryDropdowns();
bindEvents();
initSupportEmail();
loadProducts();
