export interface UpsertProductRequest {
  name: string;
  description?: string | null;
  price: number;
  stockQuantity: number;
  categoryId: string;
  isActive: boolean;
  images: string[];
}
