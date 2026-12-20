import * as productsApi from "../api/products.js";
import * as ordersApi from "../api/orders.js";
import { toViewProduct } from "../domain/productMapper.js";
import { filterProducts } from "../domain/productQuery.js";

/** @type {ReturnType<typeof toViewProduct> | null} */
let selectedProduct = null;
let sendSortField = "";
let sendSearchQuery = "";
/** @type {Record<number, number>} groupId -> optionId */
let selectedOptionByGroup = {};

function renderSendItems(products) {
  const container = document.getElementById("send-product-list");
  if (!container) return;
  container.innerHTML = "";

  if (!products.length) {
    container.innerHTML = "<p>No active products available.</p>";
    return;
  }

  products.forEach((product) => {
    const card = document.createElement("div");
    card.className = "product-card";
    card.innerHTML = `
            <div class="product-img-wrap">
                <img src="${product.image || "/assets/Container.svg"}" 
                     onerror="this.src='/assets/Container.svg'">
            </div>
            <div class="product-info">
                <div class="dots">
                    <img src="/assets/Rating.svg">
                </div>
                <div class="product-detail">
                    <p class="product-name">${product.name}</p>
                    <p class="product-price">$${product.price}</p>
                </div>
                <div class="product-vendor-row">
                    <span class="vendor-label">Vendor</span>
                    <span class="vendor-name">Amazon</span>
                </div>
                <button type="button" class="send-item-btn" data-id="${product.id}">
                    <img src="/assets/SendOutlined.svg"> Send Item
                </button>
            </div>
        `;
    card.querySelector(".send-item-btn")?.addEventListener("click", () => {
      selectedProduct = product;
      openSendModal(product);
    });
    container.appendChild(card);
  });
}

async function loadSendItems() {
  try {
    const data = await productsApi.getProducts();
    let products = (Array.isArray(data) ? data : []).map(toViewProduct);
    products = products.filter((p) => p.status === "Active");

    if (sendSearchQuery) {
      products = filterProducts(products, { search: sendSearchQuery });
    } else if (sendSortField) {
      products = filterProducts(products, { sortField: sendSortField });
    }

    renderSendItems(products);
  } catch (err) {
    console.error(err);
    const container = document.getElementById("send-product-list");
    if (container) {
      container.innerHTML = "<p>Failed to load products.</p>";
    }
  }
}

async function openSendModal(product) {
  selectedOptionByGroup = {};
  document.querySelector(".send-modal-product-name").innerText = product.name;
  document.querySelector(".send-modal-product-price").innerText =
    "$" + product.price;
  document.querySelector(".send-modal-desc-text").innerText = product.desc;
  const img = document.querySelector(".send-modal-main-img img:last-child");
  if (img) img.src = product.image || "/assets/Container.svg";

  const optionsRoot = document.getElementById("send-modal-options");
  if (optionsRoot) {
    optionsRoot.innerHTML =
      '<p class="send-modal-options-title">Product Options Available</p><p>Loading…</p>';
    try {
      const groups = await productsApi.getProductOptionGroups(product.id);
      optionsRoot.innerHTML =
        '<p class="send-modal-options-title">Product Options Available</p>';
      if (!groups.length) {
        optionsRoot.innerHTML +=
          '<p class="send-modal-no-options">No options for this product.</p>';
      } else {
        groups.forEach((group) => {
          const wrap = document.createElement("div");
          wrap.className = "send-modal-option-group";
          wrap.style.display = "flex";
          wrap.style.flexDirection = "column";
          wrap.style.gap = "10px";
          wrap.style.marginBottom = "12px";
          wrap.dataset.groupId = String(group.id);

          const label = document.createElement("p");
          label.className = "send-modal-option-label";
          label.textContent = group.name;

          const row = document.createElement("div");
          row.className = "send-modal-option-row";

          (group.options || []).forEach((opt, idx) => {
            const btn = document.createElement("button");
            btn.type = "button";
            btn.className = idx === 0 ? "send-active-option" : "send-option-btn";
            btn.textContent = opt.value;
            btn.dataset.optionId = String(opt.id);
            if (idx === 0) selectedOptionByGroup[group.id] = opt.id;

            btn.addEventListener("click", () => {
              row.querySelectorAll("button").forEach((b) => {
                b.className = "send-option-btn";
              });
              btn.className = "send-active-option";
              selectedOptionByGroup[group.id] = opt.id;
            });
            row.appendChild(btn);
          });

          wrap.appendChild(label);
          wrap.appendChild(row);
          optionsRoot.appendChild(wrap);
        });
      }
    } catch {
      optionsRoot.innerHTML =
        '<p class="send-modal-options-title">Product Options Available</p><p>Could not load options.</p>';
    }
  }

  document.getElementById("send-modal-toggle").checked = true;
}

function fillRecipientModal() {
  if (!selectedProduct) return;
  document.querySelector(".form-product-name").innerText = selectedProduct.name;
  document.querySelector(".form-product-price").innerText =
    "$" + selectedProduct.price;
  document.querySelector(".form-product-img-wrap img").src =
    selectedProduct.image || "/assets/Container.svg";
}

