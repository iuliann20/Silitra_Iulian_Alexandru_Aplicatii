import { authorizedAPI } from "../httpClient";
import { UpsertProductRequest } from "../types/requests/UpsertProductRequest";

const ADMIN_BASE = "/api/v1/ProductsAdmin";

export const createProduct = async (payload: UpsertProductRequest): Promise<void> => {
  await authorizedAPI.post<UpsertProductRequest, any>(`${ADMIN_BASE}/create`, payload);
};

export const updateProduct = async (id: string, payload: UpsertProductRequest): Promise<void> => {
  await authorizedAPI.put<UpsertProductRequest, any>(`${ADMIN_BASE}/edit/${id}`, payload);
};

export const deleteProductById = async (id: string): Promise<void> => {
  await authorizedAPI.delete<any>(`${ADMIN_BASE}/${id}`);
};
