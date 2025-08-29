import { authorizedAPI } from "../httpClient";
import { UpsertCategoryRequest } from "../types/requests/UpsertCategoryRequest";

const ADMIN_CATEGORIES_BASE = "/api/v1/CategoriesAdmin";

export const createCategory = async (payload: UpsertCategoryRequest): Promise<void> => {
  await authorizedAPI.post<UpsertCategoryRequest, any>(`${ADMIN_CATEGORIES_BASE}/create`, payload);
};

export const updateCategory = async (id: string, payload: UpsertCategoryRequest): Promise<void> => {
  await authorizedAPI.put<UpsertCategoryRequest, any>(`${ADMIN_CATEGORIES_BASE}/edit/${id}`, payload);
};

export const deleteCategory = async (id: string): Promise<void> => {
  await authorizedAPI.delete<any>(`${ADMIN_CATEGORIES_BASE}/${id}`);
};