function validateRecipientForm() {
  let isValid = true;
  const email = document.getElementById("recipient-email").value.trim();
  const name = document.getElementById("recipient-name").value.trim();
  const company = document.getElementById("recipient-company").value.trim();
  const address = document.getElementById("address").value.trim();
  const address2 = document.getElementById("extendedAddress").value.trim();
  const country = document.getElementById("recipient-country").value.trim();
  const zip = document.getElementById("recipient-zip").value.trim();
  const city = document.getElementById("recipient-city").value.trim();
  const state = document.getElementById("recipient-state").value.trim();

  const clearIds = [
    "email-error",
    "name-error",
    "company-error",
    "address-error",
    "address2-error",
    "country-error",
    "zip-error",
    "city-error",
    "state-error",
  ];
  clearIds.forEach((id) => {
    const el = document.getElementById(id);
    if (el) el.innerText = "";
  });

  if (email === "") {
    document.getElementById("email-error").innerText = "Email is required";
    isValid = false;
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
    document.getElementById("email-error").innerText = "Enter valid email";
    isValid = false;
  }
  if (name === "") {
    document.getElementById("name-error").innerText = "Name is required";
    isValid = false;
  } else if (!/^[A-Za-z\s]{5,32}$/.test(name)) {
    document.getElementById("name-error").innerText =
      "Please enter your valid name";
    isValid = false;
  }
  if (company === "") {
    document.getElementById("company-error").innerText =
      "Company name is required";
    isValid = false;
  } else if (!/^[A-Za-z\s]{5,32}$/.test(company)) {
    document.getElementById("company-error").innerText =
      "Please enter your valid company name";
    isValid = false;
  }
  if (address === "") {
    document.getElementById("address-error").innerText = "Address is required";
    isValid = false;
  } else if (address.length < 5) {
    document.getElementById("address-error").innerHTML = "Invalid address";
    isValid = false;
  }
  if (address2.length > 50) {
    document.getElementById("address2-error").innerHTML =
      "Please write your valid address";
    isValid = false;
  }
  if (country === "") {
    document.getElementById("country-error").innerText = "Country is required";
    isValid = false;
  }
  if (zip === "") {
    document.getElementById("zip-error").innerText = "Zip code is required";
    isValid = false;
  } else if (!/^[0-9]{5,6}$/.test(zip)) {
    document.getElementById("zip-error").innerText = "Enter valid zip code";
    isValid = false;
  }
  if (city === "") {
    document.getElementById("city-error").innerText = "City is required";
    isValid = false;
  } else if (!/^[A-Za-z\s]+$/.test(city)) {
    document.getElementById("city-error").innerText = "Only letters allowed";
    isValid = false;
  }
  if (state === "") {
    document.getElementById("state-error").innerText = "State is required";
    isValid = false;
  } else if (!/^[A-Za-z\s]+$/.test(state)) {
    document.getElementById("state-error").innerText = "Only letters allowed";
    isValid = false;
  }

  return isValid;
}

function openFinalModal() {
  document.getElementById("recipient-modal-toggle").checked = false;
  document.getElementById("order-modal-toggle").checked = true;
}

async function submitRecipientForm() {
  if (!selectedProduct) return;
  if (!validateRecipientForm()) return;

  const groups = await productsApi.getProductOptionGroups(selectedProduct.id);
  const hasOptionGroups = groups.some((g) => (g.options || []).length > 0);
  const optionIds = Object.values(selectedOptionByGroup);
  if (!hasOptionGroups) {
    alert(
      "This product has no options. Add option groups when creating the product."
    );
    return;
  }
  if (optionIds.length !== groups.length) {
    alert("Please select one option in each group.");
    return;
  }

  const confirmBtn = document.querySelector(".recipient-modal-send-btn");
  if (confirmBtn) confirmBtn.disabled = true;

  try {
    const recipient = await ordersApi.createRecipient({
      email: document.getElementById("recipient-email").value.trim(),
      name: document.getElementById("recipient-name").value.trim(),
      company: document.getElementById("recipient-company").value.trim(),
    });

    await ordersApi.createAddress({
      recipientId: recipient.id,
      addressLine1: document.getElementById("address").value.trim(),
      addressLine2:
        document.getElementById("extendedAddress").value.trim() || null,
      country: document.getElementById("recipient-country").value.trim(),
      zipCode: document.getElementById("recipient-zip").value.trim(),
      city: document.getElementById("recipient-city").value.trim(),
      state: document.getElementById("recipient-state").value.trim(),
    });

    for (const productOptionSelectedId of optionIds) {
      await ordersApi.createOrderDetail({
        productId: selectedProduct.id,
        productOptionSelectedId,
        recipientId: recipient.id,
      });
    }

    openFinalModal();
  } catch (err) {
    alert(err.message || "Order failed");
  } finally {
    if (confirmBtn) confirmBtn.disabled = false;
  }
}

function bindEvents() {
  const sendSortDropdownWrap = document.querySelector(
    ".send-right-head .sort-dropdown"
  );
  if (sendSortDropdownWrap) {
    const btn = sendSortDropdownWrap.querySelector(".sort-btn");
    const options = sendSortDropdownWrap.querySelectorAll(".sort-options p");
    const dropdown = sendSortDropdownWrap.querySelector(".sort-options");
    options.forEach((option) => {
      option.addEventListener("click", () => {
        sendSortField = option.getAttribute("data-sort") || "";
        dropdown.classList.remove("show");
        loadSendItems();
      });
    });
    btn?.addEventListener("click", (e) => {
      e.stopPropagation();
      dropdown.classList.toggle("show");
    });
  }

  document.querySelector(".send-right-head .send-search")?.addEventListener(
    "input",
    function () {
      sendSearchQuery = this.value.trim();
      sendSortField = "";
      loadSendItems();
    }
  );

  document
    .querySelector(".send-modal-send-btn")
    ?.addEventListener("click", fillRecipientModal);

  document
    .querySelector(".recipient-modal-send-btn")
    ?.addEventListener("click", (e) => {
      e.preventDefault();
      submitRecipientForm();
    });

  document.addEventListener("click", () => {
    document.querySelectorAll(".sort-options").forEach((d) => {
      d.classList.remove("show");
    });
  });
}

bindEvents();
loadSendItems();
