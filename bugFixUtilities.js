// Bug-fix utilities — original sample code, no client data.

/** Debounce: stop a search handler firing on every keystroke. */
export const debounce = (fn, delay = 300) => {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => fn(...args), delay);
  };
};

/** Null-safe trim for optional form fields. */
export const safeTrim = (value) => (value ?? "").toString().trim();

/** De-duplicate a list by key (e.g. after a double submit). */
export const distinctBy = (items, keyFn) =>
  [...new Map(items.map((item) => [keyFn(item), item])).values()];

/** Retry a transient API failure with increasing delay. */
export async function retry(fn, maxAttempts = 3) {
  for (let attempt = 1; ; attempt++) {
    try {
      return await fn();
    } catch (error) {
      if (attempt >= maxAttempts) throw error;
      await new Promise((resolve) => setTimeout(resolve, 200 * attempt));
    }
  }
}

/** Format money consistently for display (INR). */
export const formatINR = (amount) =>
  new Intl.NumberFormat("en-IN", {
    style: "currency",
    currency: "INR",
  }).format(Number(amount) || 0);


/** Parse JSON safely, returning a fallback for empty or invalid input. */
export function safeParseJson(text, fallback = null) {
  if (typeof text !== "string" || text.trim() === "") return fallback;
  try {
    return JSON.parse(text);
  } catch {
    return fallback;
  }
}
