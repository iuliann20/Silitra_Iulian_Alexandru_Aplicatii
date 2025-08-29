export interface ProductListItemDto {
  id: string;
  name: string;
  price: number;
  isActive: boolean;
  categoryId: string;
  mainImageUrl?: string | null;
}
