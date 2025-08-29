const KEY = "guest_key";

const uuid = () =>
  "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(/[xy]/g, (c) => {
    const r = (Math.random() * 16) | 0;
    const v = c === "x" ? r : (r & 0x3) | 0x8;
    return v.toString(16);
  });

export const getOrCreateGuestKey = (): string => {
  let k = localStorage.getItem(KEY);
  if (!k) {
    k = uuid();
    localStorage.setItem(KEY, k);
  }
  return k;
};

export const getGuestKey = (): string | null => localStorage.getItem(KEY);
export const clearGuestKey = () => localStorage.removeItem(KEY);
