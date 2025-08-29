import axios, { AxiosResponse, InternalAxiosRequestConfig } from "axios";
import { handleErrorMessage } from "../utils/functions";
import store from "../store/redux";
import {
  hideLoadingBackground,
  showLoadingBackground,
} from "../store/redux/slices/appSlice";
import { refreshAccessToken } from "./services/tokenService";
import { getAuthLocalStorage } from "../store/browser/getItem";

const baseURL = (window as any).ENV?.SERVER_URL || "";

type RetriableRequest = InternalAxiosRequestConfig & { _retry?: boolean };

const unauthorizedInstance = axios.create({
  baseURL,
  timeout: 30000,
  withCredentials: true,
});
const authorizedInstance = axios.create({
  baseURL,
  timeout: 30000,
  withCredentials: true,
});

let busy = 0;
const show = () => {
  busy += 1;
  store.dispatch(showLoadingBackground());
};
const clampHide = () => {
  busy = Math.max(0, busy - 1);
  if (busy === 0) store.dispatch(hideLoadingBackground());
};
const shouldShowLoading = (config: InternalAxiosRequestConfig<any>) => {
  const explicit = (config.headers as any)?.["X-Show-Loading"] === "true";
  const method = (config.method || "get").toLowerCase();
  return explicit || ["post", "put", "patch", "delete"].includes(method);
};

const onRequest = (config: InternalAxiosRequestConfig<any>) => {
  if (shouldShowLoading(config)) show();
  return config;
};

const onResponse = (response: AxiosResponse) => {
  const cfg = response.config as InternalAxiosRequestConfig<any>;
  if (shouldShowLoading(cfg)) clampHide();
  return response;
};

const onError = async (error: any) => {
  try {
    const cfg = error?.config as RetriableRequest | undefined;
    if (cfg && shouldShowLoading(cfg)) clampHide();

    const originalRequest: RetriableRequest = (cfg as RetriableRequest) || ({} as RetriableRequest);
    if (error?.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const refreshed = await refreshAccessToken();
      if (refreshed) {
        const auth = getAuthLocalStorage();
        if (auth?.accessToken) {
          originalRequest.headers = {
            ...(originalRequest.headers || {}),
            Authorization: `Bearer ${auth.accessToken}`,
          } as any;
        }
        return authorizedInstance(originalRequest);
      } else {
      }
    }

    handleErrorMessage(error);
    return Promise.reject(error);
  } catch {
    busy = 0;
    store.dispatch(hideLoadingBackground());
    return Promise.reject(error);
  }
};

// --- Attach interceptors
authorizedInstance.interceptors.request.use((config) => {
  const auth = getAuthLocalStorage();
  if (auth?.accessToken) {
    config.headers = {
      ...(config.headers || {}),
      Authorization: `Bearer ${auth.accessToken}`,
    } as any;
  }
  return onRequest(config);
});
authorizedInstance.interceptors.response.use(onResponse, onError);

unauthorizedInstance.interceptors.request.use(onRequest);
unauthorizedInstance.interceptors.response.use(onResponse, onError);

// --- Helper API wrappers
export const authorizedAPI = {
  get: <T = any, R = any>(url: string, params?: T, options?: object) =>
    authorizedInstance.get<R>(url, { params: params as any, ...(options || {}) }),
  post: <T = any, R = any>(url: string, data?: T, options?: object) =>
    authorizedInstance.post<R>(url, data, options),
  put: <T = any, R = any>(url: string, data?: T, options?: object) =>
    authorizedInstance.put<R>(url, data, options),
  delete: <R = any>(url: string, options?: object) =>
    authorizedInstance.delete<R>(url, options),
};

export const unauthorizedAPI = {
  get:  <T = any, R = any>(url: string, params?: T, options?: object) =>
    unauthorizedInstance.get<R>(url, { params: params as any, ...(options || {}) }),
  post: <T = any, R = any>(url: string, data?: T, options?: object) =>
    unauthorizedInstance.post<R>(url, data, options),
  put:  <T = any, R = any>(url: string, data?: T, options?: object) =>
    unauthorizedInstance.put<R>(url, data, options),
  delete: <R = any>(url: string, options?: object) =>
    unauthorizedInstance.delete<R>(url, options),
};
