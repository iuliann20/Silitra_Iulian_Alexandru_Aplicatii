import store from "../store/redux";
import {
  openPopupMessage,
  setIsAuthenticated,
} from "../store/redux/slices/appSlice";

export const devConsoleLog = (log: any) => {
  if ((window as any).ENV?.NODE_ENV === "development") {
    console.log(log);
  }
};

export const handleErrorMessage = (error: any, customMessage?: string) => {
  const message =
    customMessage ||
    error?.response?.data?.message ||
    error?.message ||
    "Unexpected error";
  store.dispatch(
    openPopupMessage({
      message,
      type: "error",
    }),
  );
};

export const handleMessage = (message: string) => {
  store.dispatch(
    openPopupMessage({
      message,
      type: "success",
    }),
  );
};

export const arrayBufferToBlobUrl = (arrayBuffer: ArrayBuffer, mimeType = "application/pdf") => {
  const blob = new Blob([arrayBuffer], { type: mimeType });
  return URL.createObjectURL(blob);
};

export const logout = () => {
  localStorage.clear();
  store.dispatch(setIsAuthenticated(false));
  try {
    window.location.href = "/auth/login";
  } catch {}
};
