export class ApiError extends Error {
  /** @param {number} status */
  constructor(message, status, body) {
    super(message);
    this.status = status;
    this.body = body;
  }
}

/**
 * @param {string} path
 * @param {RequestInit} [options]
 */
export async function request(path, options = {}) {
  const headers = {
    Accept: "application/json",
    ...(options.body ? { "Content-Type": "application/json" } : {}),
    ...options.headers,
  };

  let response;
  try {
    response = await fetch(path, { ...options, headers });
  } catch (networkErr) {
    throw new ApiError(
      "Failed to fetch. Open https://localhost:7086/swagger once and trust the certificate, then ensure the API is running with CORS enabled.",
      0,
      networkErr
    );
  }

  if (response.status === 204) {
    return null;
  }

  const text = await response.text();
  let data = null;
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = text;
    }
  }

  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    if (data && typeof data === "object") {
      message = String(data.title || data.detail || message);
    } else if (typeof data === "string" && data.length) {
      message = data;
    }
    throw new ApiError(message, response.status, data);
  }

  return data;
}
