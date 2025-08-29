export interface ProductDetailDto {
  id: string;
  name: string;
  description?: string | null;
  price: number;
  categoryId: string;
  isActive: boolean;
  stockQuantity: number;
  createdAt: string; // ISO
  images: string[];  // urls
}
