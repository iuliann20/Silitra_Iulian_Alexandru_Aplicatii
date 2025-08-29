export interface ReviewAdminDto {
  id: string;
  productId: string;
  rating: number;
  comment?: string | null;
  createdAtUtc: string;
  approved: boolean;
}