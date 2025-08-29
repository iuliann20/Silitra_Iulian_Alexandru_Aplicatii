export interface SearchProductsRequest {
  categoryId?: string | null;
  text?: string | null;
  priceMin?: number | null;
  priceMax?: number | null;
  onlyActive: boolean;
  pageNumber: number;
  pageSize: number;
  sortBy?: "price" | "createdAt" | "name" | null;
  sortOrder?: "asc" | "desc" | null;
}
