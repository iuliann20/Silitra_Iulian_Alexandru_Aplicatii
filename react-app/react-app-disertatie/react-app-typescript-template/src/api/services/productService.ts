import { authorizedAPI, unauthorizedAPI } from "../httpClient";
import { CategoryDto } from "../types/response/CategoryDto";
import { ProductListItemDto } from "../types/response/ProductListItemDto";
import { ProductDetailDto } from "../types/response/ProductDetailDto";
import { PagedResult } from "../types/response/PagedResult";
import { SearchProductsRequest } from "../types/requests/SearchProductsRequest";
import { ProductReviewDto } from "../types/response/ProductReviewDto";
import { CreateReviewRequest } from "../types/requests/CreateReviewRequest";

const CATALOG_BASE = "/api/v1/Catalog";
const REVIEWS_BASE = "/api/v1/Reviews";

export const getCategories = async (): Promise<CategoryDto[]> => {
  const { data } = await unauthorizedAPI.get<any, CategoryDto[]>(
    `${CATALOG_BASE}/categories`
  );
  return data;
};

export const searchProducts = async (payload: SearchProductsRequest): Promise<PagedResult<ProductListItemDto>> => {
  const { data } = await unauthorizedAPI.post<SearchProductsRequest, PagedResult<ProductListItemDto>>(
    `${CATALOG_BASE}/products/search`,
    payload
  );
  return data;
};

export const getProductById = async (id: string): Promise<ProductDetailDto> => {
  const { data } = await unauthorizedAPI.get<any, ProductDetailDto>(
    `${CATALOG_BASE}/products/${id}`
  );
  return data;
};

export const getReviewsForProduct = async (productId: string): Promise<ProductReviewDto[]> => {
  const { data } = await unauthorizedAPI.get<any, ProductReviewDto[]>(
    `${REVIEWS_BASE}/product/${productId}`
  );
  return data;
};

export const createReview = async (payload: CreateReviewRequest): Promise<void> => {
  await authorizedAPI.post<CreateReviewRequest, any>(`${REVIEWS_BASE}/create`, payload);
};
